using Microsoft.AspNetCore.Mvc.Filters;

namespace SimpleStore.Filters;
public class CustomExceptionFilter : Attribute,IExceptionFilter
{
    public void OnException(ExceptionContext filterContext)
    {
        
        Console.WriteLine($"from error handling filter method:- {filterContext.Exception.Message}");
    }
}