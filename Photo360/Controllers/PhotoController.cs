using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;
using Photo360.Model;
using Photo360.Model.DTO;
using Photo360.Services;
using System.IO;
using System.Text.Json;

namespace Photo360.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PhotoController : ControllerBase
    {
        private readonly OpenAIService _openAIService;
        private readonly MyDbContext _myDbContext;
        private readonly SpaceService _spaceService;
        public PhotoController(OpenAIService openAIService,MyDbContext myDbContext, SpaceService spaceService)
        {
             _openAIService = openAIService;    
            _myDbContext = myDbContext;
            _spaceService = spaceService;
        }
        [HttpPost("/api/analyzePhoto")]
        public async Task<IActionResult> PhotoAnalizer(IFormFile Photo, [FromForm] int projectId)
        {
            if (Photo == null || Photo.Length == 0)
            {
                return BadRequest("Файл пуст");
            }

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "BuildingPhotos", projectId.ToString(), timestamp);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }


            using (var stream = new FileStream(Path.Combine(uploadsFolder,Photo.FileName), FileMode.Create))
            {
                await Photo.CopyToAsync(stream);
            }

            BuildingPhotoAnalysisResult result = await _openAIService.AnalyzeImageAsync(Path.Combine(uploadsFolder, Photo.FileName));

            PhotoAnalyzeResult newRes = new PhotoAnalyzeResult
            {
                Compliance = result.Compliance,
                ProjectId = projectId
            };
            _myDbContext.PhotoAnalyzeResults.Add(newRes);
            await _myDbContext.SaveChangesAsync();

            foreach(var issue in result.Issues)
            {
                _myDbContext.Add(new Issue
                {
                    IssueText = issue,
                    PhotoAnalyzeResultId = newRes.Id,
                });
            }
            await _myDbContext.SaveChangesAsync();

            return Ok(new { id = newRes.Id, result = result});

        }
        [HttpPost("/api/analyzeInvoice")]
        public async Task<IActionResult> analyzeInvoice(IFormFile Photo,[FromForm] int projectId)
        {

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "InvoicePhotos", projectId.ToString(), timestamp);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string path = Path.Combine(uploadsFolder, Photo.FileName);

            using (var stream = new FileStream(Path.Combine(uploadsFolder, Photo.FileName), FileMode.Create))
            {
                await Photo.CopyToAsync(stream);
            }

            string invoiceText = await _spaceService.GetText(path);
            string ollamaAnswer = await OllamaService.AskOllama(invoiceText);

            var settings = new JsonSerializerSettings
            {
                DateFormatString = "dd.MM.yyyy"
            };
            try
            {
                Invoice newInvoice = JsonConvert.DeserializeObject<Invoice>(ollamaAnswer, settings);
                newInvoice.ProjectId = projectId;
                newInvoice.InvoiceDate = DateTime.SpecifyKind(newInvoice.InvoiceDate, DateTimeKind.Local).ToUniversalTime();
                _myDbContext.Invoices.Add(newInvoice);
                await _myDbContext.SaveChangesAsync();

                return Ok(new { invoiceText = invoiceText, answerAI = ollamaAnswer, newInvoice });
            }
            catch (Exception ex)
            {
                int b = 1;
            }
            return BadRequest();
        }/*
        [HttpPost("/api/GetTextSpace")]
        public async Task<IActionResult> GetText(IFormFile Photo)
        {
                
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "InvoicePhotos", "11", timestamp);

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var path = Path.Combine(uploadsFolder, Photo.FileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await Photo.CopyToAsync(stream);
            }
            string text = await SpaceService.GetText(path);

            string ollamaAnswer = await OllamaService.AskOllama(text);

            return Ok(ollamaAnswer);
        }*/
    }
}
