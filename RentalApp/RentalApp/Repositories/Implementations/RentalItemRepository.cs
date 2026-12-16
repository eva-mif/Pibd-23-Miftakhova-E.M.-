using Microsoft.EntityFrameworkCore;
using RentalApp.Entities;

namespace RentalApp.Repositories.Implementations
{
    public class RentalItemRepository : IRentalItemRepository
    {
        private readonly DataContext _context;

        public RentalItemRepository(DataContext context)
        {
            _context = context;
        }

        public void CreateRentalItem(RentalItem item)
        {
            _context.RentalItems.Add(item);
            _context.SaveChanges();
        }

        public IEnumerable<RentalItem> ReadRentalItems() => _context.RentalItems.AsNoTracking().ToList();
    }
}