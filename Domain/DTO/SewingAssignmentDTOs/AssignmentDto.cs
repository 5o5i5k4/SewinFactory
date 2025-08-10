using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.SewingAssignmentDTOs
{
    public class AssignmentDto
    {
        public int Id { get; set; }
        public int SeamstressId { get; set; }
        public string SeamstressName { get; set; } = null!;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int QuantityAssigned { get; set; }
        public DateTime AssignmentDate { get; set; }
    }
}
