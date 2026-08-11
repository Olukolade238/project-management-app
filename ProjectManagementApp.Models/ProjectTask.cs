using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.Models
{
    public enum TaskPriority
    {
        Low,
        Medium,
        High
    }
    public class ProjectTask
    {
        public int Id { get; set; }
        //[Required]
        //[StringLength(150)]
        public string Title { get; set; } = string.Empty;
        //[Required]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        //[Required]
        //[DataType(DataType.Date)]
        public DateTime DueDate { get; set; }
        public bool IsComplete { get; set; }
        // Tracks which user created this task so Standard Users only manage their own records.
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }
        public ICollection<ProjectTaskLink> ProjectLinks { get; set; } = new List<ProjectTaskLink>();
    }
}
