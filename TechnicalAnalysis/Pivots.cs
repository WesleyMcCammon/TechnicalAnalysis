using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Text;

namespace TechnicalAnalysis;

public partial class TechnicalAnalysisService
{
    private static PivotPointType GetPivotPointType(string pivotName)
    {
        PivotPointType pivotPointType = PivotPointType.Woodie;
        if (pivotName == "CAMARILLA")
            pivotPointType = PivotPointType.Camarilla;
        else if (pivotName == "STANDARD")
            pivotPointType = PivotPointType.Standard;
        else if (pivotName == "WOODIE")
            pivotPointType = PivotPointType.Woodie;

        return pivotPointType;
    }

    public List<PivotPoint> GetPivots(PriceData historicalPriceData, string pivotName)
    {
        if (_pivotCache.Any())
        {
            var pivotList = new List<PivotPoint>();
            if (_pivotCache.ContainsKey($"{historicalPriceData.Symbol}_{pivotName}"))
            {
                pivotList.Add(new PivotPoint(historicalPriceData.Symbol, pivotName, _pivotCache[$"{historicalPriceData.Symbol}_{pivotName}"].Last()));
            }

            return pivotList;
        }

        List<PivotPoint> pivotPoints = new List<PivotPoint>();

        // convert candles
        List<SkenderOHLC> skenderOHLCs = ConvertCandles(historicalPriceData.Prices);
        // get results
        IEnumerable<PivotPointsResult> pivotPointResults = skenderOHLCs.Skip(skenderOHLCs.Count - 2).Take(2)
            .GetPivotPoints(PeriodSize.Day, GetPivotPointType(pivotName));
        // add last pivot point
        pivotPoints.Add(new PivotPoint(historicalPriceData.Symbol, pivotName, pivotPointResults.Last()));
        // add to cache
        _pivotCache.Add($"{historicalPriceData.Symbol}_{pivotName}", pivotPointResults.ToList());

        // return
        return pivotPoints;
    }
}
