using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class ProjectLabel
    {
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int LabelId { get; set; }
        public Label Label { get; set; } = null!;
    }
}
