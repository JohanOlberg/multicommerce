using MultiCommerce.Domain.Catalog;

namespace MultiCommerce.Application.Interface;

public interface IProductRepository
{
    Task AddAsync(Product product);
}