using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.Models
{
    public enum ProjectStatus
    {
        NotStarted,
        Active,
        OnHold,
        Completed
    }
    public class Project
    {
        public int Id { get; set; }
        //[Required]
        //[StringLength(150)]
        public string Title { get; set; } = string.Empty;        
        //[StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        //[Required]
        //[DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        //[DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
        //[Required]
        public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;
        //[Required]
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }
        public ICollection<ProjectTaskLink> TaskLinks { get; set; } = new List<ProjectTaskLink>();
    }
}
