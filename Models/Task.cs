namespace TaskManagerAPI.Models
{
    public class TaskItem
        {
            public int Id { get; set; }
            public string Title { get; set; } = null!;
            public string? Description { get; set; }
            public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed
            public DateTime? DueDate { get; set; }

            public int ProjectId { get; set; }
            public Project Project { get; set; } = null!;

            public int AssignedUserId { get; set; }
            public User AssignedUser { get; set; } = null!;
        }
    // Para GET
    public class TaskDto
        {
            public int Id { get; set; }
            public string Title { get; set; } = null!;
            public string? Description { get; set; }
            public string Status { get; set; } = null!;
            public DateTime? DueDate { get; set; }
            public string ProjectName { get; set; } = null!;
            public string AssignedUserName { get; set; } = null!;
        }
    // Para Post
    public class CreateTaskRequest
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public int AssignedUserId { get; set; }
    }
    // Para PUT
    public class UpdateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateTime? DueDate { get; set; }

        public int? ProjectId { get; set; }
        public int? AssignedUserId { get; set; }
    }
}
