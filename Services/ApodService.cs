using ProyectoNASA.Models;

namespace ProyectoNASA.Services
{
    public class ApodService : INASAService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.nasa.gov/planetary/apod";
        private const string ApiKey = "5SHM2CpMtbtzA268NYgILJwCzdH6MrW1h1hpd8mA"; // Reemplaza por tu API Key

        public ApodService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<APOD?> GetAPODAsync(DateOnly? date = null)
        {
            var url = $"{BaseUrl}?api_key={ApiKey}";
            if (date.HasValue)
            {
                url += $"&date={date.Value:yyyy-MM-dd}";
            }

            return await _httpClient.GetFromJsonAsync<APOD>(url);
        }

        public async Task<List<APOD>?> GetAPODAsync(int count)
        {
            var url = $"{BaseUrl}?api_key={ApiKey}&count={count}";
            return await _httpClient.GetFromJsonAsync<List<APOD>>(url);
        }
    }
}
