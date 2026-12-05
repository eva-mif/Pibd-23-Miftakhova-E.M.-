using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class RentalRepository : IRentalRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<RentalRepository> _logger;

        public RentalRepository(DataContext context, ILogger<RentalRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void CreateRental(Rental rental)
        {
            _logger.LogInformation("Добавление проката");
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                // EF Core сам сохранит и сам прокат, и привязанные к нему RentalItems
                _context.Rentals.Add(rental);
                _context.SaveChanges();

                transaction.Commit();
                _logger.LogInformation("Прокат успешно добавлен");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка транзакции, изменения отменены");
                throw;
            }
        }

        public Rental? ReadRentalById(int id)
        {
            var rental = _context.Rentals.Find(id);
            if (rental != null)
            {
                var items = _context.RentalItems.Where(ri => ri.RentalId == id).ToList();
                rental.SetRentalItems(items);
            }
            return rental;
        }

        public IEnumerable<Rental> ReadRentals()
        {
            // Используем LINQ, чтобы подтянуть имена клиентов и сотрудников
            return (from r in _context.Rentals
                    join c in _context.Clients on r.ClientId equals c.Id into cj
                    from c in cj.DefaultIfEmpty()
                    join e in _context.Employees on r.EmployeeId equals e.Id into ej
                    from e in ej.DefaultIfEmpty()
                    select new Rental
                    {
                        Id = r.Id,
                        ClientId = r.ClientId,
                        EmployeeId = r.EmployeeId,
                        RentalDate = r.RentalDate,
                        ClientFullName = c != null ? c.LastName + " " + c.FirstName : "",
                        EmployeeFullName = e != null ? e.LastName + " " + e.FirstName : ""
                    }).ToList();
        }
    }
}