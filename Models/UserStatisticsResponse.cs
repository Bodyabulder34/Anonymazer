
namespace Anonymazer.Models;

public class UserStatisticsResponse
{
    public int TotalRequests { get; set; }

    public int RequestsLast30Days { get; set; }

    public DateTime? LastAnonymization { get; set; }

    public Dictionary<string, int> DetectedDataCounts { get; set; } = new();
}
