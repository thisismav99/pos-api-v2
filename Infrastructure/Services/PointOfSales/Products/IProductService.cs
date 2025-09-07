using Domain.Entities.PointOfSales.Products;

namespace Infrastructure.Services.PointOfSales.Products
{
    public interface IProductService
    {
        Task AddProduct(Product product);
        Task UpdateProduct(Product product);
        Task DeleteProduct(Guid productId);
        Task<Product?> GetProductById(Guid productId);
        Task<List<Product>> GetAllProducts();
    }
}
