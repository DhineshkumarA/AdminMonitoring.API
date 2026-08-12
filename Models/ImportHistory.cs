namespace AdminMonitoring.API.Models;

public class ImportHistory
{
    public int Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime ImportedDate { get; set; }
}