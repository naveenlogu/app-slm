using app_slm.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace app_slm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AskController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public AskController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpPost]
        public async Task<ActionResult<AskResponse>> AskModel([FromBody] AskRequest request)
        {
            var requestBody = new
            {
                model = "phi3",
                prompt = request.Prompt
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                "http://localhost:11434/api/generate",
                new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            );

            var sb = new StringBuilder();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    using var doc = JsonDocument.Parse(line);
                    if (doc.RootElement.TryGetProperty("response", out var resProp))
                    {
                        sb.Append(resProp.GetString());
                    }
                }
                catch
                {
                    // skip malformed lines
                }
            }

            return Ok(new { answer = sb.ToString().Trim() });
        
            //var result = await response.Content.ReadAsStringAsync();

            //return Ok(new AskResponse { Answer = result });
        }
    }
}
