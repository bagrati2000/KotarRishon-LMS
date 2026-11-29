namespace AuthWithAdmin.Shared.AuthSharedModels;

public class UnitWithStepsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string SubTitle { get; set; } = "";

    public string VideoUrl { get; set; } = "";
    public string VideoDescription { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string FileDescription { get; set; } = "";
    public string WhenToUse { get; set; } = "";
    public string Purpose { get; set; } = "";
    public List<UnitStepDto> Steps { get; set; } = new();
    public QuizDto? Quiz { get; set; }
}