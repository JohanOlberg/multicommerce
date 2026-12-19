using MultiCommerce.Domain.Catalog;

namespace MultiCommerce.Application.Catalog.Interface;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken token);
}