using Domain.DTO.WeeklySalaryEntryDto;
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
    public class WeeklySalaryEntryController : ControllerBase
    {
        private readonly SalaryService _service;

        public WeeklySalaryEntryController(SalaryService service)
        {
            _service = service;
        }

        // GET: api/WeeklySalaryEntry
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _service.GetAllAsync();
            return Ok(entries);
        }

        // GET: api/WeeklySalaryEntry/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entry = await _service.GetByIdAsync(id);
            if (entry == null)
                return NotFound();
            return Ok(entry);
        }

        // GET: api/WeeklySalaryEntry/seamstress/5
        [HttpGet("seamstress/{seamstressId}")]
        public async Task<IActionResult> GetBySeamstressId(int seamstressId)
        {
            var entries = await _service.GetBySeamstressIdAsync(seamstressId);
            return Ok(entries);
        }

        // GET: api/WeeklySalaryEntry/unpaid
        [HttpGet("unpaid")]
        public async Task<IActionResult> GetUnpaidEntries()
        {
            var entries = await _service.GetUnpaidEntriesAsync();
            return Ok(entries);
        }

        // GET: api/WeeklySalaryEntry/daterange?startDate=2023-01-01&endDate=2023-12-31
        [HttpGet("daterange")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var entries = await _service.GetByDateRangeAsync(startDate, endDate);
            return Ok(entries);
        }

        // POST: api/WeeklySalaryEntry
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWeeklySalaryEntryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            if (created == null)
                return BadRequest("Seamstress or Product not found");

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/WeeklySalaryEntry/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWeeklySalaryEntryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateAsync(id, dto);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // PUT: api/WeeklySalaryEntry/5/markpaid
        [HttpPut("{id}/markpaid")]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var result = await _service.MarkAsPaidAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

        // DELETE: api/WeeklySalaryEntry/5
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
