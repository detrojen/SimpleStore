using SimpleStore.Entities;

namespace SimpleStore.Services.Interface;

public interface IProductService
{
    Task<Product> Add(Product product);

     Task<Product> Update( Product product);
    
    Task<List<Product>> GetAllProducts(); 
     public Product GetProductById(int id);
    Task<Product> DeleteProduct(int id);
    Task<List<Dictionary<string, Object>>> GetCategoryWiseProductCount();

}