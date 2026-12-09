using ExternalApiCaller.Models.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExternalApiCaller.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypedClientController : ControllerBase
    {
        private readonly JsonExternalApi _client;

        public TypedClientController(JsonExternalApi client)
        {
            _client = client;
        }

        [HttpGet("{id}")]
        public async Task<User?> Get(int id, CancellationToken cancellationToken)
        {
            return await _client.GetUserAsync(id, cancellationToken);
        }
    }
}
