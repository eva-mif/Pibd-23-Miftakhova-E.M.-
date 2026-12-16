using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class RentalRepository : IRentalRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<RentalRepository> _logger;

        public RentalRepository(IConnectionString connectionString, ILogger<RentalRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateRental(Rental rental)
        {
            _logger.LogInformation("Добавление проката");
            try
            {
                using var connection = new SqliteConnection(_connectionString.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();

                try
                {
                    var queryInsert = @"
                        INSERT INTO Rentals (ClientId, EmployeeId, RentalDate) 
                        VALUES (@ClientId, @EmployeeId, @RentalDate);
                        SELECT last_insert_rowid();";

                    var rentalId = connection.QuerySingle<int>(queryInsert, rental, transaction);

                    var querySubInsert = @"
                        INSERT INTO RentalItems (RentalId, MediaProductId, Quantity) 
                        VALUES (@rentalId, @MediaProductId, @Quantity)";

                    foreach (var item in rental.RentalItems)
                    {
                        connection.Execute(querySubInsert,
                            new { rentalId, item.MediaProductId, item.Quantity },
                            transaction);
                    }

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении проката");
                throw;
            }
        }

        public Rental? ReadRentalById(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var rental = connection.QueryFirstOrDefault<Rental>("SELECT * FROM Rentals WHERE Id=@id", new { id });

            if (rental != null)
            {
                var items = connection.Query<RentalItem>(
                    @"SELECT ri.*, mp.Title as MediaProductTitle 
                      FROM RentalItems ri
                      LEFT JOIN MediaProducts mp ON ri.MediaProductId = mp.Id
                      WHERE ri.RentalId = @id", new { id }).ToList();
                rental.SetRentalItems(items);
            }
            return rental;
        }

        public IEnumerable<Rental> ReadRentals()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"
                SELECT r.*, c.LastName || ' ' || c.FirstName as ClientFullName, e.LastName || ' ' || e.FirstName as EmployeeFullName
                FROM Rentals r
                LEFT JOIN Clients c ON r.ClientId = c.Id
                LEFT JOIN Employees e ON r.EmployeeId = e.Id";

            return connection.Query<Rental>(query);
        }
    }
}