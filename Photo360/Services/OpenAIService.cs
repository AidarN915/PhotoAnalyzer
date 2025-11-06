using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using RestSharp;

namespace Photo360.Services
{
    public class OpenAIService
    {
        private IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly string _assistantId;

        private const string BaseUrl = "https://api.openai.com/v1";
        private readonly RestClient _client;

        public OpenAIService(IConfiguration configuration)
        {


            _configuration = configuration;
            _apiKey = configuration["OpenAI:ApiKey"];
            _assistantId = configuration["OpenAI:AssistantId"];
            _client = new RestClient(BaseUrl);

            _client.AddDefaultHeader("Authorization", $"Bearer {_apiKey}");
            _client.AddDefaultHeader("OpenAI-Beta", "assistants=v2");
        }
        public async Task<BuildingPhotoAnalysisResult> AnalyzeImageAsync(string imagePath)
        {
            var uploadRequest = new RestRequest("files", Method.Post);
            uploadRequest.AddFile("file", imagePath);
            uploadRequest.AddParameter("purpose", "vision");
            var uploadResponse = await _client.ExecuteAsync(uploadRequest);
            if (uploadResponse.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Ошибка загрузки файла: {uploadResponse.StatusCode} {uploadResponse.Content}");
            using var uploadDoc = JsonDocument.Parse(uploadResponse.Content);
            string fileId = uploadDoc.RootElement.GetProperty("id").GetString();

            var threadRequest = new RestRequest("threads", Method.Post);
            threadRequest.AddJsonBody(new { }); 
            var threadResponse = await _client.ExecuteAsync(threadRequest);
            if (threadResponse.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Ошибка создания потока: {threadResponse.StatusCode} {threadResponse.Content}");
            using var threadDoc = JsonDocument.Parse(threadResponse.Content);
            string threadId = threadDoc.RootElement.GetProperty("id").GetString();

            var messageContent = new object[]
            {
                new { type = "image_file", image_file = new { file_id = fileId } },
                new { type = "text", text = "Проанализируй это изображение и верни JSON с полями issues и compliance." }
            };
            var messageRequest = new RestRequest($"threads/{threadId}/messages", Method.Post);
            messageRequest.AddJsonBody(new { role = "user", content = messageContent });
            var messageResponse = await _client.ExecuteAsync(messageRequest);
            if (messageResponse.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Ошибка отправки сообщения: {messageResponse.StatusCode} {messageResponse.Content}");

            var runRequest = new RestRequest($"threads/{threadId}/runs", Method.Post);
            runRequest.AddJsonBody(new { assistant_id = _assistantId });
            var runResponse = await _client.ExecuteAsync(runRequest);
            if (runResponse.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Ошибка запуска ассистента: {runResponse.StatusCode} {runResponse.Content}");
            using var runDoc = JsonDocument.Parse(runResponse.Content);
            string runId = runDoc.RootElement.GetProperty("id").GetString();

            string status;
            do
            {
                await Task.Delay(1000);
                var statusRequest = new RestRequest($"threads/{threadId}/runs/{runId}", Method.Get);
                var statusResponse = await _client.ExecuteAsync(statusRequest);
                if (statusResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception($"Ошибка проверки статуса: {statusResponse.StatusCode} {statusResponse.Content}");
                using var statusDoc = JsonDocument.Parse(statusResponse.Content);
                status = statusDoc.RootElement.GetProperty("status").GetString();
            } while (status != "completed");

            var messagesRequest = new RestRequest($"threads/{threadId}/messages", Method.Get);
            var messagesResponse = await _client.ExecuteAsync(messagesRequest);
            if (messagesResponse.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Ошибка получения сообщений: {messagesResponse.StatusCode} {messagesResponse.Content}");
            using var messagesDoc = JsonDocument.Parse(messagesResponse.Content);
            JsonElement assistantMsg = default;
            foreach (var msg in messagesDoc.RootElement.GetProperty("data").EnumerateArray())
            {
                if (msg.GetProperty("role").GetString() == "assistant")
                {
                    assistantMsg = msg;
                    break;
                }
            }
            if (assistantMsg.ValueKind == JsonValueKind.Undefined)
                throw new Exception("Не удалось найти ответ ассистента.");

            var contentArray = assistantMsg.GetProperty("content").EnumerateArray();
            JsonElement firstPart = default;
            foreach (var part in contentArray)
            {
                if (part.GetProperty("type").GetString() == "text")
                {
                    firstPart = part;
                    break;
                }
            }

            string jsonText = firstPart.GetProperty("text").GetProperty("value").GetString();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<BuildingPhotoAnalysisResult>(jsonText, options);
        }
    }

}