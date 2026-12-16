using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class ClientRepository : IClientRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ClientRepository> _logger;

        public ClientRepository(DataContext context, ILogger<ClientRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void CreateClient(Client client)
        {
            _logger.LogInformation("Добавление клиента");
            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        public void UpdateClient(Client client)
        {
            _context.Clients.Update(client);
            _context.SaveChanges();
        }

        public void DeleteClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
            }
        }

        public Client? ReadClientById(int id) => _context.Clients.AsNoTracking().FirstOrDefault(c => c.Id == id);
        public IEnumerable<Client> ReadClients() => _context.Clients.AsNoTracking().ToList();
    }
}