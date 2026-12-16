using Microsoft.Data.Sqlite;

namespace RentalApp
{
    public static class DbInitializer
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Clients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Phone TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Post INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Genres (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS MediaProducts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    GenreId INTEGER REFERENCES Genres(Id) ON DELETE CASCADE,
                    Format INTEGER NOT NULL,
                    Price REAL NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Rentals (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId INTEGER REFERENCES Clients(Id) ON DELETE CASCADE,
                    EmployeeId INTEGER REFERENCES Employees(Id) ON DELETE CASCADE,
                    RentalDate TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS RentalItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    RentalId INTEGER REFERENCES Rentals(Id) ON DELETE CASCADE,
                    MediaProductId INTEGER REFERENCES MediaProducts(Id) ON DELETE CASCADE,
                    Quantity INTEGER NOT NULL
                );
            ";
            command.ExecuteNonQuery();
        }
    }
}