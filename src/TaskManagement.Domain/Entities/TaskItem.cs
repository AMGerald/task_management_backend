using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public TaskItemStatus Status { get; set; }
        public bool IsLapsed { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? DueSoonNotifiedAt { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int UserAssignedId { get; set; }
        public User UserAssigned { get; set; } = null!;

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
