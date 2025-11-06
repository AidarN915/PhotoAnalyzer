using Microsoft.AspNetCore.Mvc.TagHelpers;
using OllamaSharp;
using System.Text;

namespace Photo360.Services
{
    public class OllamaService
    {

        private readonly static IOllamaApiClient _ollamaApiClient = new OllamaApiClient("http://localhost:11434", "gpt-oss:120b-cloud");
        public static async Task<string> AskOllama(string text)
        {
            var chat = new Chat(_ollamaApiClient);
            string message = $"Вот текст \n {text} \n ,выведи из этого текста указанные в json поля." +
                "\n\n**RULES \n" +
                "1.Название товара может быть в две строки,не раздваивай их. \n" +
                "2.Некоторые товары имеют скидки из-за чего строк становится больше,не перепутай товары и скидку на товар. \n" +
                "3.Ответ верни в виде json,как указано в примере ниже \n" +
                "4.Если нужного поля нет в тексте - верни \"\" или 0 если числовой формат данных. \n" +
                "5.В примере указан ожидаемый тип данных,всегда форматируй данные под них \n" +
                "5.Не добавляй ничего вне json. \n" +
                "6.Название полей должно соответсвовать тем что даны в примере \n" +
                "7.Если текст написан на нескольких языках,используй в первую очередь русский,потом английский и в последнию очередь китайский" +
                "8.Все выходные данные на китайском языке,кроме имён и названий должны быть переведены на русский перед возвратом\n" +
                "\n\n **OUTPUT EXAMPLE" +
                 "\n {\r\n  " +
                    "\"InvoiceNumber\": \"<(string)InvoiceNumber>\",\r\n  " +
                    "\"InvoiceName\": \"<(string)InvoiceName>\",\r\n  " +
                    "\"InvoiceTransportType\": \"<(string)InvoiceTransportType>\",\r\n  " +
                    "\"InvoiceTransportName\": \"<(string)InvoiceTransportName>\",\r\n  " +
                    "\"InvoiceGoodsManufacterCompany\": \"<(string)InvoiceGoodsManufacterCompany>\",\r\n  " +
                    "\"InvoiceGoodsManufacterCountry\": \"<(string)InvoiceGoodsManufacterCountry>\",\r\n  " +
                    "\"InvoiceExporterCountry\": \"<(string)InvoiceExporterCountry>\",\r\n  " +
                    "\"InvoiceExporterBankAccount\": \"<(string)InvoiceExporterBankAccount>\",\r\n  " +
                    "\"InvoiceDate\": \"<(DateTime,dd.mm.yyyy)InvoiceDate>\",\r\n  " +
                    "\"InvoiceExporter\": \"<(string)InvoiceExporter>\",\r\n  " +
                    "\"InvoiceExporterAddress\": \"<(string)InvoiceExporterAddress>\",\r\n  " +
                    "\"InvoiceExporterPhone\": \"<(string)InvoiceExporterPhone>\",\r\n  " +
                    "\"InvoiceExporterMail\": \"<(string)InvoiceExporterMail>\",\r\n  " +
                    "\"InvoiceReceiver\": \"<(string)InvoiceReceiver>\",\r\n  " +
                    "\"InvoiceReceiverAddress\": \"<(string)InvoiceReceiverAddress>\",\r\n  " +
                    "\"InvoiceReceiverPhone\": \"<(string)InvoiceReceiverPhone>\",\r\n  " +
                    "\"InvoiceReceiverMail\": \"<(string)InvoiceReceiverMail>\",\r\n  " +
                    "\"InvoiceReceiverCountry\": \"<(string)InvoiceReceiverCountry>\",\r\n  " +
                    "\"InvoiceReceiverBankAccount\": \"<(string)InvoiceReceiverBankAccount>\",\r\n  " +
                    "\"TotalWeightNetto\": \"<(double)TotalWeightNetto>\",\r\n  " +
                    "\"TotalWeightBrutto\": \"<(double)TotalWeightBrutto>\",\r\n  " +
                    "\"InvoiceTotalSum\": \"<(double)InvoiceTotalSum>\",\r\n  " +
                    "\"InvoicePaid\": \"<(double)InvoicePaid>\",\r\n  " +
                    "\"InvoiceDue\": \"<(double)InvoiceDue>\",\r\n  " +
                    "\"InvoiceGoods\": [\r\n    {\r\n      " +
                    "   \"GoodName\": \"<(string)GoodName>\",\r\n      " +
                    "   \"GoodsCount\": \"<(double)GoodsCount>\",\r\n      " +
                    "   \"GoodsUnits\": \"<(string)GoodsUnits>\",\r\n      " +
                    "   \"GoodsPrice\": \"<(double)GoodsPrice>\",\r\n      " +
                    "   \"GoodsTotal\": \"<(double)GoodsTotal>\",\r\n      " +
                    "   \"GoodsWeight\": \"<(double)GoodsWeight>\",\r\n      " +
                    "   \"GoodsContainerNo\": \"<(string)GoodsContainerNo>\",\r\n      " +
                    "   \"GoodsManufacterCountry\": \"<(string)GoodsManufacterCountry>\",\r\n      " +
                    "   \"GoodsDiscount\": \"<(double)GoodsDiscount>\",\r\n      " +
                    "   \"Currency\": \"<(string)Currency>\"\r\n " +
                    "   \"GoodsTaxPercent\": \"<(double)GoodsTaxPercent>\"\r\n " +
                    "   \"GoodsTaxSum\": \"<(double)GoodsTaxSum>\"\r\n " +
                    "   \"GoodsTaxDiscount\": \"<(double)GoodsTaxDiscount>\"\r\n " +
                    " },\r\n    ..." +
                    "\r\n" +
                    "  ]\r\n}";
            string answer = "";
            await foreach(var answerToken in chat.SendAsync(message))
            {
                answer += answerToken;
            }
            return answer;
        }

    }
}
