using System.Text;
using System.Text.Json;

namespace InventoryManagement.Services
{
    public class AIService
    {
        private readonly IConfiguration configuration;

        public AIService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<string> AskAsync(
            string inventoryData,
            string question)
        {
            string apiKey =
                configuration["Gemini:ApiKey"]!;

            string model =
                configuration["Gemini:ChatModel"]!;

            string prompt = $"""
                You are an AI Inventory Assistant.

                You help users understand an Inventory Management System.

                Answer the user's question using ONLY the inventory data
                provided below.

                Important inventory rules:
                - A product is considered LOW IN STOCK when its quantity is 5 or less.
                - A product is considered OUT OF STOCK when its quantity is 0.
                - Use the actual product names, prices, quantities, and categories
                  from the provided inventory data.
                - You may perform simple calculations using the provided data.
                - Do not invent products, prices, quantities, categories,
                  or any other information.

                If the answer cannot be found or calculated from the inventory data,
                say:
                "I could not find this information in the inventory data."

                Inventory Data:
                -------------------------
                {inventoryData}
                -------------------------

                User Question:
                {question}

                Give a clear and concise answer.
                """;

            using HttpClient client = new HttpClient();

            client.Timeout = TimeSpan.FromSeconds(60);

            client.DefaultRequestHeaders.Add(
                "x-goog-api-key",
                apiKey);

            var requestBody = new
            {
                model = model,
                input = prompt
            };

            string json =
                JsonSerializer.Serialize(requestBody);

            using var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            HttpResponseMessage response =
                await client.PostAsync(
                    "https://generativelanguage.googleapis.com/v1beta/interactions",
                    content);

            string responseJson =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Gemini Error: {response.StatusCode}\n{responseJson}");
            }

            using JsonDocument document =
                JsonDocument.Parse(responseJson);

            if (document.RootElement.TryGetProperty(
                "outputs",
                out JsonElement outputs))
            {
                foreach (JsonElement output in outputs.EnumerateArray())
                {
                    if (output.TryGetProperty(
                        "text",
                        out JsonElement text))
                    {
                        return text.GetString() ?? "";
                    }
                }
            }

            if (document.RootElement.TryGetProperty(
                "steps",
                out JsonElement steps))
            {
                foreach (JsonElement step in steps.EnumerateArray())
                {
                    if (step.TryGetProperty(
                        "content",
                        out JsonElement contents))
                    {
                        foreach (JsonElement item in
                                 contents.EnumerateArray())
                        {
                            if (item.TryGetProperty(
                                "text",
                                out JsonElement text))
                            {
                                return text.GetString() ?? "";
                            }
                        }
                    }
                }
            }

            return "No answer was returned from Gemini.";
        }
    }
}