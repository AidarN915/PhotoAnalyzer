using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Photo360.Model;

namespace Photo360.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly MyDbContext _myDbContext;
        public ProjectController(MyDbContext myDbContext) 
        {
            _myDbContext = myDbContext;
        }
        [HttpGet("/api/Projects")]
        public async Task<IActionResult> GetProjects()
        {
            List<Project> projects = await _myDbContext.Projects.Include(x => x.Invoices)
                    .ThenInclude(invoice => invoice.InvoiceGoods)
                    .Include(x => x.PhotoAnalyzeResults)
                    .ThenInclude(result => result.Issues)
                    .ToListAsync();
            return Ok(projects);
        }
        [HttpPost("/api/newProject")]
        public async Task<IActionResult> CreateNewProject([FromBody] string ProjectName)
        {
            var proj = await _myDbContext.Projects.FirstOrDefaultAsync(x => x.ProjectName == ProjectName);
            if(proj != null)
            {
                return BadRequest("Already created");
            }
            Project newProject = new Project
            {
                ProjectName = ProjectName
            };
            _myDbContext.Projects.Add(newProject);
            await _myDbContext.SaveChangesAsync();

            return Ok(new { id = newProject.Id, name = newProject.ProjectName });
        }
        [HttpPatch]
        public async Task<IActionResult> PatchProject([FromQuery] int id, [FromBody] JsonPatchDocument<Project> patchDoc)
        {
            if (patchDoc == null)
                return BadRequest();

            var project = await _myDbContext.Projects.FindAsync(id);
            if (project == null)
                return NotFound("No such project");

            patchDoc.ApplyTo(project);

            if (!TryValidateModel(ModelState))
            {
                return BadRequest(ModelState);
            }

            await _myDbContext.SaveChangesAsync();

            return Ok(project);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteProject([FromQuery]int id)
        {
            Project project = _myDbContext.Projects.Find(id);
            if(project == null)
            {
                return NotFound();
            }
            _myDbContext.Projects.Remove(project);
            await _myDbContext.SaveChangesAsync();
            return Ok();
        }
    }
}
