using System.Text.Json;
namespace BuckshotRoullet
{
    public class NetworkService
    {
        private readonly HttpClient _client;

        public NetworkService()
        {
            _client = new HttpClient();
        }


        //public async Task<string> GetBitcoinPriceAsync()
        //{
        //    string url = "https://api.coindesk.com/v1/bpi/currentprice.json";

        //    try
        //    {
                
        //        var response = await _client.GetStringAsync(url);


        //        using JsonDocument doc = JsonDocument.Parse(response);
        //        string rate = doc.RootElement
        //                         .GetProperty("bpi")
        //                         .GetProperty("USD")
        //                         .GetProperty("rate")
        //                         .GetString();

        //        return rate; 
        //    }
        //    catch (Exception ex)
        //    {
        //        return "Error";
        //    }
        //}
    }
}