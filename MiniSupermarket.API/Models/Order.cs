using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class Order
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string CashierUsername { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int TotalItems { get; set; }
    public decimal FinalAmount { get; set; }
    public int RewardPoints { get; set; } = 0;
}
