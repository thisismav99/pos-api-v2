using Application.DTO.PointOfSales.Products;
using Infrastructure.Services.PointOfSales.Products;
using MediatR;

namespace Application.Commands.PointOfSales.Products
{
    public record AddProduct(AddProductDTO addProductDTO) : IRequest<List<string>>;

    public class AddProductCommandHandler : IRequestHandler<AddProduct, List<string>>
    {
        private readonly IProductService _productService;

        public AddProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public Task<List<string>> Handle(AddProduct request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
