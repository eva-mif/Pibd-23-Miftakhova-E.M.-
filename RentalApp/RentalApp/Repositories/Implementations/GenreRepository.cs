using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class GenreRepository : IGenreRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<GenreRepository> _logger;

        public GenreRepository(DataContext context, ILogger<GenreRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void CreateGenre(Genre genre)
        {
            _context.Genres.Add(genre);
            _context.SaveChanges();
        }

        public void UpdateGenre(Genre genre)
        {
            _context.Genres.Update(genre);
            _context.SaveChanges();
        }

        public void DeleteGenre(int id)
        {
            var genre = _context.Genres.Find(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
            }
        }

        public Genre? ReadGenreById(int id) => _context.Genres.AsNoTracking().FirstOrDefault(g => g.Id == id);
        public IEnumerable<Genre> ReadGenres() => _context.Genres.AsNoTracking().ToList();
    }
}