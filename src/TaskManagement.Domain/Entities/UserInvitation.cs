using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class UserInvitation
    {
        public int Id { get; set; }
        public InvitationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int UserInvitatedId { get; set; }
        public User UserInvitated { get; set; } = null!;

        public int UserCreatedId { get; set; }
        public User UserCreated { get; set; } = null!;
    }
}
