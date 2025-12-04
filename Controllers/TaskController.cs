using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/tasks
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks(
            [FromQuery] string? status, // /api/tasks?status=Completed
            [FromQuery] DateTime? dueBefore, // /api/tasks?dueBefore=2025-02-10
            [FromQuery] DateTime? dueAfter // /api/tasks?status=Pending&dueAfter=2025-02-01
        )
        {
            var query = _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .AsQueryable();

            // Filtros
            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (dueBefore.HasValue)
                query = query.Where(t => t.DueDate <= dueBefore.Value);

            if (dueAfter.HasValue)
                query = query.Where(t => t.DueDate >= dueAfter.Value);

            var tasks = await query
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    ProjectName = t.Project.Name,
                    AssignedUserName = t.AssignedUser.Name
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/tasks/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .Where(t => t.Id == id)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    ProjectName = t.Project.Name,
                    AssignedUserName = t.AssignedUser.Name
                })
                .FirstOrDefaultAsync();

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // POST: api/tasks
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskRequest request)
        {
            // Comprobación de FK: el project existe
            var project = await _context.Projects.FindAsync(request.ProjectId);
            if (project == null)
                return BadRequest("El proyecto no existe.");

            // Comprobación de FK: el usuario existe
            var user = await _context.Users.FindAsync(request.AssignedUserId);
            if (user == null)
                return BadRequest("El usuario asignado no existe.");

            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Status = request.Status,
                DueDate = request.DueDate,
                ProjectId = request.ProjectId,
                AssignedUserId = request.AssignedUserId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Mapeo a DTO
            var taskDto = new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                DueDate = task.DueDate,
                ProjectName = project.Name,
                AssignedUserName = user.Name
            };

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, taskDto);
        }

        // PUT: api/tasks/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            // Validación de foreign keys si cambian
            if (request.ProjectId != null)
            {
                var project = await _context.Projects.FindAsync(request.ProjectId);
                if (project == null)
                    return BadRequest("El proyecto no existe.");
                task.ProjectId = request.ProjectId.Value;
            }

            if (request.AssignedUserId != null)
            {
                var user = await _context.Users.FindAsync(request.AssignedUserId);
                if (user == null)
                    return BadRequest("El usuario asignado no existe.");
                task.AssignedUserId = request.AssignedUserId.Value;
            }

            // Actualizar campos
            task.Title = request.Title ?? task.Title;
            task.Description = request.Description ?? task.Description;
            task.Status = request.Status ?? task.Status;
            task.DueDate = request.DueDate ?? task.DueDate;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/tasks/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
