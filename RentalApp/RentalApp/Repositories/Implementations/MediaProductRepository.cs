using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class MediaProductRepository : IMediaProductRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<MediaProductRepository> _logger;

        public MediaProductRepository(DataContext context, ILogger<MediaProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void CreateMediaProduct(MediaProduct product)
        {
            _context.MediaProducts.Add(product);
            _context.SaveChanges();
        }

        public void UpdateMediaProduct(MediaProduct product)
        {
            _context.MediaProducts.Update(product);
            _context.SaveChanges();
        }

        public void DeleteMediaProduct(int id)
        {
            var product = _context.MediaProducts.Find(id);
            if (product != null)
            {
                _context.MediaProducts.Remove(product);
                _context.SaveChanges();
            }
        }

        public MediaProduct? ReadMediaProductById(int id)
        {
            return (from p in _context.MediaProducts.AsNoTracking()
                    join g in _context.Genres on p.GenreId equals g.Id into gj
                    from g in gj.DefaultIfEmpty()
                    where p.Id == id
                    select new MediaProduct
                    {
                        Id = p.Id,
                        Title = p.Title,
                        GenreId = p.GenreId,
                        Format = p.Format,
                        Price = p.Price,
                        GenreName = g != null ? g.Name : ""
                    }).FirstOrDefault();
        }

        public IEnumerable<MediaProduct> ReadMediaProducts()
        {
            return (from p in _context.MediaProducts.AsNoTracking()
                    join g in _context.Genres on p.GenreId equals g.Id into gj
                    from g in gj.DefaultIfEmpty()
                    select new MediaProduct
                    {
                        Id = p.Id,
                        Title = p.Title,
                        GenreId = p.GenreId,
                        Format = p.Format,
                        Price = p.Price,
                        GenreName = g != null ? g.Name : ""
                    }).ToList();
        }
    }
}