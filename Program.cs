using Microsoft.AspNetCore.Authentication.Cookies;
using ChainStoreSalesManagement.Data;
using ChainStoreSalesManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);


// Cấu hình Identity cho phép mọi loại mật khẩu
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 1;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredUniqueChars = 0;
});
// Add DbContext and Identity
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Add services to the container.
builder.Services.AddControllersWithViews();


var app = builder.Build();



// Seed tài khoản mặc định
try
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        ChainStoreSalesManagement.Data.SeedUser.SeedDefaultUserAsync(services).Wait();
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Seed user error: {ex.Message}\n{ex.StackTrace}");
}

// Cấu hình redirect về trang login khi chưa đăng nhập
app.Use(async (context, next) =>
{
    var cookieOptions = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>>();
    cookieOptions.Value.LoginPath = "/Account/Login";
    cookieOptions.Value.AccessDeniedPath = "/Account/Login";
    await next();
});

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


app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
