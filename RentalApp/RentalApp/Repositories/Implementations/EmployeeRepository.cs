using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(IConnectionString connectionString, ILogger<EmployeeRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateEmployee(Employee employee)
        {
            _logger.LogInformation("Добавление работника");
            try
            {
                using var connection = new SqliteConnection(_connectionString.ConnectionString);
                var query = @"INSERT INTO Employees (FirstName, LastName, Post) 
                              VALUES (@FirstName, @LastName, @Post)";
                connection.Execute(query, employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении работника");
                throw;
            }
        }

        public void UpdateEmployee(Employee employee)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"UPDATE Employees 
                          SET FirstName=@FirstName, LastName=@LastName, Post=@Post 
                          WHERE Id=@Id";
            connection.Execute(query, employee);
        }

        public void DeleteEmployee(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("DELETE FROM Employees WHERE Id=@id", new { id });
        }

        public Employee? ReadEmployeeById(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.QueryFirstOrDefault<Employee>("SELECT * FROM Employees WHERE Id=@id", new { id });
        }

        public IEnumerable<Employee> ReadEmployees()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.Query<Employee>("SELECT * FROM Employees");
        }
    }
}