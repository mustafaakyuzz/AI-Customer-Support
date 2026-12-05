using AiCustomerSupport.Api.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AiCustomerSupport.Api.Services
{
    public class GroqService : ILlmService
    {
        private readonly HttpClient _httpClient;
        private readonly string _model;
        public GroqService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var api_key = configuration["Groq:ApiKey"] ?? throw new InvalidOperationException("Groq Api Key is missing");
            _model = configuration["Groq:Model"] ?? throw new InvalidOperationException("Groq model is missing");

            _httpClient.BaseAddress = new Uri(configuration["Groq:BaseUrl"]!);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", api_key);
        }
        public async Task<CustomerMessageResponse> AnalyzeMessageAsync(string message)
        {
            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = """
                            You are a customer support message analyzer.

                            Classify the message into one category:
                            SHIPPING, PAYMENT, RETURN, OTHER.

                            Classify its priority:
                            LOW, MEDIUM, HIGH.

                            Create a summary of maximum 15 words
                            in the language of the customer message.

                            Return only a JSON object containing:
                            category, priority, summary.
                        """
                    },
                    new
                    {
                        role = "user",
                        content = message
                    }
                },
                response_format = new
                {
                    type = "json_object"
                }
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();

            using var jsonDocument = JsonDocument.Parse(responseBody);

            var content = jsonDocument.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            var result = JsonSerializer.Deserialize<CustomerMessageResponse>(content!, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? throw new InvalidOperationException("Invalid LLM response.");
        }
    }
}
