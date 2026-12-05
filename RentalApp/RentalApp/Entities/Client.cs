namespace RentalApp.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get;  set; } = string.Empty;
        public string LastName { get;  set; } = string.Empty;
        public string Phone { get;  set; } = string.Empty;

        public string FullName => $"{LastName} {FirstName}";

        public static Client CreateEntity(int id, string firstName, string lastName, string phone)
        {
            return new Client
            {
                Id = id,
                FirstName = firstName ?? string.Empty,
                LastName = lastName ?? string.Empty,
                Phone = phone ?? string.Empty
            };
        }
    }
}