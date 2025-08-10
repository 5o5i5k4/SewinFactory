using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.WeeklySalaryEntryDto
{
    public class UpdateWeeklySalaryEntryDto
    {
        [Required]
        public int SeamstressId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public DateTime WeekStart { get; set; }

        [Required]
        public DateTime WeekEnd { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int QuantityCompleted { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public bool IsPaid { get; set; }
    }

}
