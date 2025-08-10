using Domain.DTO.SewingAssignmentDto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApi.Services;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SewingAssignmentController : ControllerBase
    {
        private readonly AssignmentService _service;

        public SewingAssignmentController(AssignmentService service)
        {
            _service = service;
        }

        // GET: api/SewingAssignment
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _service.GetAllAsync();
            return Ok(assignments);
        }

        // GET: api/SewingAssignment/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var assignment = await _service.GetByIdAsync(id);
            if (assignment == null)
                return NotFound();
            return Ok(assignment);
        }

        // GET: api/SewingAssignment/seamstress/5
        [HttpGet("seamstress/{seamstressId}")]
        public async Task<IActionResult> GetBySeamstressId(int seamstressId)
        {
            var assignments = await _service.GetBySeamstressIdAsync(seamstressId);
            return Ok(assignments);
        }

        // GET: api/SewingAssignment/product/5
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var assignments = await _service.GetByProductIdAsync(productId);
            return Ok(assignments);
        }

        // POST: api/SewingAssignment
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSewingAssignmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            if (created == null)
                return BadRequest("Seamstress or Product not found");

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/SewingAssignment/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSewingAssignmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateAsync(id, dto);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // DELETE: api/SewingAssignment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
