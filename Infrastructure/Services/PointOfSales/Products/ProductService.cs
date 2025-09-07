using Domain.Entities.PointOfSales.Products;
using Persistence.Contexts;
using Persistence.Repositories.GenericRepository;

namespace Infrastructure.Services.PointOfSales.Products
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<PosDbContext, Product> _genericRepository;

        public ProductService(IGenericRepository<PosDbContext, Product> genericRepository)
        {
            _genericRepository = genericRepository;
        }

        public Task AddProduct(Product product)
        {
            if(product is not null)
            {
                _genericRepository.Create(product);
            }

            throw new ArgumentNullException(nameof(product));
        }

        public async Task DeleteProduct(Guid productId)
        {
            if(productId != Guid.Empty)
            {
                await _genericRepository.Delete(productId);
            }

            throw new ArgumentNullException(nameof(productId));
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _genericRepository.GetAllTopOrderBy(100, false, x => x.Id);
        }

        public async Task<Product?> GetProductById(Guid productId)
        {
            if(productId != Guid.Empty)
            {
               return await _genericRepository.GetById(productId);
            }

            throw new ArgumentNullException(nameof(productId));
        }

        public async Task UpdateProduct(Product product)
        {
            if (product is not null)
            {
                await _genericRepository.Update(product);
            }

            throw new ArgumentNullException(nameof(product));
        }
    }
}
