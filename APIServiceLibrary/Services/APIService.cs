using Newtonsoft.Json;
using System.Net.Http.Headers;
using APIServiceLibrary.DTO;

namespace APIServiceLibrary.Services;

public class APIService : IAPIService
{
    public async Task<ResultsDTO> GetOneDriver()
    {
        try
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://randomuser.me/api/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var driver = new ResultsDTO();

            var response = await client.GetAsync("https://randomuser.me/api/").ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                driver = JsonConvert.DeserializeObject<ResultsDTO>(responseBody);
            }
            if (driver != null)
            {
                return driver;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error occurred during the API request: {ex.Message}");
        }
        return new ResultsDTO();
    }
}
