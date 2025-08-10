using Domain.DTO.SewingAssignmentDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.SeamstressDTO
{
    public class SeamstressDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public DateTime DateJoined { get; set; }
        public List<AssignmentDto> Assignments { get; set; } = new();
    }
}
