using RentalApp.Entities;

namespace RentalApp.Repositories
{
    public interface IRentalRepository
    {
        IEnumerable<Rental> ReadRentals();
        Rental ReadRentalById(int id);
        void CreateRental(Rental rental);
    }
}