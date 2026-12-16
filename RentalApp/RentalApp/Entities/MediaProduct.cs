using RentalApp.Enums;

namespace RentalApp.Entities
{
    public class MediaProduct
    {
        public int Id { get;  set; }
        public string Title { get;  set; } = string.Empty;
        public int GenreId { get;  set; }
        public MediaFormat Format { get;  set; }
        public decimal Price { get;  set; }

        // Для вывода названия жанра (JOIN-запрос)
        public string GenreName { get; set; } = string.Empty;

        public static MediaProduct CreateEntity(int id, string title, int genreId, MediaFormat format, decimal price)
        {
            return new MediaProduct
            {
                Id = id,
                Title = title ?? string.Empty,
                GenreId = genreId,
                Format = format,
                Price = price
            };
        }
    }
}