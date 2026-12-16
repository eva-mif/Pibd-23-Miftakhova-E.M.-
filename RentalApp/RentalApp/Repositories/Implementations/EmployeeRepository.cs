using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<EmployeeRepository> _logger;

        public EmployeeRepository(DataContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void CreateEmployee(Employee employee)
        {
            _logger.LogInformation("Добавление работника");
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

        public Employee? ReadEmployeeById(int id)
        {
            // AsNoTracking() говорит EF Core: "Просто прочитай и забудь".
            // Теперь объект не будет отслеживаться, и конфликта при обновлении не возникнет.
            return _context.Employees.AsNoTracking().FirstOrDefault(e => e.Id == id);
        }
        public IEnumerable<Employee> ReadEmployees()
        {
            // AsNoTracking() отключает кэширование, и данные всегда будут свежими
            return _context.Employees.AsNoTracking().ToList();
        }
    }
}