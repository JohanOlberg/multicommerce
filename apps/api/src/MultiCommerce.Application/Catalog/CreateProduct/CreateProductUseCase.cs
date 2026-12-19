using MultiCommerce.Application.Catalog.Interface;
using MultiCommerce.Domain.Catalog;
namespace MultiCommerce.Application.Catalog.CreateProduct;

public class CreateProductUseCase
{
    private readonly IProductRepository _repository;
    public CreateProductUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateProductResponse> ExecuteAsync(CreateProductRequest request, CancellationToken token)
    {
        var product = new Product(request.Name, request.Description, request.Price);
        await _repository.AddAsync(product, token);

        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.IsActive,
            product.CreatedAt
            );
    }
}