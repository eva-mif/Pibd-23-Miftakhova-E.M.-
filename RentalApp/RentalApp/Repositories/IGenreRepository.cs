using RentalApp.Entities;

namespace RentalApp.Repositories
{
    public interface IGenreRepository
    {
        IEnumerable<Genre> ReadGenres();
        Genre ReadGenreById(int id);
        void CreateGenre(Genre genre);
        void UpdateGenre(Genre genre);
        void DeleteGenre(int id);
    }
}