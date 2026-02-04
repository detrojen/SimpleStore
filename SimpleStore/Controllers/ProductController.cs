using System.Diagnostics;
using SimpleStore.Filters;
using Microsoft.AspNetCore.Mvc;
using SimpleStore.Entities;
using SimpleStore.Models;
using SimpleStore.Services.Interface;
using SimpleStore.Exceptions;

namespace SimpleStore.Controllers;

public class ProductController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductService _productService;

    public ProductController(ILogger<HomeController> logger,IProductService productService)
    {
        _logger = logger;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        List<Product> products = await _productService.GetAllProducts();
        return View(products);
    }

    [HttpGet]
    [CustomExceptionFilter]
    public ViewResult AddEditForm([FromRoute]int? id)
    {
        Product product = new Product();
        if (id != null)
        {
            product = _productService.GetProductById((int)id);
            if(product == null){
                throw new ProductNotFoundException(id);
            }
        }
        return View(product);
    }

    [HttpPost]
    public  async Task<IActionResult> HandleAddEdit([FromForm] Product product)
    {
        if(!ModelState.IsValid)
        {
            Console.WriteLine(ModelState.ErrorCount);
            return View("AddEditForm",product);
        }
        if(product.productId != 0 || product.productId != null)
        {
            await _productService.Update(product);
        }
        else
        {
        await _productService.Add(product);
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult DeleteProduct([FromRoute]int id)
    {
        _productService.DeleteProduct(id);
        return RedirectToAction("Index");
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
