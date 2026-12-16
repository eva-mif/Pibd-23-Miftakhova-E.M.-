namespace RentalApp.Entities
{
    public class RentalItem
    {
        public int Id { get; private set; }
        public int RentalId { get; private set; }
        public int MediaProductId { get; private set; }
        public int Quantity { get; private set; }

        // Для вывода названия диска в таблице
        public string MediaProductTitle { get; set; } = string.Empty;

        public static RentalItem CreateEntity(int id, int rentalId, int mediaProductId, int quantity)
        {
            return new RentalItem { Id = id, RentalId = rentalId, MediaProductId = mediaProductId, Quantity = quantity };
        }
    }
}