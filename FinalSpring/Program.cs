using FinalSpring.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; //1. adicionar este using

var builder = WebApplication.CreateBuilder(args);
//1. Inyextar la cadena de conexion
builder.Services.AddDbContext<FinalSpringContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("CadenaSQL"));
});
//Adicionar defaultIdentity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<FinalSpringContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<FinalSpring.Services.IReporteService, FinalSpring.Services.ReporteService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
