using RentalApp.Entities;

namespace RentalApp.Repositories
{
    public interface IRentalItemRepository
    {
        IEnumerable<RentalItem> ReadRentalItems();
        void CreateRentalItem(RentalItem item);
    }
}