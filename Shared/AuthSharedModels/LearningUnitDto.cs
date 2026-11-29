namespace AuthWithAdmin.Shared.AuthSharedModels;

public class LearningUnitDto
{
    public int Id { get; set; }
    public int StageId { get; set; }
    public string StageName { get; set; } = "";
    public string Title { get; set; } = "";
    public string SubTitle { get; set; } = "";
    public int EstimatedMinutes { get; set; }
    public bool IsMandatory { get; set; }
    public string Status { get; set; } = "Draft";
    public string CreatedAt { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}