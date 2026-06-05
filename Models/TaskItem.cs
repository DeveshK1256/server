namespace server.Models

{
    public class TaskItem
    {
        public int TaskItemId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty;

        //Ownership
        public int CreatorID { get; set; }
        public User Creator { get; set; } = new User();

        // Project Relation

        public int ProjectID { get; set; }
        public Project Project { get; set; } = new Project();

        //Task Assignmnet Relation

        public ICollection<TaskAssignment> TaskAssignment
        { get; set; } = new List<TaskAssignment>();
    }
}
