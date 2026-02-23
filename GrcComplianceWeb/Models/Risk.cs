namespace GrcComplianceWeb.Models;

public class Risk
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Level { get; set; } // Baixo, Médio, Alto
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}