using System.Text.Json.Serialization;

namespace Expense_Tracker.Models;

public class Category
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "expense"; // "expense" or "income"

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("totalEntries")]
    public int TotalEntries { get; set; }

    [JsonPropertyName("totalAmount")]
    public decimal TotalAmount { get; set; }

    public bool IsExpense => Type.Equals("expense", StringComparison.OrdinalIgnoreCase);
    public string BadgeColor => IsExpense ? "#E11D48" : "#059669";
    public string BadgeBgColor => IsExpense ? "#FFF1F2" : "#ECFDF5";
    public string FormattedTotal => $"₹{TotalAmount:N0}";
    public string EntriesSummary => $"{TotalEntries} transactions";

    public string Icon => Name.ToLower() switch
    {
        var n when n.Contains("food") || n.Contains("dining") || n.Contains("restaurant") || n.Contains("eat") => "🍔",
        var n when n.Contains("grocer") || n.Contains("supermarket") => "🛒",
        var n when n.Contains("coffee") || n.Contains("tea") => "☕",
        var n when n.Contains("transport") || n.Contains("fuel") || n.Contains("bus") || n.Contains("cab") => "🚌",
        var n when n.Contains("travel") || n.Contains("flight") || n.Contains("trip") => "✈️",
        var n when n.Contains("shop") || n.Contains("cloth") || n.Contains("mall") => "🛍️",
        var n when n.Contains("bill") || n.Contains("electric") || n.Contains("recharge") => "💡",
        var n when n.Contains("rent") || n.Contains("home") || n.Contains("house") => "🏠",
        var n when n.Contains("health") || n.Contains("medic") || n.Contains("pharma") => "💊",
        var n when n.Contains("entertain") || n.Contains("movie") || n.Contains("game") => "🎬",
        var n when n.Contains("salary") || n.Contains("wage") || n.Contains("income") => "💼",
        var n when n.Contains("freelanc") || n.Contains("project") => "💻",
        var n when n.Contains("business") || n.Contains("sales") => "🏪",
        var n when n.Contains("invest") || n.Contains("dividend") => "📈",
        _ => "🏷️"
    };

    public string FaIcon => GetFaIcon(Name);
    public string IconTint => GetIconTint(Name);
    public string IconAccentColor => GetIconAccentColor(Name);

    public static string GetFaIcon(string? name)
    {
        var n = (name ?? string.Empty).ToLowerInvariant();
        return n switch
        {
            var s when s.Contains("food") || s.Contains("dining") || s.Contains("restaurant") || s.Contains("eat") => "\uf2e7",
            var s when s.Contains("grocer") || s.Contains("supermarket") => "\uf07a",
            var s when s.Contains("coffee") || s.Contains("tea") => "\uf7b6",
            var s when s.Contains("transport") || s.Contains("fuel") || s.Contains("bus") || s.Contains("cab") => "\uf207",
            var s when s.Contains("travel") || s.Contains("flight") || s.Contains("trip") => "\uf072",
            var s when s.Contains("shop") || s.Contains("cloth") || s.Contains("mall") => "\uf290",
            var s when s.Contains("bill") || s.Contains("electric") || s.Contains("recharge") => "\uf0e7",
            var s when s.Contains("rent") || s.Contains("home") || s.Contains("house") => "\uf015",
            var s when s.Contains("health") || s.Contains("medic") || s.Contains("pharma") => "\uf484",
            var s when s.Contains("entertain") || s.Contains("movie") || s.Contains("game") => "\uf008",
            var s when s.Contains("salary") || s.Contains("wage") || s.Contains("income") => "\uf0b1",
            var s when s.Contains("freelanc") || s.Contains("project") => "\uf109",
            var s when s.Contains("business") || s.Contains("sales") => "\uf54e",
            var s when s.Contains("invest") || s.Contains("dividend") => "\uf201",
            _ => "\uf02b"
        };
    }

    public static string GetIconTint(string? name) => ((name ?? string.Empty).Length % 4) switch
    {
        0 => "#EFF6FF",
        1 => "#FFF7ED",
        2 => "#ECFDF5",
        _ => "#F5F3FF"
    };

    public static string GetIconAccentColor(string? name) => ((name ?? string.Empty).Length % 4) switch
    {
        0 => "#2563EB",
        1 => "#D97706",
        2 => "#059669",
        _ => "#7C3AED"
    };
}

public class CreateCategoryRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "expense";
}
