using System.Net.Http.Headers;
using System.Text.Json;
using final_project.Models;

namespace final_project.Service
{
    public class RapidService
    {
        HttpClient httpClient;
        public RapidService(HttpClient httpClient_)
        {
            httpClient = httpClient_;
        }
        public async Task<Weather> GetData()
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://cities-temperature.p.rapidapi.com/weather/v1/current?location=toronto"),
                Headers =
    {
        { "x-rapidapi-key", "" },
        { "x-rapidapi-host", "cities-temperature.p.rapidapi.com" },
    },
            };
            using (var response = await httpClient.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<Weather>(body, options);

                return result;
            }
        }
    }
}
