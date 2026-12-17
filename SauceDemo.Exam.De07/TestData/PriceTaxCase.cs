using System.Text.Json;

namespace SauceDemo.Exam.De07.TestData;

/// <summary>
/// A cart scenario loaded from <c>price_tax_cases.json</c> for data-driven tests.
/// </summary>
public sealed class PriceTaxCase
{
    public string CaseName { get; init; } = string.Empty;

    public List<string> Items { get; init; } = [];

    public static IEnumerable<PriceTaxCase> LoadCases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "price_tax_cases.json");
        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<PriceTaxCase>>(json)
            ?? throw new InvalidOperationException("Không đọc được dữ liệu price_tax_cases.json.");

        if (cases.Count == 0 || cases.Any(testCase => string.IsNullOrWhiteSpace(testCase.CaseName) || testCase.Items.Count == 0))
        {
            throw new InvalidOperationException("Dữ liệu price-tax phải có tên ca kiểm thử và ít nhất một sản phẩm.");
        }

        return cases;
    }
}
