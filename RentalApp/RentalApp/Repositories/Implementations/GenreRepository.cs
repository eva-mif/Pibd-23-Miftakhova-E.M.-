using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class GenreRepository : IGenreRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<GenreRepository> _logger;

        public GenreRepository(IConnectionString connectionString, ILogger<GenreRepository> logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        public void CreateGenre(Genre genre)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("INSERT INTO Genres (Name) VALUES (@Name)", genre);
        }

        public void UpdateGenre(Genre genre)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("UPDATE Genres SET Name=@Name WHERE Id=@Id", genre);
        }

        public void DeleteGenre(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            connection.Execute("DELETE FROM Genres WHERE Id=@id", new { id });
        }

        public Genre? ReadGenreById(int id)
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.QueryFirstOrDefault<Genre>("SELECT * FROM Genres WHERE Id=@id", new { id });
        }

        public IEnumerable<Genre> ReadGenres()
        {
            using var connection = new SqliteConnection(_connectionString.ConnectionString);
            return connection.Query<Genre>("SELECT * FROM Genres");
        }
    }
}