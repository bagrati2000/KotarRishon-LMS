namespace AuthWithAdmin.Shared.AuthSharedModels;

public class QuizDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string QuizType { get; set; } = "knowledge";
    public int PassingScore { get; set; } = 80;
    public bool BlockNextUnit { get; set; }
    public string FeedbackTextSuccess { get; set; } = "";
    public string FeedbackTextFail { get; set; } = "";
    public List<QuizQuestionDto> Questions { get; set; } = new();
}

public class QuizQuestionDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = "";
    public string QuestionType { get; set; } = "multiple";
    public int OrderIndex { get; set; }
    public List<QuizAnswerDto> Answers { get; set; } = new();
}

public class QuizAnswerDto
{
    public int Id { get; set; }
    public string AnswerText { get; set; } = "";
    public bool IsCorrect { get; set; }
}