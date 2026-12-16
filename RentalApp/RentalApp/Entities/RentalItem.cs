using System.ComponentModel.DataAnnotations.Schema; // <--- Убедись, что эта строка есть

namespace RentalApp.Entities
{
    public class RentalItem
    {
        public int Id { get; set; }
        public int RentalId { get; set; }
        public int MediaProductId { get; set; }
        public int Quantity { get; set; }

        // ВОТ СЮДА ДОБАВЬ АТРИБУТ:
        [NotMapped]
        public string? MediaProductTitle { get; set; }

        public RentalItem() { }
        public static RentalItem CreateEntity(int id, int rentalId, int mediaProductId, int quantity)
        {
            return new RentalItem { Id = id, RentalId = rentalId, MediaProductId = mediaProductId, Quantity = quantity };
        }
    }
}