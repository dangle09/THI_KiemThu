using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Exam.De07.TestData;

public class PriceTaxCase
{
    public string CaseName { get; set; } = string.Empty;
    public List<string> Items { get; set; } = new();

    public static IEnumerable<TestCaseData> LoadCases()
    {
        var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "price_tax_cases.json");
        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<PriceTaxCase>>(json) ?? new();

        foreach (var c in cases)
        {
            yield return new TestCaseData(c).SetName($"PriceTax_{c.CaseName}");
        }
    }
}