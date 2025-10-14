using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace slm_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ChatController> _logger;
        private readonly string _ollamaApiUrl;

        public ChatController(IHttpClientFactory httpClientFactory, ILogger<ChatController> logger, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient();
            _logger = logger;
            _ollamaApiUrl = configuration["OLLAMA_API_URL"] ?? "http://localhost:11434";
        }

        public class ChatRequest
        {
            public string Prompt { get; set; } = string.Empty;
        }

        public class ChatResponse
        {
            public string Response { get; set; } = string.Empty;
        }

        public class OllamaResponse
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("response")]
            public string Response { get; set; } = string.Empty;

            [JsonPropertyName("done")]
            public bool Done { get; set; }
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] ChatRequest request)
        {
            try
            {
                var apiUrl = $"{_ollamaApiUrl}/api/generate";
                _logger.LogInformation("Sending request to Ollama at {Url}", apiUrl);

                var ollamaRequest = new
                {
                    model = "phi3:mini",
                    prompt = request.Prompt,
                    stream = false
                };

                using var response = await _httpClient.PostAsJsonAsync(apiUrl, ollamaRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ollama API error: {Error}", errorText);
                    return StatusCode((int)response.StatusCode, errorText);
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var ollamaResponse = JsonSerializer.Deserialize<OllamaResponse>(responseContent);

                _logger.LogInformation("Received response from Ollama");
                return Ok(new ChatResponse { Response = ollamaResponse?.Response ?? string.Empty });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating response from model");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
