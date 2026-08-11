using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementApp.Models
{
    public class Client
    {
        public int Id { get; set; }
        //[Required]
        //[StringLength(100)]
        public string Name { get; set; } = string.Empty;
        //[StringLength(100)]
        public string Company { get; set; } = string.Empty;
        //[Required]
        //[EmailAddress]
        public string Email { get; set; } = string.Empty;
        //[Phone]
        public string Phone { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public ApplicationUser? Owner { get; set; }
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
