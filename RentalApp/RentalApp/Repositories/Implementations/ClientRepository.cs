using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class ClientRepository : IClientRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<ClientRepository> _logger;

        public ClientRepository(IConnectionString connectionString, ILogger<ClientRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateClient(Client client)
        {
            _logger.LogInformation("Добавление клиента");
            try
            {
                using var connection = new SqliteConnection(_connectionString.ConnectionString);
                var query = @"INSERT INTO Clients (FirstName, LastName, Phone) 
                              VALUES (@FirstName, @LastName, @Phone)";
                connection.Execute(query, client);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении клиента");
                throw;
            }
        }

        public void UpdateClient(Client client)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"UPDATE Clients 
                          SET FirstName=@FirstName, LastName=@LastName, Phone=@Phone 
                          WHERE Id=@Id";
            connection.Execute(query, client);
        }

        public void DeleteClient(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("DELETE FROM Clients WHERE Id=@id", new { id });
        }

        public Client? ReadClientById(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.QueryFirstOrDefault<Client>("SELECT * FROM Clients WHERE Id=@id", new { id });
        }

        public IEnumerable<Client> ReadClients()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.Query<Client>("SELECT * FROM Clients");
        }
    }
}