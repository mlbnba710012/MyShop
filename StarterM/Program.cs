using Microsoft.EntityFrameworkCore;
using StarterM.Models;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyShopContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

//註冊Session服務
builder.Services.AddSession();

var app = builder.Build();

//支援網頁導向
app.UseHttpsRedirection();

app.UseRouting();

app.UseStaticFiles();
//app.MapStaticAssets();

//使用Session
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
