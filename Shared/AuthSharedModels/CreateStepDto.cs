namespace AuthWithAdmin.Shared.AuthSharedModels;

public class CreateStepDto
{
    public int UnitId { get; set; }
    public int StepNumber { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}