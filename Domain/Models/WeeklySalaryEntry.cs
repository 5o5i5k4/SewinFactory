using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class WeeklySalaryEntry
    {
        public int Id { get; set; }
        public bool IsPaid  { get; set; }

        public int SeamstressId { get; set; }
        public Seamstress Seamstress { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public DateTime WeekStart { get; set; }  // Понедельник
        public DateTime WeekEnd { get; set; }    // Воскресенье

        public int QuantityCompleted { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }

        public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

    }
}
