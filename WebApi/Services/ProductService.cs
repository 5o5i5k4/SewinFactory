using DataAcces;
using Domain.DTO.ProductDTO;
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
    public class ProductService
    {

        private readonly DataBase _context;

        public ProductService(DataBase context)
        {
            _context = context;
        }

        // Create
        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                TotalUnits = dto.TotalUnits,
                UnitPrice = dto.UnitPrice,
                DateCreated = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(product.Id);
        }

        // Read all
        public async Task<List<ProductDto>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Assignments)
                    .ThenInclude(a => a.Seamstress)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    TotalUnits = p.TotalUnits,
                    UnitPrice = p.UnitPrice,
                    DateCreated = p.DateCreated,
                    Assignments = p.Assignments.Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        SeamstressId = a.SeamstressId,
                        SeamstressName = a.Seamstress.FullName,
                        ProductId = a.ProductId,
                        ProductName = p.Name,
                        QuantityAssigned = a.QuantityAssigned,
                        AssignmentDate = a.AssignmentDate
                    }).ToList()
                })
                .ToListAsync();
        }

        // Read by Id
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Assignments)
                    .ThenInclude(a => a.Seamstress)
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    TotalUnits = p.TotalUnits,
                    UnitPrice = p.UnitPrice,
                    DateCreated = p.DateCreated,
                    Assignments = p.Assignments.Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        SeamstressId = a.SeamstressId,
                        SeamstressName = a.Seamstress.FullName,
                        ProductId = a.ProductId,
                        ProductName = p.Name,
                        QuantityAssigned = a.QuantityAssigned,
                        AssignmentDate = a.AssignmentDate
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return false;

            existing.Name = dto.Name;
            existing.TotalUnits = dto.TotalUnits;
            existing.UnitPrice = dto.UnitPrice;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get products with low stock (например, когда осталось менее 10% от общего количества)
        public async Task<List<ProductDto>> GetLowStockProductsAsync(double threshold = 0.1)
        {
            return await _context.Products
                .Include(p => p.Assignments)
                    .ThenInclude(a => a.Seamstress)
                .Where(p => p.Assignments.Sum(a => a.QuantityAssigned) >= p.TotalUnits * threshold)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    TotalUnits = p.TotalUnits,
                    UnitPrice = p.UnitPrice,
                    DateCreated = p.DateCreated,
                    Assignments = p.Assignments.Select(a => new AssignmentDto
                    {
                        Id = a.Id,
                        SeamstressId = a.SeamstressId,
                        SeamstressName = a.Seamstress.FullName,
                        ProductId = a.ProductId,
                        ProductName = p.Name,
                        QuantityAssigned = a.QuantityAssigned,
                        AssignmentDate = a.AssignmentDate
                    }).ToList()
                })
                .ToListAsync();
        }

        // Get available units for product (сколько еще можно выдать)
        public async Task<int> GetAvailableUnitsAsync(int productId)
        {
            var product = await _context.Products
                .Include(p => p.Assignments)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                return 0;

            var assignedUnits = product.Assignments.Sum(a => a.QuantityAssigned);
            return product.TotalUnits - assignedUnits;
        }

    }
}
