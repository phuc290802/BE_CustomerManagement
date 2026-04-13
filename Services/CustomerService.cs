using CustomerManagementAPI.Data;
using CustomerManagementAPI.DTOs;
using CustomerManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagementAPI.Services
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllCustomers(string? statusFilter = null);
        Task<CustomerDto?> GetCustomerById(int id);
        Task<CustomerDto> CreateCustomer(CreateCustomerDto dto);
        Task<CustomerDto?> UpdateCustomer(int id, UpdateCustomerDto dto);
        Task<bool> DeleteCustomer(int id);
    }

    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> GetAllCustomers(string? statusFilter = null)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(c => c.Status == statusFilter);
            }

            var customers = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Source = c.Source,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return customers;
        }

        public async Task<CustomerDto?> GetCustomerById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Phone = customer.Phone,
                Source = customer.Source,
                Status = customer.Status,
                CreatedAt = customer.CreatedAt
            };
        }

        public async Task<CustomerDto> CreateCustomer(CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Source = dto.Source,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Phone = customer.Phone,
                Source = customer.Source,
                Status = customer.Status,
                CreatedAt = customer.CreatedAt
            };
        }

        public async Task<CustomerDto?> UpdateCustomer(int id, UpdateCustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return null;

            if (!string.IsNullOrEmpty(dto.Name)) customer.Name = dto.Name;
            if (!string.IsNullOrEmpty(dto.Phone)) customer.Phone = dto.Phone;
            if (!string.IsNullOrEmpty(dto.Source)) customer.Source = dto.Source;
            if (!string.IsNullOrEmpty(dto.Status)) customer.Status = dto.Status;

            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Phone = customer.Phone,
                Source = customer.Source,
                Status = customer.Status,
                CreatedAt = customer.CreatedAt
            };
        }

        public async Task<bool> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}