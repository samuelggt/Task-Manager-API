namespace TaskManagerAPI.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }

    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string Owner { get; set; } = null!;
        public List<TaskDto> Tasks { get; set; } = new();

    }

    // Para Post
    public class CreateProjectRequest
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public int OwnerId { get; set; }
    }
    // Para Put
    public class UpdateProjectRequest
    {
        public string? Name { get; set; }     
        public string? Description { get; set; }

        public int? OwnerId { get; set; }
    }
}
