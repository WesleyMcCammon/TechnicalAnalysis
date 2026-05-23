using OandaClient;
using System;
using System.Collections.Generic;
using System.Text;
using TechnicalAnalysis;

namespace TechnicalAnalysisTest;

public static class CandlesToOHLC
{
    public static IEnumerable<OHLC> ToOHLC(this List<Candle> candles)
    {
        return candles.Select(c =>
            new OHLC
            {
                Open = decimal.TryParse(c.Mid.O, out var open) ? open : 0m,
                High = decimal.TryParse(c.Mid.H, out var high) ? high : 0m,
                Low = decimal.TryParse(c.Mid.L, out var low) ? low : 0m,
                Close = decimal.TryParse(c.Mid.C, out var close) ? low : 0m,
                Date = DateTime.TryParse(c.Time, out var date) ? date : DateTime.MinValue,
                Volume = c.Volume
            }
        );
    }
}
