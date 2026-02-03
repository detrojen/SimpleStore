using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SimpleStore.Entities.Contexts;
using SimpleStore.Middlewares;
using SimpleStore.Repositories;
using SimpleStore.Repositories.Interface;
using SimpleStore.Services.Interface;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("db"), b=>b.MigrationsAssembly("SimpleStore"));
});
builder.Services.AddScoped<IProductRepository,ProductRepository>();
builder.Services.AddScoped<IProductService,ProductService>();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseMiddleware<AppExceptionHandler>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<LoggerMiddleware>();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
