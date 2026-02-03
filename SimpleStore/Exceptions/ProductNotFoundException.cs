using System.Net;
namespace SimpleStore.Exceptions;
public class ProductNotFoundException : GlobalAppException
{
    public ProductNotFoundException(int? productId)
        : base($"The product with ID {productId} was not found.", HttpStatusCode.NotFound)
    {
    }
}