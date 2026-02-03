using SimpleStore.Entities;
using SimpleStore.Repositories;
using SimpleStore.Repositories.Interface;
using SimpleStore.Services.Interface;

public class ProductService : IProductService
{
    private IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product> Add(Product product)
    {
        
        return await _productRepository.Add(product);;
    }

    public async Task<Product> Update( Product product)
    {
        
        return await _productRepository.Update(product);
    }

    public async Task<List<Product>> GetAllProducts()
    {
        return await _productRepository.GetAllProducts();
    }
    
     public Product GetProductById(int id)
    {
        return _productRepository.GetProductById(id);
    }

    public async Task<Product> DeleteProduct(int id)
    {
        return await _productRepository.DeleteProduct(id);
    }

    public async Task<List<Dictionary<string, Object>>> GetCategoryWiseProductCount()
    {
        return await _productRepository.GetCategoryWiseProductCount();
    }
}