namespace AdminMonitoring.API.Models;

public class Label
{
    public int Id { get; set; }

    public string LabelName { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public int UserId { get; set; }
}