using AuthWithAdmin.Server.AuthHelpers;
using AuthWithAdmin.Server.Data;
using AuthWithAdmin.Shared.AuthSharedModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthWithAdmin.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[ServiceFilter(typeof(AuthCheck))]
[Authorize(Roles = Roles.User)]
public class LearningController : ControllerBase
{
    private readonly DbRepository _db;

    public LearningController(DbRepository db)
    {
        _db = db;
    }

    // GET api/Learning/stages-with-units
    [HttpGet("stages-with-units")]
    public async Task<IActionResult> GetStagesWithUnits(int authUserId)
    {
        var stages = await _db.GetRecordsAsync<StageDto>(
            "SELECT Id, Name FROM Stages ORDER BY OrderIndex");

        var units = await _db.GetRecordsAsync<LearningUnitDto>(@"
            SELECT lu.Id, lu.StageId, s.Name as StageName,
                   lu.Title, lu.SubTitle, lu.EstimatedMinutes,
                   lu.IsMandatory, lu.Status, lu.CreatedAt, lu.ImageUrl
            FROM LearningUnits lu
            JOIN Stages s ON s.Id = lu.StageId
            WHERE lu.Status = 'Published'
            ORDER BY s.OrderIndex, lu.OrderIndex");

        // טעינת התקדמות המשתמש
        var progresses = await _db.GetRecordsAsync<UserProgressDto>(
            "SELECT UnitId, Status, CurrentStepNumber FROM UserUnitProgress WHERE UserId = @UserId",
            new { UserId = authUserId });

        // הצמד סטטוס לכל יחידה
        foreach (var unit in units)
        {
            var p = progresses.FirstOrDefault(x => x.UnitId == unit.Id);
            unit.Status = p?.Status ?? "not_started";
        }

        var result = stages.Select(s => new StageWithUnitsDto
        {
            Id = s.Id,
            Name = s.Name,
            Units = units.Where(u => u.StageId == s.Id).ToList()
        })
        .Where(s => s.Units.Count > 0)
        .ToList();

        return Ok(result);
    }

    // GET api/Learning/unit/{id}
    [HttpGet("unit/{id}")]
    public async Task<IActionResult> GetUnitWithSteps(int id)
    {
        var units = await _db.GetRecordsAsync<UnitWithStepsDto>(
            "SELECT Id, Title, SubTitle, VideoUrl, VideoDescription, FileUrl, FileDescription, WhenToUse, Purpose FROM LearningUnits WHERE Id = @Id",            new { Id = id });

        var unit = units.FirstOrDefault();
        if (unit == null) return NotFound("יחידה לא נמצאה");

        var steps = await _db.GetRecordsAsync<UnitStepDto>(
            "SELECT Id, UnitId, StepNumber, Title, Content, ImageUrl FROM UnitSteps WHERE UnitId = @UnitId ORDER BY StepNumber",
            new { UnitId = id });
        unit.Steps = steps.ToList();

        // טעינת quiz
        var quizzes = await _db.GetRecordsAsync<QuizDto>(
            @"SELECT Id, UnitId, QuizType, PassingScore, BlockNextUnit,
              FeedbackText as FeedbackTextSuccess, FeedbackTextFail
              FROM Quizzes WHERE UnitId = @UnitId",
            new { UnitId = id });

        var quiz = quizzes.FirstOrDefault();
        if (quiz != null)
        {
            var questions = await _db.GetRecordsAsync<QuizQuestionDto>(
                "SELECT Id, QuestionText, QuestionType, OrderIndex FROM QuizQuestions WHERE QuizId = @QuizId ORDER BY OrderIndex",
                new { QuizId = quiz.Id });

            foreach (var q in questions)
            {
                var answers = await _db.GetRecordsAsync<QuizAnswerDto>(
                    "SELECT Id, AnswerText, IsCorrect FROM QuizAnswers WHERE QuestionId = @QuestionId",
                    new { QuestionId = q.Id });
                q.Answers = answers.ToList();
            }
            quiz.Questions = questions.ToList();
            unit.Quiz = quiz;
        }

        // המר VideoUrl ל-embed
        if (!string.IsNullOrEmpty(unit.VideoUrl))
        {
            var url = unit.VideoUrl;
            if (url.Contains("youtube.com/watch?v="))
                unit.VideoUrl = url.Replace("youtube.com/watch?v=", "youtube.com/embed/").Split('&')[0];
            else if (url.Contains("youtu.be/"))
            {
                var videoId = url.Split('/').Last().Split('?')[0];
                unit.VideoUrl = $"https://www.youtube.com/embed/{videoId}";
            }
        }

        return Ok(unit);
    }

    // GET api/Learning/stages-with-units-preview
    [HttpGet("stages-with-units-preview")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetStagesWithUnitsPreview()
    {
        var stages = await _db.GetRecordsAsync<StageDto>(
            "SELECT Id, Name FROM Stages ORDER BY OrderIndex");

        var units = await _db.GetRecordsAsync<LearningUnitDto>(@"
            SELECT lu.Id, lu.StageId, s.Name as StageName,
                   lu.Title, lu.SubTitle, lu.EstimatedMinutes,
                   lu.IsMandatory, lu.Status, lu.CreatedAt, lu.ImageUrl
            FROM LearningUnits lu
            JOIN Stages s ON s.Id = lu.StageId
            ORDER BY s.OrderIndex, lu.OrderIndex");

        var result = stages.Select(s => new StageWithUnitsDto
        {
            Id = s.Id,
            Name = s.Name,
            Units = units.Where(u => u.StageId == s.Id).ToList()
        }).ToList();

        return Ok(result);
    }

    // GET api/Learning/progress/get/{unitId}
    [HttpGet("progress/get/{unitId}")]
    public async Task<IActionResult> GetProgress(int authUserId, int unitId)
    {
        var rows = await _db.GetRecordsAsync<UserProgressDto>(
            @"SELECT Id, UserId, UnitId, Status, CurrentStepNumber,
              QuizScore, QuizPassed, StartedAt, CompletedAt
              FROM UserUnitProgress
              WHERE UserId = @UserId AND UnitId = @UnitId",
            new { UserId = authUserId, UnitId = unitId });
        return Ok(rows.FirstOrDefault());
    }

    // POST api/Learning/progress/start/{unitId}
    [HttpPost("progress/start/{unitId}")]
    public async Task<IActionResult> StartUnit(int authUserId, int unitId)
    {
        var existing = await _db.GetRecordsAsync<UserProgressDto>(
            "SELECT Id, Status FROM UserUnitProgress WHERE UserId = @UserId AND UnitId = @UnitId",
            new { UserId = authUserId, UnitId = unitId });

        var progress = existing.FirstOrDefault();

        if (progress == null)
        {
            await _db.SaveDataAsync(@"
                INSERT INTO UserUnitProgress (UserId, UnitId, Status, CurrentStepNumber, StartedAt)
                VALUES (@UserId, @UnitId, 'in_progress', 1, datetime('now'))",
                new { UserId = authUserId, UnitId = unitId });
        }
        else if (progress.Status != "done")
        {
            await _db.SaveDataAsync(@"
                UPDATE UserUnitProgress SET Status = 'in_progress'
                WHERE UserId = @UserId AND UnitId = @UnitId AND Status != 'done'",
                new { UserId = authUserId, UnitId = unitId });
        }

        return Ok();
    }

    // PUT api/Learning/progress/step/{unitId}
    [HttpPut("progress/step/{unitId}")]
    public async Task<IActionResult> UpdateStep(int authUserId, int unitId, [FromBody] OrderDto dto)
    {
        await _db.SaveDataAsync(@"
            UPDATE UserUnitProgress SET CurrentStepNumber = @Step
            WHERE UserId = @UserId AND UnitId = @UnitId AND Status != 'done'",
            new { UserId = authUserId, UnitId = unitId, Step = dto.OrderIndex });
        return Ok();
    }

    // PUT api/Learning/progress/complete/{unitId}
    [HttpPut("progress/complete/{unitId}")]
    public async Task<IActionResult> CompleteUnit(int authUserId, int unitId, [FromBody] CompleteUnitDto dto)
    {
        await _db.SaveDataAsync(@"
            UPDATE UserUnitProgress
            SET Status = 'done', QuizScore = @Score, QuizPassed = @Passed,
                CompletedAt = datetime('now')
            WHERE UserId = @UserId AND UnitId = @UnitId AND Status != 'done'",
            new { UserId = authUserId, UnitId = unitId, Score = dto.Score, Passed = dto.Passed });
        return Ok();
    }
    // GET api/Learning/notifications
    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications()
    {
        var rows = await _db.GetRecordsAsync<NotificationDto>(
            "SELECT Id, UnitId, UnitTitle, StageName, CreatedAt FROM Notifications ORDER BY CreatedAt DESC");
        return Ok(rows.ToList());
    }
    
    // DELETE api/Learning/notifications
    [HttpDelete("notifications")]
    public async Task<IActionResult> ClearNotifications()
    {
        await _db.SaveDataAsync("DELETE FROM Notifications", new { });
        return Ok();
    }
}