using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.WeeklySalaryEntryDto
{
    // DTO для возврата записи зарплаты
    public class WeeklySalaryEntryDto
    {
        public int Id { get; set; }
        public bool IsPaid { get; set; }
        public int SeamstressId { get; set; }
        public string SeamstressName { get; set; } = null!;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public DateTime WeekStart { get; set; }
        public DateTime WeekEnd { get; set; }
        public int QuantityCompleted { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CalculatedAt { get; set; }
    }
}
