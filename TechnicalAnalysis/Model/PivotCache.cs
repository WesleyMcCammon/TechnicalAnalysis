using Skender.Stock.Indicators;

namespace TechnicalAnalysis;

public class PivotCache
{
    public string Symbol { get; set; }
    public string PivotName { get; set; }
    public DateTime DateTime { get; set; }

    public IEnumerable<PivotPointsResult> PivotPointsResults { get; set; }
    public PivotCache(string symbol, string pivotName, DateTime dateTime, IEnumerable<PivotPointsResult> pivotPointsResults)
    {
        Symbol = symbol;
        PivotName = pivotName;
        DateTime = dateTime;
        PivotPointsResults = pivotPointsResults;
    }
}
