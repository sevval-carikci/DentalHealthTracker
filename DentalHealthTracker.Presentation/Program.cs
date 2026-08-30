using Microsoft.Extensions.Options;
using DentalHealthTracker.Repositories.Data;
using Microsoft.EntityFrameworkCore;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories;
using Microsoft.AspNetCore.Identity;
using DentalHealthTracker.Services.Contracts;
using DentalHealthTracker.Services;
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Services.Helpers;
using DentalHealthTracker.Presentation.Filters;
using DentalHealthTracker.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RepositoryContext>(options => 
options.UseSqlServer(
    builder.Configuration.GetConnectionString("sqlConnection")));


builder.Services.ConfigureServiceLayer();
builder.Services.ConfigureRepositoryLayer();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<LoginRequiredFilter>();
builder.Services.AddScoped<RedirectIfAuthenticatedFilter>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
