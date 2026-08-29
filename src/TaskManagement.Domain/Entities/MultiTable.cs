using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Domain.Entities
{
    public class MultiTable
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;

        public int? ParentId { get; set; }
        public MultiTable? Parent { get; set; }
        public ICollection<MultiTable> Children { get; set; } = new List<MultiTable>();
    }
}
