using ExternalApiCaller.Models.Domain;

namespace ExternalApiCaller.Controllers
{
    public class JsonExternalApi
    {
        private readonly HttpClient _httpClient;

        public JsonExternalApi(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<User?> GetUserAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var response = _httpClient.GetFromJsonAsync<User>($"/posts/{id}", cancellationToken);
            return response;
        }
    }
}
