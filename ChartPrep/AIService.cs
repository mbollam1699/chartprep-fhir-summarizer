using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ChartPrep
{
    public class AIService
    {
        private static readonly HttpClient HttpClient = new HttpClient
        {
            BaseAddress = new Uri("https://matcha.harriscomputer.com/rest/api/anthropic/")
        };

        public static string MakeAnthropicRequest(string systemPrompt, string userMessage)
        {
            string? apiKey =
                Environment.GetEnvironmentVariable("MATCHA_API_KEY")
                ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
                ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Missing API key environment variable.");

            var requestBody = new
            {
                model = "claude-sonnet-4-5",
                max_tokens = 1024,
                system = systemPrompt,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = userMessage
                    }
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "v1/messages");

            request.Headers.Add("x-api-key", apiKey);
            request.Headers.Add("anthropic-version", "2023-06-01");

            request.Content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            using HttpResponseMessage response = HttpClient.Send(request);

            string json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Anthropic request failed: {response.StatusCode}\n{json}");

            using JsonDocument doc = JsonDocument.Parse(json);

            string result = doc
                .RootElement
                .GetProperty("content")[0]
                .GetProperty("text")
                .GetString() ?? "";

            return result;
        }
    }
}