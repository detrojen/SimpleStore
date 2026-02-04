using System;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.Configuration;
using SimpleStore.Entities;
using SimpleStore.Entities.Contexts;
using SimpleStore.Repositories.Interface;

namespace SimpleStore.Repositories;

public class ProductRepository : IProductRepository
{
    private AppDbContext _dbContext;
    

    public ProductRepository(AppDbContext dbContext)
    {
        this._dbContext = dbContext;
    }

    public async Task<Product> Add(Product product)
    {
        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product> Update(Product product)
    {
        _dbContext.Update(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<List<Product>> GetAllProducts()
    {
        return await _dbContext.Products.ToListAsync();
    }

    public Product GetProductById(int id)
    {
        return _dbContext.Products.Find(id);
    }

    public async Task<Product> DeleteProduct(int id)
    {
        Product product = GetProductById(id);
        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<List<Dictionary<string, Object>>> GetCategoryWiseProductCount()
    {
        List<Dictionary<string, Object>> data = new List<Dictionary<string, Object>>();
        using (SqlConnection connection = new SqlConnection("data source=localhost\\sqlexpress;initial catalog=simpleStore;persist security info=True;Integrated Security=True;TrustServerCertificate=True"))
        {
               
            SqlCommand cm = new SqlCommand("select  Products.category, Count(Products.productId) as total_products from Products group by Products.category", connection);
              
            connection.Open();
              
            SqlDataReader sdr = cm.ExecuteReader();
            while (sdr.Read())
            {
                Dictionary<string,Object> record = new()
                {
                    { "category", sdr["category"].ToString() },
                    { "total_products", Convert.ToInt32(sdr["total_products"]) }
                };
                data.Add(record);
            }
        }
        return data;
    }
}