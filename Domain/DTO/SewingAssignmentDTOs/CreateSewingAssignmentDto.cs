using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.SewingAssignmentDto
{
    public class CreateSewingAssignmentDto
    {
        [Required]
        public int SeamstressId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int QuantityAssigned { get; set; }
    }

}
