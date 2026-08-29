using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProjectType Type { get; set; }

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        public ICollection<ProjectLabel> ProjectLabels { get; set; } = new List<ProjectLabel>();
        public ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
