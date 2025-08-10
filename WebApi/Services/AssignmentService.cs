using DataAcces;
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
    public class AssignmentService
    {
        private readonly DataBase _context;

        public AssignmentService(DataBase context)
        {
            _context = context;
        }

        // Create
        public async Task< AssignmentDto?> CreateAsync(CreateSewingAssignmentDto dto)
        {
            // Проверяем существование швеи и продукта
            var seamstress = await _context.Seamstresses.FindAsync(dto.SeamstressId);
            var product = await _context.Products.FindAsync(dto.ProductId);

            if (seamstress == null || product == null)
                return null;

            var assignment = new SewingAssignment
            {
                SeamstressId = dto.SeamstressId,
                ProductId = dto.ProductId,
                QuantityAssigned = dto.QuantityAssigned,
                AssignmentDate = DateTime.UtcNow
            };

            _context.SewingAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(assignment.Id);
        }

        // Read all
        public async Task<List<AssignmentDto>> GetAllAsync()
        {
            return await _context.SewingAssignments
                .Include(a => a.Seamstress)
                .Include(a => a.Product)
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    SeamstressId = a.SeamstressId,
                    SeamstressName = a.Seamstress.FullName,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    QuantityAssigned = a.QuantityAssigned,
                    AssignmentDate = a.AssignmentDate
                })
                .ToListAsync();
        }

        // Read by Id
        public async Task<AssignmentDto?> GetByIdAsync(int id)
        {
            return await _context.SewingAssignments
                .Include(a => a.Seamstress)
                .Include(a => a.Product)
                .Where(a => a.Id == id)
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    SeamstressId = a.SeamstressId,
                    SeamstressName = a.Seamstress.FullName,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    QuantityAssigned = a.QuantityAssigned,
                    AssignmentDate = a.AssignmentDate
                })
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task<bool> UpdateAsync(int id, UpdateSewingAssignmentDto dto)
        {
            var existing = await _context.SewingAssignments.FindAsync(id);
            if (existing == null)
                return false;

            // Проверяем существование швеи и продукта
            var seamstress = await _context.Seamstresses.FindAsync(dto.SeamstressId);
            var product = await _context.Products.FindAsync(dto.ProductId);

            if (seamstress == null || product == null)
                return false;

            existing.SeamstressId = dto.SeamstressId;
            existing.ProductId = dto.ProductId;
            existing.QuantityAssigned = dto.QuantityAssigned;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var assignment = await _context.SewingAssignments.FindAsync(id);
            if (assignment == null)
                return false;

            _context.SewingAssignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get assignments by seamstress
        public async Task<List<AssignmentDto>> GetBySeamstressIdAsync(int seamstressId)
        {
            return await _context.SewingAssignments
                .Include(a => a.Seamstress)
                .Include(a => a.Product)
                .Where(a => a.SeamstressId == seamstressId)
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    SeamstressId = a.SeamstressId,
                    SeamstressName = a.Seamstress.FullName,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    QuantityAssigned = a.QuantityAssigned,
                    AssignmentDate = a.AssignmentDate
                })
                .ToListAsync();
        }

        // Get assignments by product
        public async Task<List<AssignmentDto>> GetByProductIdAsync(int productId)
        {
            return await _context.SewingAssignments
                .Include(a => a.Seamstress)
                .Include(a => a.Product)
                .Where(a => a.ProductId == productId)
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    SeamstressId = a.SeamstressId,
                    SeamstressName = a.Seamstress.FullName,
                    ProductId = a.ProductId,
                    ProductName = a.Product.Name,
                    QuantityAssigned = a.QuantityAssigned,
                    AssignmentDate = a.AssignmentDate
                })
                .ToListAsync();
        }

    }
}
