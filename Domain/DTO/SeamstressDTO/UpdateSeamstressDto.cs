using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.SeamstressDTO
{
    public class UpdateSeamstressDto
    {
        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = null!;
    }
}
