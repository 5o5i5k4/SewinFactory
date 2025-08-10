using Domain.DTO.SeamstressDTO;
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
    public class SeamstressController : ControllerBase
    {
        private readonly SeamstressService _service;

        public SeamstressController(SeamstressService service)
        {
            _service = service;
        }

        // GET: api/Seamstress
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var seamstresses = await _service.GetAllAsync();
            return Ok(seamstresses);
        }

        // GET: api/Seamstress/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var seamstress = await _service.GetByIdAsync(id);
            if (seamstress == null)
                return NotFound();
            return Ok(seamstress);
        }

        // POST: api/Seamstress
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSeamstressDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/Seamstress/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSeamstressDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateAsync(id, dto);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // DELETE: api/Seamstress/5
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
