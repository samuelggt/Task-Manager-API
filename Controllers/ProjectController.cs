using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/projects
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects()
        {
            var projects = await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.AssignedUser)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Owner = p.Owner.Name,
                    Tasks = p.Tasks.Select(t => new TaskDto
                    {
                        Title = t.Title,
                        Status = t.Status,
                        AssignedUserName = t.AssignedUser.Name
                    }).ToList()
                })
                .ToListAsync();

            return Ok(projects);
        }

        // GET: api/projects/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.AssignedUser)
                .Where(p => p.Id == id)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Owner = p.Owner.Name,
                    Tasks = p.Tasks.Select(t => new TaskDto
                    {
                        Title = t.Title,
                        Status = t.Status,
                        AssignedUserName = t.AssignedUser.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (project == null)
                return NotFound();

            return Ok(project);
        }

        // POST: api/projects
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectRequest request)
        {
            var owner = await _context.Users.FindAsync(request.OwnerId);
            if (owner == null)
                return BadRequest("El propietario (OwnerId) no existe.");

            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                OwnerId = request.OwnerId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            var projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Owner = owner.Name,
                Tasks = new List<TaskDto>()
            };

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, projectDto);
        }

        // PUT: api/projects/{id}
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectRequest request)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return NotFound();

            if (request.OwnerId.HasValue)
            {
                var owner = await _context.Users.FindAsync(request.OwnerId.Value);
                if (owner == null)
                    return BadRequest("El nuevo OwnerId no existe.");

                project.OwnerId = request.OwnerId.Value;
            }

            project.Name = request.Name ?? project.Name;
            project.Description = request.Description ?? project.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/projects/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return NotFound();

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
