namespace AuthWithAdmin.Shared.AuthSharedModels;

public class StageWithUnitsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<LearningUnitDto> Units { get; set; } = new();
}