using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.Models
{
    internal class DashBoardViewModel
    {
        public int TotalClients { get; set; }
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public int ActiveProjects { get; set; }
        public int CompletedProjects { get; set; }
        public int PendingTasks { get; set; }
        public List<Project> RecentlyUpdatedProjects { get; set; } = new();
    }
}
