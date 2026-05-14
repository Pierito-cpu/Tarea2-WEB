using UESAN.SHOPPING.CORE.core.Entities;

namespace UESAN.SHOPPING.CORE.core.Interfaces
{
    public interface IProductRepository
    {
        Task CreateProduct(Product product);
        Task DeleteProduct(int id);
        Task<IEnumerable<Product>> GetProducts();
        Task<Product> GetProductById(int id);
        Task UpdateProduct(Product product);
    }
}
