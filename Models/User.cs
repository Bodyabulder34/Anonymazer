
namespace Anonymazer.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public List<string> EnabledDetectors { get; set; } = new()
{
    "EMAIL",
    "PHONE",
    "PASSPORT",
    "SNILS",
    "INN",
    "FULL_NAME",
    "BANK_CARD"
};
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AnonymizationHistory> AnonymizationHistory { get; set; }
        = new List<AnonymizationHistory>();
}
