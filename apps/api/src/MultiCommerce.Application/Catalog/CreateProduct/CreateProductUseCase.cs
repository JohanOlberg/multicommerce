using MultiCommerce.Application.Interface;
using MultiCommerce.Domain.Catalog;
namespace MultiCommerce.Application.Catalog;

public class CreateProductUseCase
{
    private readonly IProductRepository _repository;
    public CreateProductUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Product product)
    {
        
    }
}