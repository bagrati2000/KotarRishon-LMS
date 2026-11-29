namespace AuthWithAdmin.Shared.AuthSharedModels;

public class CreateUnitDto
{
    public string Title { get; set; } = "";
    public string SubTitle { get; set; } = "";
    public string Purpose { get; set; } = "";
    public string WhenToUse { get; set; } = "";
    public int StageId { get; set; }
    public int EstimatedMinutes { get; set; }
    public bool IsMandatory { get; set; }
    public string ImageUrl { get; set; } = "";
    public string VideoUrl { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string VideoDescription { get; set; } = "";
    public string FileDescription { get; set; } = "";

}