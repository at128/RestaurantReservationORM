using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantReservation.Db.Respositories
{
    public class QueryRepository
    {
        private readonly RestaurantReservationDbContext _context;

        public QueryRepository(RestaurantReservationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        public async Task<List<Employee>> ListManagersAsync()
        {
            return await _context.Employees
                .Include(e => e.Restaurant)
                .Where(e => e.Position == "Manager")
                .ToListAsync();
        }


        public async Task<List<Reservation>> GetReservationsByCustomerAsync(int customerId)
        {
            return await _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.Table)
                    .ThenInclude(t => t.Restaurant)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();
        }



        public async Task<List<Order>> ListOrdersAndMenuItemsAsync(int reservationId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                .Include(o => o.Employee)
                .Include(o => o.Reservation)
                .Where(o => o.ReservationId == reservationId)
                .ToListAsync();
        }



        public async Task<List<MenuItem>> ListOrderedMenuItemsAsync(int reservationId)
        {
            return await _context.OrderItems
                .Include(oi => oi.MenuItem)
                .Where(oi => oi.Order.ReservationId == reservationId)
                .Select(oi => oi.MenuItem)
                .Distinct()
                .ToListAsync();
        }



        public async Task<decimal> CalculateAverageOrderAmountAsync(int employeeId)
        {
            var averageAmount = await _context.Orders
                .Where(o => o.EmployeeId == employeeId)
                .AverageAsync(o => (decimal?)o.TotalAmount);

            return averageAmount ?? 0;
        }
    }
}
