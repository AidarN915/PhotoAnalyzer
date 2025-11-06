using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Photo360.Model;

namespace Photo360.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly MyDbContext _myDbContext;
        public InvoiceController(MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }
        [HttpGet("/api/get-invoice")]
        public async Task<IActionResult> GetInvoice([FromQuery]int id)
        {
            Invoice invoice = _myDbContext.Invoices.Include(x => x.InvoiceGoods).FirstOrDefault(x => x.Id == id);
            if(invoice == null)
            {
                return NotFound($"No such Invoice");
            }
            return Ok(invoice);
        }
        [HttpDelete("/api/delete-invoice")]
        public async Task<IActionResult> DeleteInvoice([FromQuery]int id)
        {
            Invoice invoice = _myDbContext.Invoices.Include(x => x.InvoiceGoods).FirstOrDefault(x => x.Id == id);
            if (invoice == null)
            {
                return NotFound($"No such Invoice");
            }
            _myDbContext.Invoices.Remove(invoice);
            await _myDbContext.SaveChangesAsync();
            return Ok();
        }
        [HttpPatch("/api/patch-invoice")]
        public async Task<IActionResult> PatchInvoice([FromQuery] int id, [FromBody] JsonPatchDocument<Invoice> patchDoc)
        {
            if (patchDoc == null)
                return BadRequest();

            var invoice = await _myDbContext.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound("No such Invoice");

            patchDoc.ApplyTo(invoice);
            invoice.InvoiceDate = invoice.InvoiceDate.ToUniversalTime();
                

            if (!TryValidateModel(ModelState))
                return BadRequest(ModelState);

            await _myDbContext.SaveChangesAsync();

            return Ok(invoice);
        }
        [HttpGet("/api/get-invoicegood")]
        public async Task<IActionResult> GetInvoiceGood([FromQuery]int id)
        {
            InvoiceGood invoiceGood = await _myDbContext.InvoiceGoods.FindAsync(id);
            if(invoiceGood == null)
            {
                return NotFound();
            }
            return Ok(invoiceGood);
        }
        [HttpPatch("/api/patch-invoicegood")]
        public async Task<IActionResult> PatchInvoiceGood([FromQuery]int id, [FromBody]JsonPatchDocument<InvoiceGood> patchDoc)
        {
            if (patchDoc == null)
                return BadRequest();

            var invoiceGood = await _myDbContext.InvoiceGoods.FindAsync(id);
            if (invoiceGood == null)
                return NotFound("No such Invoice");

            patchDoc.ApplyTo(invoiceGood);

            if (!TryValidateModel(ModelState))
            {
                return BadRequest(ModelState);
            }

            await _myDbContext.SaveChangesAsync();

            return Ok(invoiceGood);
        }
        [HttpDelete("/api/delete-invoicegood")]
        public async Task<IActionResult> DeleteInvoiceGood([FromQuery]int id)
        {
            InvoiceGood invoiceGood = await _myDbContext.InvoiceGoods.FindAsync(id);
            if (invoiceGood == null)
            {
                return NotFound();
            }
            _myDbContext.InvoiceGoods.Remove(invoiceGood);
            await _myDbContext.SaveChangesAsync();
            return Ok();
        }

    }
}
