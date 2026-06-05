namespace server.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectDescription { get; set; } = string.Empty;

        //OwnerShip
        public int CreatorId { get; set; }
        public User? Creator { get; set; }


        //TAsks
        public ICollection<TaskItem> ? TaskItems { get; set; }

        //Project Members Relation
        public ICollection<ProjectMember> ? ProjectMembers { get; set; }
        
        

    }
}
