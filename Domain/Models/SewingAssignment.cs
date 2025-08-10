using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class SewingAssignment
    {
        public int Id { get; set; }

        public int SeamstressId { get; set; }
        public Seamstress Seamstress { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int QuantityAssigned { get; set; }       // Сколько выдано
        //public int QuantityCompleted { get; set; }      // Сколько реально сшито
        public DateTime AssignmentDate { get; set; }    // Дата выдачи кроя

    }
}
