using LibreriaWeb.Interfaces;
using System.Text;
using System.Text.Json;

namespace LibreriaWeb.Services
{
    public class AIService : IAIService
    {
        private readonly ILogger<AIService> _logger;
        private readonly IConfiguration _configuration;
        private const string ApiUrl = "https://api.mistral.ai/v1/chat/completions";

        public AIService(HttpClient httpClient,
            ILogger<AIService> logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<string> GetRecomendacionAsync(string humor)
        {
            try
            {
                _logger.LogInformation("Generando recomendación para humor: {humor}", humor);
                var prompt = $"Eres un experto en libros. Recomienda 3 libros para alguien que se siente {humor}. Da el título, autor y una razón breve. Responde en español.";
                return await CallMistralAsync(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error: {error}", ex.Message);
                return $"Error: {ex.Message}";
            }
        }

        public async Task<string> GetDescripcionLibroAsync(string titulo, string autor)
        {
            try
            {
                _logger.LogInformation("Generando descripción para: {titulo}", titulo);
                var prompt = $"Genera una descripción atractiva y breve (máximo 3 oraciones) para el libro '{titulo}' de {autor}. Responde solo la descripción, en español.";
                return await CallMistralAsync(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error: {error}", ex.Message);
                return "Descripción no disponible.";
            }
        }

        private async Task<string> CallMistralAsync(string prompt)
        {
            // TEMPORAL: hardcodeado para probar
            var apiKey = _configuration["MistralSettings:ApiKey"];

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var body = new
            {
                model = "mistral-small-latest",
                messages = new[]
                {
            new { role = "user", content = prompt }
        },
                max_tokens = 1024
            };

            var json = JsonSerializer.Serialize(body);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(ApiUrl, httpContent);
            var responseString = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("Status: {s}", response.StatusCode);
            _logger.LogInformation("Response: {r}", responseString);

            if (!response.IsSuccessStatusCode)
                return $"Error {response.StatusCode}: {responseString}";

            using var doc = JsonDocument.Parse(responseString);
            var choices = doc.RootElement.GetProperty("choices");
            var message = choices[0].GetProperty("message");

            if (message.TryGetProperty("content", out var contentProp))
            {
                if (contentProp.ValueKind == JsonValueKind.String)
                    return contentProp.GetString() ?? "Sin respuesta";
            }

            return responseString;
        }
    }
}