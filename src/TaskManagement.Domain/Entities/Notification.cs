using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool Read { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? TaskId { get; set; }
        public TaskItem? Task { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
