using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Seamstress
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public DateTime DateJoined { get; set; }

        public ICollection<SewingAssignment> Assignments { get; set; } = new List<SewingAssignment>();

    }
}
