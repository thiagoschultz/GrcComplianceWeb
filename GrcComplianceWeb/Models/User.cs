namespace GrcComplianceWeb.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; } // Em produção usar hash!
    public string Role { get; set; } // Admin ou User
}