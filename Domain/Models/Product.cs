using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TotalUnits { get; set; }      // Общее количество кроя
        public decimal UnitPrice { get; set; }   // Цена за 1 ед.
        public DateTime DateCreated { get; set; }

        public ICollection<SewingAssignment> Assignments { get; set; } = new List<SewingAssignment>();

    }
}
