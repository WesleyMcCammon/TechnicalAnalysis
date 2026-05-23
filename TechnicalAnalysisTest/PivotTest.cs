using OandaClient;
using TechnicalAnalysis;

namespace TechnicalAnalysisTest;

public class PivotTest
{
    public string apiToken = "90deb5a929e382e757addafec2e37b6b-5bc5012291a7d6cf5921b2cde2481948";

    public async void Test()
    {
        var service = new OandaAccountService(apiToken, usePractice: true);
        var accounts = await service.GetAccountsAsync();
        string accountId = accounts.Any() ? accounts.First().Id : string.Empty;

        if(!string.IsNullOrEmpty(accountId))
        {
            var historicalDataService = new OandaHistoricalDataService(apiToken, usePractice: true);
            if(historicalDataService != null)
            {
                var data = await historicalDataService.GetCandlesAsync("EUR_USD", "D", 30);
                PriceData priceData = new PriceData
                {
                    Symbol = "EUR_USD",
                    TimeFrame = "D",
                    TimeFrameLength = 30,
                    Prices = data.ToOHLC().ToList()
                };

                TechnicalAnalysisService technicalAnalysisService = new TechnicalAnalysisService();
                List<PivotPoint> pivotPoints = technicalAnalysisService.GetPivots(priceData, "CAMARILLA");
                Task.Delay(2000).Wait();
                var x = technicalAnalysisService.GetPivots(priceData, "CAMARILLA");
            }
        }
    }
}
