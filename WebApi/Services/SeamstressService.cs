using DataAcces;
using Domain.DTO.SeamstressDTO;
using Domain.DTO.SewingAssignmentDto;
using Domain.DTO.SewingAssignmentDTOs;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApi.Services
{
    public class SeamstressService
    {
        private readonly DataBase _context;

        public SeamstressService(DataBase context)
        {
            _context = context;
        }

        // Create
        public async Task<SeamstressDto> CreateAsync(CreateSeamstressDto dto)
        {
            var seamstress = new Seamstress
            {
                FullName = dto.FullName,
                DateJoined = DateTime.UtcNow
            };

            _context.Seamstresses.Add(seamstress);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(seamstress.Id);
        }

        // Read all
        public async Task<List<SeamstressDto>> GetAllAsync()
        {
            return await _context.Seamstresses
                .Include(s => s.Assignments)
                    .ThenInclude(a => a.Product)
                .Select(s => new SeamstressDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    DateJoined = s.DateJoined,
                    Assignments = s.Assignments.Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        SeamstressId = a.SeamstressId,
                        SeamstressName = a.Seamstress.FullName,
                        ProductId = a.ProductId,
                        ProductName = a.Product.Name,
                        QuantityAssigned = a.QuantityAssigned,
                        AssignmentDate = a.AssignmentDate
                    }).ToList()
                })
                .ToListAsync();
        }

        // Read by Id
        public async Task<SeamstressDto?> GetByIdAsync(int id)
        {
            return await _context.Seamstresses
                .Include(s => s.Assignments)
                    .ThenInclude(a => a.Product)
                .Where(s => s.Id == id)
                .Select(s => new SeamstressDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    DateJoined = s.DateJoined,
                    Assignments = s.Assignments.Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        SeamstressId = a.SeamstressId,
                        SeamstressName = a.Seamstress.FullName,
                        ProductId = a.ProductId,
                        ProductName = a.Product.Name,
                        QuantityAssigned = a.QuantityAssigned,
                        AssignmentDate = a.AssignmentDate
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task<bool> UpdateAsync(int id, UpdateSeamstressDto dto)
        {
            var existing = await _context.Seamstresses.FindAsync(id);
            if (existing == null)
                return false;

            existing.FullName = dto.FullName;
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var seamstress = await _context.Seamstresses.FindAsync(id);
            if (seamstress == null)
                return false;

            _context.Seamstresses.Remove(seamstress);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
