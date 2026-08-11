using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.Models
{
    public class ProjectTaskLink
    {
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public int ProjectTaskId { get; set; }
        public ProjectTask? ProjectTask { get; set; }
    }
}
