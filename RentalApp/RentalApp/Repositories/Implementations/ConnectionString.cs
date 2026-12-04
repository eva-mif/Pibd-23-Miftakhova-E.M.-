namespace RentalApp.Repositories.Implementations
{
    // Я переименовал класс в SqliteConnectionString
    public class SqliteConnectionString : IConnectionString
    {
        public string ConnectionString => "Data Source=RentalDB.db;";
    }
}