using AuthWithAdmin.Server.AuthHelpers;
using AuthWithAdmin.Server.Data;
using AuthWithAdmin.Shared.AuthSharedModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthWithAdmin.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[ServiceFilter(typeof(AuthCheck))]
[Authorize(Roles = Roles.Admin)]
public class EditorController : ControllerBase
{
    private readonly DbRepository _db;

    public EditorController(DbRepository db)
    {
        _db = db;
    }

    [HttpGet("stages")]
    public async Task<IActionResult> GetStages()
    {
        var rows = await _db.GetRecordsAsync<StageDto>(
            "SELECT Id, Name FROM Stages ORDER BY OrderIndex");
        return Ok(rows.ToList());
    }

    [HttpGet("units")]
    public async Task<IActionResult> GetUnits()
    {
        var rows = await _db.GetRecordsAsync<LearningUnitDto>(@"
            SELECT lu.Id, lu.StageId, s.Name as StageName,
                   lu.Title, lu.SubTitle, lu.EstimatedMinutes,
                   lu.IsMandatory, lu.Status, lu.CreatedAt
            FROM LearningUnits lu
            JOIN Stages s ON s.Id = lu.StageId
            ORDER BY s.OrderIndex, lu.OrderIndex");
        return Ok(rows.ToList());
    }

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit(int authUserId, CreateUnitDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("כותרת היחידה חובה");

        if (dto.StageId <= 0)
            return BadRequest("יש לבחור שלב");

        int newId = await _db.InsertReturnIdAsync(
            @"INSERT INTO LearningUnits 
      (StageId, CreatedByEditorId, Title, SubTitle, Purpose, WhenToUse, 
       EstimatedMinutes, IsMandatory, ImageUrl, VideoUrl, VideoDescription, FileUrl, FileDescription,
       Status, OrderIndex, CreatedAt, UpdatedAt)
      VALUES (@StageId, @EditorId, @Title, @SubTitle, @Purpose, @WhenToUse,
              @EstimatedMinutes, @IsMandatory, @ImageUrl, @VideoUrl, @VideoDescription, @FileUrl, @FileDescription,
              'Draft', 0, datetime('now'), datetime('now'))",
            new
            {
                StageId = dto.StageId,
                EditorId = authUserId,
                Title = dto.Title,
                SubTitle = dto.SubTitle,
                Purpose = dto.Purpose,
                WhenToUse = dto.WhenToUse,
                EstimatedMinutes = dto.EstimatedMinutes,
                IsMandatory = dto.IsMandatory,
                ImageUrl = dto.ImageUrl,
                VideoUrl = dto.VideoUrl,
                VideoDescription = dto.VideoDescription,
                FileUrl = dto.FileUrl,
                FileDescription = dto.FileDescription
            });
        if (newId == 0)
            return BadRequest("שגיאה ביצירת היחידה");

        return Ok(newId);
    }

    [HttpDelete("units/{id}")]
    public async Task<IActionResult> DeleteUnit(int id)
    {
        // מחיקה לפי סדר: תשובות → שאלות → קוויז → שקופיות → התקדמות → יחידה
        await _db.SaveDataAsync(
            @"DELETE FROM QuizAnswers WHERE QuestionId IN 
          (SELECT Id FROM QuizQuestions WHERE QuizId IN 
          (SELECT Id FROM Quizzes WHERE UnitId = @Id))",
            new { Id = id });

        await _db.SaveDataAsync(
            "DELETE FROM QuizQuestions WHERE QuizId IN (SELECT Id FROM Quizzes WHERE UnitId = @Id)",
            new { Id = id });

        await _db.SaveDataAsync(
            "DELETE FROM Quizzes WHERE UnitId = @Id",
            new { Id = id });

        await _db.SaveDataAsync(
            "DELETE FROM UnitSteps WHERE UnitId = @Id",
            new { Id = id });

        await _db.SaveDataAsync(
            "DELETE FROM UserUnitProgress WHERE UnitId = @Id",
            new { Id = id });

        int rows = await _db.SaveDataAsync(
            "DELETE FROM LearningUnits WHERE Id = @Id",
            new { Id = id });

        if (rows == 0)
            return BadRequest("היחידה לא נמחקה");

        return Ok("נמחק");
    }

    // POST: api/Editor/stages
    [HttpPost("stages")]
    public async Task<IActionResult> CreateStage(int authUserId, CreateStageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("שם השלב חובה");

        int newId = await _db.InsertReturnIdAsync(
            @"INSERT INTO Stages (Name, OrderIndex, CreatedByEditorId, CreatedAt, UpdatedAt)
          VALUES (@Name, 0, @EditorId, datetime('now'), datetime('now'))",
            new { Name = dto.Name, EditorId = authUserId });

        if (newId == 0)
            return BadRequest("שגיאה ביצירת השלב");

        return Ok(new StageDto { Id = newId, Name = dto.Name });
    }

// PUT: api/Editor/stages/{id}
    [HttpPut("stages/{id}")]
    public async Task<IActionResult> UpdateStage(int id, CreateStageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("שם השלב חובה");

        int rows = await _db.SaveDataAsync(
            "UPDATE Stages SET Name = @Name, UpdatedAt = datetime('now') WHERE Id = @Id",
            new { Name = dto.Name, Id = id });

        if (rows == 0)
            return BadRequest("השלב לא עודכן");

        return Ok("עודכן");
    }

// DELETE: api/Editor/stages/{id}
    [HttpDelete("stages/{id}")]
    public async Task<IActionResult> DeleteStage(int id)
    {
        int rows = await _db.SaveDataAsync(
            "DELETE FROM Stages WHERE Id = @Id",
            new { Id = id });

        if (rows == 0)
            return BadRequest("השלב לא נמחק");

        return Ok("נמחק");
    }

    [HttpPut("stages/{id}/order")]
    public async Task<IActionResult> UpdateStageOrder(int id, [FromBody] OrderDto dto)
    {
        await _db.SaveDataAsync(
            "UPDATE Stages SET OrderIndex = @OrderIndex WHERE Id = @Id",
            new { OrderIndex = dto.OrderIndex, Id = id });
        return Ok();
    }

    [HttpGet("units/{id}")]
    public async Task<IActionResult> GetUnit(int id)
    {
        var rows = await _db.GetRecordsAsync<CreateUnitDto>(
            @"SELECT Title, SubTitle, StageId, EstimatedMinutes, IsMandatory, Purpose, WhenToUse, ImageUrl, VideoUrl, VideoDescription, FileUrl, FileDescription
  FROM LearningUnits WHERE Id = @Id",
            new { Id = id });

        var unit = rows.FirstOrDefault();
        if (unit == null) return NotFound("יחידה לא נמצאה");
        return Ok(unit);
    }

    [HttpPut("units/{id}")]
    public async Task<IActionResult> UpdateUnit(int id, CreateUnitDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("כותרת היחידה חובה");

        int rows = await _db.SaveDataAsync(
            @"UPDATE LearningUnits SET
  Title = @Title, SubTitle = @SubTitle, StageId = @StageId,
  EstimatedMinutes = @EstimatedMinutes, IsMandatory = @IsMandatory,
  Purpose = @Purpose, WhenToUse = @WhenToUse,
  ImageUrl = @ImageUrl, VideoUrl = @VideoUrl, VideoDescription = @VideoDescription,
  FileUrl = @FileUrl, FileDescription = @FileDescription,
  Status = 'Draft',
  UpdatedAt = datetime('now')
  WHERE Id = @Id",
            new
            {
                Id = id,
                Title = dto.Title,
                SubTitle = dto.SubTitle,
                StageId = dto.StageId,
                EstimatedMinutes = dto.EstimatedMinutes,
                IsMandatory = dto.IsMandatory,
                Purpose = dto.Purpose,
                WhenToUse = dto.WhenToUse,
                ImageUrl = dto.ImageUrl,
                VideoUrl = dto.VideoUrl,
                VideoDescription = dto.VideoDescription,
                FileUrl = dto.FileUrl,
                FileDescription = dto.FileDescription,
            });

        if (rows == 0) return BadRequest("עדכון נכשל");
        return Ok("עודכן");
    }

    // POST: api/Editor/quiz — שמירת כל ה-quiz עם שאלות ותשובות
    [HttpPost("quiz")]
    public async Task<IActionResult> SaveQuiz(int authUserId, QuizDto dto)
    {
        // בדוק אם קיים quiz ישן ליחידה — מחק אותו כדי ליצור חדש
        var existing = await _db.GetRecordsAsync<QuizDto>(
            "SELECT Id FROM Quizzes WHERE UnitId = @UnitId",
            new { UnitId = dto.UnitId });

        var old = existing.FirstOrDefault();
        if (old != null)
        {
            // מחק לפי הסדר: תשובות → שאלות → quiz
            await _db.SaveDataAsync(
                "DELETE FROM QuizAnswers WHERE QuestionId IN (SELECT Id FROM QuizQuestions WHERE QuizId = @QuizId)",
                new { QuizId = old.Id });
            await _db.SaveDataAsync(
                "DELETE FROM QuizQuestions WHERE QuizId = @QuizId",
                new { QuizId = old.Id });
            await _db.SaveDataAsync(
                "DELETE FROM Quizzes WHERE Id = @Id",
                new { Id = old.Id });
        }

        // צור quiz חדש
        int quizId = await _db.InsertReturnIdAsync(@"
       INSERT INTO Quizzes (UnitId, QuizType, PassingScore, BlockNextUnit, FeedbackText, FeedbackTextFail)
VALUES (@UnitId, @QuizType, @PassingScore, @BlockNextUnit, @FeedbackText, @FeedbackTextFail)",
            new
            {
                UnitId = dto.UnitId,
                QuizType = dto.QuizType,
                PassingScore = dto.PassingScore,
                BlockNextUnit = dto.BlockNextUnit,
                FeedbackText = dto.FeedbackTextSuccess,
                FeedbackTextFail = dto.FeedbackTextFail
            });

        // שמור כל שאלה ותשובותיה
        for (int i = 0; i < dto.Questions.Count; i++)
        {
            var q = dto.Questions[i];
            int questionId = await _db.InsertReturnIdAsync(@"
            INSERT INTO QuizQuestions (QuizId, QuestionText, QuestionType, OrderIndex)
            VALUES (@QuizId, @QuestionText, @QuestionType, @OrderIndex)",
                new
                {
                    QuizId = quizId,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType,
                    OrderIndex = i
                });

            foreach (var a in q.Answers)
            {
                await _db.SaveDataAsync(@"
                INSERT INTO QuizAnswers (QuestionId, AnswerText, IsCorrect)
                VALUES (@QuestionId, @AnswerText, @IsCorrect)",
                    new
                    {
                        QuestionId = questionId,
                        AnswerText = a.AnswerText,
                        IsCorrect = a.IsCorrect
                    });
            }
        }

// אפס progress של משתמשים שסיימו את היחידה
        await _db.SaveDataAsync(
            "UPDATE UserUnitProgress SET Status = 'in_progress' WHERE UnitId = @UnitId AND Status = 'done'",
            new { UnitId = dto.UnitId });

        return Ok(quizId);
    }

// GET: api/Editor/quiz/{unitId} — טעינת quiz קיים בעריכה
    [HttpGet("quiz/{unitId}")]
    public async Task<IActionResult> GetQuiz(int unitId)
    {
        var quizzes = await _db.GetRecordsAsync<QuizDto>(
            @"SELECT Id, UnitId, QuizType, PassingScore, BlockNextUnit,
  FeedbackText as FeedbackTextSuccess,
  FeedbackTextFail
  FROM Quizzes WHERE UnitId = @UnitId",
            new { UnitId = unitId });

        var quiz = quizzes.FirstOrDefault();
        if (quiz == null) return Ok(null);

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
        return Ok(quiz);
    }

    // GET: api/Editor/units/{id}/steps
    [HttpGet("units/{id}/steps")]
    public async Task<IActionResult> GetSteps(int id)
    {
        var rows = await _db.GetRecordsAsync<UnitStepDto>(
            "SELECT Id, UnitId, StepNumber, Title, Content, ImageUrl FROM UnitSteps WHERE UnitId = @UnitId ORDER BY StepNumber",
            new { UnitId = id });
        return Ok(rows.ToList());
    }

// POST: api/Editor/units/{id}/steps
    [HttpPost("units/{id}/steps")]
    public async Task<IActionResult> CreateStep(int id, CreateStepDto dto)
    {
        // StepNumber = הצעד הבא אחרי האחרון
        var existing = await _db.GetRecordsAsync<UnitStepDto>(
            "SELECT Id FROM UnitSteps WHERE UnitId = @UnitId",
            new { UnitId = id });
        int nextStep = existing.Count() + 1;

        int newId = await _db.InsertReturnIdAsync(@"
        INSERT INTO UnitSteps (UnitId, StepNumber, Title, Content, ImageUrl)
        VALUES (@UnitId, @StepNumber, @Title, @Content, @ImageUrl)",
            new
            {
                UnitId = id,
                StepNumber = nextStep,
                Title = dto.Title,
                Content = dto.Content,
                ImageUrl = dto.ImageUrl
            });

        // אפס progress של משתמשים שסיימו את היחידה
        await _db.SaveDataAsync(
            "UPDATE UserUnitProgress SET Status = 'in_progress' WHERE UnitId = @UnitId AND Status = 'done'",
            new { UnitId = id });

        return Ok(newId);
    }

    // PUT: api/Editor/steps/{id}
    [HttpPut("steps/{id}")]
    public async Task<IActionResult> UpdateStep(int id, CreateStepDto dto)
    {
        int rows = await _db.SaveDataAsync(@"
        UPDATE UnitSteps SET StepNumber = @StepNumber, Title = @Title, Content = @Content, ImageUrl = @ImageUrl
        WHERE Id = @Id",
            new
            {
                Id = id, StepNumber = dto.StepNumber, Title = dto.Title, Content = dto.Content, ImageUrl = dto.ImageUrl
            });

        if (rows == 0) return BadRequest("עדכון נכשל");
        return Ok("עודכן");
    }

// DELETE: api/Editor/steps/{id}
    [HttpDelete("steps/{id}")]
    public async Task<IActionResult> DeleteStep(int id)
    {
        int rows = await _db.SaveDataAsync(
            "DELETE FROM UnitSteps WHERE Id = @Id",
            new { Id = id });

        if (rows == 0) return BadRequest("השקופית לא נמחקה");
        return Ok("נמחק");
    }

    // PUT: api/Editor/units/{id}/publish
    [HttpPut("units/{id}/publish")]
    public async Task<IActionResult> PublishUnit(int id)
    {
        int rows = await _db.SaveDataAsync(
            "UPDATE LearningUnits SET Status = 'Published', UpdatedAt = datetime('now') WHERE Id = @Id",
            new { Id = id });

        if (rows == 0) return BadRequest("הפרסום נכשל");

        // שמור התראה
        var unitInfo = await _db.GetRecordsAsync<NotificationDto>(
            @"SELECT lu.Title as UnitTitle, s.Name as StageName 
          FROM LearningUnits lu JOIN Stages s ON s.Id = lu.StageId 
          WHERE lu.Id = @Id",
            new { Id = id });

        var info = unitInfo.FirstOrDefault();
        if (info != null)
        {
            await _db.SaveDataAsync(
                "INSERT INTO Notifications (UnitId, UnitTitle, StageName, CreatedAt) VALUES (@UnitId, @UnitTitle, @StageName, datetime('now'))",
                new { UnitId = id, UnitTitle = info.UnitTitle, StageName = info.StageName });
        }

        return Ok("פורסם");
    }

    [HttpPut("units/{id}/order")]
    public async Task<IActionResult> UpdateUnitOrder(int id, [FromBody] OrderDto dto)
    {
        await _db.SaveDataAsync(
            "UPDATE LearningUnits SET OrderIndex = @OrderIndex WHERE Id = @Id",
            new { OrderIndex = dto.OrderIndex, Id = id });
        return Ok();
    }
}