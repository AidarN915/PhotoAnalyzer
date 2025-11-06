using RestSharp;
using System.Text.Json;

namespace Photo360.Services
{
    public class SpaceService
    {
        private IConfiguration _configuration;
        public SpaceService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string> GetText(string FilePath)
        {
            var client = new RestClient("https://api.ocr.space/parse");
            var request = new RestRequest("image",Method.Post);
            request.AddHeader("apikey", _configuration["OcrSpace:ApiKey"]);   
            request.AddHeader("Content-Type", "multipart/form-data");
            request.AddFile("file", FilePath);
            request.AddParameter("language", "auto");   // Китайский, Английский, Русский:contentReference[oaicite:6]{index=6}:contentReference[oaicite:7]{index=7}
            request.AddParameter("isTable", "true");           // Построчное распознавание для таблиц:contentReference[oaicite:8]{index=8}
            request.AddParameter("OCREngine", "2");


            var response = await client.ExecuteAsync(request);
            using var doc = JsonDocument.Parse(response.Content);
            return doc.RootElement.GetProperty("ParsedResults")[0].GetProperty("ParsedText").GetString();
        }
    }
}
