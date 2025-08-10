using DataAcces;
using Domain.DTO.WeeklySalaryEntryDto;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApi.Services
{
    public class SalaryService
    {
        private readonly DataBase _context;

        public SalaryService(DataBase context)
        {
            _context = context;
        }

        // Create
        public async Task<WeeklySalaryEntryDto?> CreateAsync(CreateWeeklySalaryEntryDto dto)
        {
            // Проверяем существование швеи и продукта
            var seamstress = await _context.Seamstresses.FindAsync(dto.SeamstressId);
            var product = await _context.Products.FindAsync(dto.ProductId);

            if (seamstress == null || product == null)
                return null;

            var salaryEntry = new WeeklySalaryEntry
            {
                SeamstressId = dto.SeamstressId,
                ProductId = dto.ProductId,
                WeekStart = dto.WeekStart,
                WeekEnd = dto.WeekEnd,
                QuantityCompleted = dto.QuantityCompleted,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.QuantityCompleted * dto.UnitPrice,
                IsPaid = false,
                CalculatedAt = DateTime.UtcNow
            };

            _context.WeeklySalaryEntries.Add(salaryEntry);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(salaryEntry.Id);
        }

        // Read all
        public async Task<List<WeeklySalaryEntryDto>> GetAllAsync()
        {
            return await _context.WeeklySalaryEntries
                .Include(w => w.Seamstress)
                .Include(w => w.Product)
                .Select(w => new WeeklySalaryEntryDto
                {
                    Id = w.Id,
                    IsPaid = w.IsPaid,
                    SeamstressId = w.SeamstressId,
                    SeamstressName = w.Seamstress.FullName,
                    ProductId = w.ProductId,
                    ProductName = w.Product.Name,
                    WeekStart = w.WeekStart,
                    WeekEnd = w.WeekEnd,
                    QuantityCompleted = w.QuantityCompleted,
                    UnitPrice = w.UnitPrice,
                    TotalAmount = w.TotalAmount,
                    CalculatedAt = w.CalculatedAt
                })
                .ToListAsync();
        }

        // Read by Id
        public async Task<WeeklySalaryEntryDto?> GetByIdAsync(int id)
        {
            return await _context.WeeklySalaryEntries
                .Include(w => w.Seamstress)
                .Include(w => w.Product)
                .Where(w => w.Id == id)
                .Select(w => new WeeklySalaryEntryDto
                {
                    Id = w.Id,
                    IsPaid = w.IsPaid,
                    SeamstressId = w.SeamstressId,
                    SeamstressName = w.Seamstress.FullName,
                    ProductId = w.ProductId,
                    ProductName = w.Product.Name,
                    WeekStart = w.WeekStart,
                    WeekEnd = w.WeekEnd,
                    QuantityCompleted = w.QuantityCompleted,
                    UnitPrice = w.UnitPrice,
                    TotalAmount = w.TotalAmount,
                    CalculatedAt = w.CalculatedAt
                })
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task<bool> UpdateAsync(int id, UpdateWeeklySalaryEntryDto dto)
        {
            var existing = await _context.WeeklySalaryEntries.FindAsync(id);
            if (existing == null)
                return false;

            // Проверяем существование швеи и продукта
            var seamstress = await _context.Seamstresses.FindAsync(dto.SeamstressId);
            var product = await _context.Products.FindAsync(dto.ProductId);

            if (seamstress == null || product == null)
                return false;

            existing.SeamstressId = dto.SeamstressId;
            existing.ProductId = dto.ProductId;
            existing.WeekStart = dto.WeekStart;
            existing.WeekEnd = dto.WeekEnd;
            existing.QuantityCompleted = dto.QuantityCompleted;
            existing.UnitPrice = dto.UnitPrice;
            existing.TotalAmount = dto.QuantityCompleted * dto.UnitPrice;
            existing.IsPaid = dto.IsPaid;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var salaryEntry = await _context.WeeklySalaryEntries.FindAsync(id);
            if (salaryEntry == null)
                return false;

            _context.WeeklySalaryEntries.Remove(salaryEntry);
            await _context.SaveChangesAsync();
            return true;
        }

        // Mark as paid
        public async Task<bool> MarkAsPaidAsync(int id)
        {
            var salaryEntry = await _context.WeeklySalaryEntries.FindAsync(id);
            if (salaryEntry == null)
                return false;

            salaryEntry.IsPaid = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // Get unpaid entries
        public async Task<List<WeeklySalaryEntryDto>> GetUnpaidEntriesAsync()
        {
            return await _context.WeeklySalaryEntries
                .Include(w => w.Seamstress)
                .Include(w => w.Product)
                .Where(w => !w.IsPaid)
                .Select(w => new WeeklySalaryEntryDto
                {
                    Id = w.Id,
                    IsPaid = w.IsPaid,
                    SeamstressId = w.SeamstressId,
                    SeamstressName = w.Seamstress.FullName,
                    ProductId = w.ProductId,
                    ProductName = w.Product.Name,
                    WeekStart = w.WeekStart,
                    WeekEnd = w.WeekEnd,
                    QuantityCompleted = w.QuantityCompleted,
                    UnitPrice = w.UnitPrice,
                    TotalAmount = w.TotalAmount,
                    CalculatedAt = w.CalculatedAt
                })
                .ToListAsync();
        }

        // Get entries by seamstress
        public async Task<List<WeeklySalaryEntryDto>> GetBySeamstressIdAsync(int seamstressId)
        {
            return await _context.WeeklySalaryEntries
                .Include(w => w.Seamstress)
                .Include(w => w.Product)
                .Where(w => w.SeamstressId == seamstressId)
                .Select(w => new WeeklySalaryEntryDto
                {
                    Id = w.Id,
                    IsPaid = w.IsPaid,
                    SeamstressId = w.SeamstressId,
                    SeamstressName = w.Seamstress.FullName,
                    ProductId = w.ProductId,
                    ProductName = w.Product.Name,
                    WeekStart = w.WeekStart,
                    WeekEnd = w.WeekEnd,
                    QuantityCompleted = w.QuantityCompleted,
                    UnitPrice = w.UnitPrice,
                    TotalAmount = w.TotalAmount,
                    CalculatedAt = w.CalculatedAt
                })
                .ToListAsync();
        }

        // Get entries by date range
        public async Task<List<WeeklySalaryEntryDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.WeeklySalaryEntries
                .Include(w => w.Seamstress)
                .Include(w => w.Product)
                .Where(w => w.WeekStart >= startDate && w.WeekEnd <= endDate)
                .Select(w => new WeeklySalaryEntryDto
                {
                    Id = w.Id,
                    IsPaid = w.IsPaid,
                    SeamstressId = w.SeamstressId,
                    SeamstressName = w.Seamstress.FullName,
                    ProductId = w.ProductId,
                    ProductName = w.Product.Name,
                    WeekStart = w.WeekStart,
                    WeekEnd = w.WeekEnd,
                    QuantityCompleted = w.QuantityCompleted,
                    UnitPrice = w.UnitPrice,
                    TotalAmount = w.TotalAmount,
                    CalculatedAt = w.CalculatedAt
                })
                .ToListAsync();
        }
    }

}
