using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class MediaProductRepository : IMediaProductRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<MediaProductRepository> _logger;

        public MediaProductRepository(IConnectionString connectionString, ILogger<MediaProductRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateMediaProduct(MediaProduct product)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"INSERT INTO MediaProducts (Title, GenreId, Format, Price) 
                          VALUES (@Title, @GenreId, @Format, @Price)";
            connection.Execute(query, product);
        }

        public void UpdateMediaProduct(MediaProduct product)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"UPDATE MediaProducts 
                          SET Title=@Title, GenreId=@GenreId, Format=@Format, Price=@Price 
                          WHERE Id=@Id";
            connection.Execute(query, product);
        }

        public void DeleteMediaProduct(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("DELETE FROM MediaProducts WHERE Id=@id", new { id });
        }

        public MediaProduct? ReadMediaProductById(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"SELECT p.*, g.Name as GenreName 
                          FROM MediaProducts p
                          LEFT JOIN Genres g ON p.GenreId = g.Id
                          WHERE p.Id=@id";
            return connection.QueryFirstOrDefault<MediaProduct>(query, new { id });
        }

        public IEnumerable<MediaProduct> ReadMediaProducts()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            var query = @"SELECT p.*, g.Name as GenreName 
                          FROM MediaProducts p
                          LEFT JOIN Genres g ON p.GenreId = g.Id";
            return connection.Query<MediaProduct>(query);
        }
    }
}