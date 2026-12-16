using Dapper;
using Microsoft.Data.Sqlite;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class RentalItemRepository : IRentalItemRepository
    {
        private readonly IConnectionString _connectionString;

        public RentalItemRepository(IConnectionString connectionString)
        {
            _connectionString = connectionString;
        }

        public void CreateRentalItem(RentalItem item)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"INSERT INTO RentalItems (RentalId, MediaProductId, Quantity) 
                          VALUES (@RentalId, @MediaProductId, @Quantity)";
            connection.Execute(query, item);
        }

        public IEnumerable<RentalItem> ReadRentalItems()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"SELECT ri.*, mp.Title as MediaProductTitle 
                          FROM RentalItems ri
                          LEFT JOIN MediaProducts mp ON ri.MediaProductId = mp.Id";
            return connection.Query<RentalItem>(query);
        }
    }
}