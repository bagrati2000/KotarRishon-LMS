namespace AuthWithAdmin.Shared.AuthSharedModels;

public class NotificationDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string UnitTitle { get; set; } = "";
    public string StageName { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}