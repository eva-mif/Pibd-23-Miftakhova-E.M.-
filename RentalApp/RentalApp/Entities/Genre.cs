namespace RentalApp.Entities
{
    public class Genre
    {
        public int Id { get;  set; }
        public string Name { get;  set; } = string.Empty;

        public static Genre CreateEntity(int id, string name)
        {
            return new Genre { Id = id, Name = name ?? string.Empty };
        }
    }
}