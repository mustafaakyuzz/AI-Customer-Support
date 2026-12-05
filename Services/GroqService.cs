using AiCustomerSupport.Api.Models;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace AiCustomerSupport.Api.Services
{
    public class GroqService : ILlmService
    {
        private readonly HttpClient _httpClient;
        private readonly string _analysisModel;
        private readonly string _replyModel;
        public GroqService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var api_key = configuration["Groq:ApiKey"] ?? throw new InvalidOperationException("Groq Api Key is missing");
            _analysisModel = configuration["Groq:AnalysisModel"] ?? throw new InvalidOperationException("Groq Analysis model is missing");
            _replyModel = configuration["Groq:ReplyModel"] ?? throw new InvalidOperationException("Groq Reply model is missing");

            _httpClient.BaseAddress = new Uri(configuration["Groq:BaseUrl"]!);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", api_key);
        }
        public async Task<CustomerMessageResponse> AnalyzeMessageAsync(string message)
        {
            var requestBody = new
            {
                model = _analysisModel,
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

        public async IAsyncEnumerable<string> StreamReplyAsync(string message, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var requestBody = new
            {
                model = _replyModel,

                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = """
                            You are a helpful customer support assistant.
                            Respond politely and clearly.
                            Use the language of the customer.
                            Do not invent order information.
                        """
                    },
                    new
                    {
                        role = "user",
                        content = message
                    }
                },
                stream = true
            };
            
            using var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(requestBody)
            };

            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            using var reader = new StreamReader(stream);

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync(cancellationToken);

                if (string.IsNullOrWhiteSpace(line))
                    continue;
                if (!line.StartsWith("data:"))
                    continue;
                var data = line["data:".Length..].Trim();
                
                if (data == "[DONE]")
                    yield break;

                using var document = JsonDocument.Parse(data);
                if (!document.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
                {
                    continue;
                }

                var delta = choices[0].GetProperty("delta");

                if (delta.TryGetProperty("content", out var content)
                    && content.ValueKind == JsonValueKind.String)
                {
                    var text = content.GetString();

                    if (!string.IsNullOrEmpty(text))
                        yield return text;
                }
            }
        }
    }
}
