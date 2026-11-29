namespace AuthWithAdmin.Shared.AuthSharedModels;

public class UserProgressDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int UnitId { get; set; }
    public string Status { get; set; } = "not_started";
    public int CurrentStepNumber { get; set; } = 1;
    public int QuizScore { get; set; }
    public bool QuizPassed { get; set; }
    public string StartedAt { get; set; } = "";
    public string CompletedAt { get; set; } = "";
}