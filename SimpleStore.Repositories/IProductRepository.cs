using SimpleStore.Entities;

namespace SimpleStore.Repositories.Interface;

public interface IProductRepository
{
 

    Task<Product> Add(Product product);

     Task<Product> Update( Product product);
    
    Task<List<Product>> GetAllProducts();
     Product GetProductById(int id);
    Task<Product> DeleteProduct(int id);
    Task<List<Dictionary<string, Object>>> GetCategoryWiseProductCount();

}