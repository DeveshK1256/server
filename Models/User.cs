namespace server.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;

        //User can Create multiple projects

        public ICollection<Project> Projects { get; set; } = new List<Project>();


        //ProjectMember Relation

        public ICollection<ProjectMember> ProjectMembers { get;
            set;
        } = new List<ProjectMember>();

        //User can Create multiple TaskItems

        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();


        //Task Assignmnet Relation

        public ICollection<TaskAssignment> TaskAssignment
        { get; set;} = new List<TaskAssignment>();


        //Comments

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}
