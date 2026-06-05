namespace server.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;

        //User can Create multiple projects

        public ICollection<Project> ? Projects { get; set; }


        //ProjectMember Relation

        public ICollection<ProjectMember> ? ProjectMembers { get;set;}

        //User can Create multiple TaskItems

        public ICollection<TaskItem> ? TaskItems { get; set; }


        //Task Assignmnet Relation

        public ICollection<TaskAssignment> ? TaskAssignments { get; set;}


        //Comments

        public ICollection<Comment> ? Comments { get; set; }

        // userroles
        public ICollection<UserRole> ? UserRoles { get; set; }

    }
}
