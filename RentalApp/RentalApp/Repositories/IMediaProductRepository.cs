using RentalApp.Entities;

namespace RentalApp.Repositories
{
    public interface IMediaProductRepository
    {
        IEnumerable<MediaProduct> ReadMediaProducts();
        MediaProduct ReadMediaProductById(int id);
        void CreateMediaProduct(MediaProduct product);
        void UpdateMediaProduct(MediaProduct product);
        void DeleteMediaProduct(int id);
    }
}