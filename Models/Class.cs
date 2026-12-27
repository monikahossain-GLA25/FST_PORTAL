
namespace FST_PORTAL.Models;

public record Company(long Id, string Name);

public readonly record struct LineKey(
    string Code,
    string Label,
    int? UncodedOrder
);

public sealed class Line(string code, string label)
{
    public string Code { get; } = code;

    public string Label { get; } = label;

    public int Order { get; private set; }

    public bool Highlighted { get; private set; }

    private int latestYear = int.MinValue;

    public Dictionary<int, decimal?> Values { get; } = new();

    public void Add(
        int year,
        int order,
        bool highlighted,
        decimal? amount)
    {
        if (!Values.TryAdd(year, amount))
        {
            throw new InvalidDataException(
                $"Duplicate values found for '{Label}' ({year})."
            );
        }

        if (year >= latestYear)
        {
            latestYear = year;
            Order = order;
            Highlighted = highlighted;
        }
    }
}

public record Sheet(
    int GroupId,
    string Tab,
    string Filter,
    string Body,
    string Title)
{
    public Dictionary<LineKey, Line> Lines { get; } = new();

    public IEnumerable<Line> OrderedLines =>
        Lines.Values
            .OrderBy(l => l.Order)
            .ThenBy(l => l.Label)
            .ThenBy(l => l.Code);
}

public class Report
{
    public long? CompanyId { get; init; }

    public List<Company> Companies { get; } = [];

    public string? Message { get; set; }

    public SortedSet<int> Years { get; } =
        new(Comparer<int>.Create((a, b) => b.CompareTo(a)));

    public Sheet[] Sheets { get; } =
    [
        new(1, "balance", "balanceSheet",
            "balanceData", "Balance Sheet"),

        new(2, "income", "incomeStatement",
            "incomeData", "Income Statement"),

        new(3, "cashflow", "cashFlow",
            "cashflowData", "Cash Flow")
    ];

    public void AddRow(
        Sheet sheet,
        int year,
        string code,
        string label,
        int order,
        bool highlighted,
        decimal? amount)
    {
        if (year < 2019 || year > 2026)
            return;

        code = code.Trim();
        label = label.Trim();

        var key = new LineKey(
            code.ToUpperInvariant(),
            label,
            code.Length == 0 ? order : null
        );

        if (!sheet.Lines.TryGetValue(key, out var line))
        {
            line = new Line(code, label);

            sheet.Lines.Add(key, line);
        }

        line.Add(year, order, highlighted, amount);

        Years.Add(year);
    }
}

