using Skender.Stock.Indicators;

namespace TechnicalAnalysis;

public partial class TechnicalAnalysisService
{
    private Dictionary<string, List<PivotPointsResult>> _pivotCache = new Dictionary<string, List<PivotPointsResult>>();

    public TechnicalAnalysisService() { }

    private static List<SkenderOHLC> ConvertCandles(List<OHLC> candles)
    {
        List<SkenderOHLC> skenderOHLCs = new List<SkenderOHLC>();
        foreach (OHLC candle in candles)
            skenderOHLCs.Add(SkenderOHLC.Create(candle));
        return skenderOHLCs;
    }

    public void ClearCache()
    {
        _pivotCache.Clear();
    }
}
