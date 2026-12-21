using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using PersonalTaskManager.Application.Contracts;
using PersonalTaskManager.Application.Services;
using PersonalTaskManager.Infrastructure.Customs;
using PersonalTaskManager.Infrastructure.Data;
using Resend;


var builder = WebApplication.CreateBuilder(args);

// Resend Email Sender
builder.Services.AddResend(options =>
{
    options.ApiToken = builder.Configuration["Resend:ApiKey"]
        ?? throw new InvalidOperationException(
            "Resend API key is not configured.");
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<TaskManagerDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//Identity
builder.Services.AddIdentity<
    Microsoft.AspNetCore.Identity.IdentityUser,
    IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<TaskManagerDbContext>()
.AddDefaultTokenProviders();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.LogoutPath = "/Identity/Account/Logout";
    options.Cookie.Name = "Auth";
    options.Cookie.HttpOnly = true;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
});

// Category
builder.Services.AddScoped<ICategoryQueryService, CategoryQueryService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

//ToDo
builder.Services.AddScoped<IToDoQueryService, ToDoQueryService>();
builder.Services.AddScoped<IToDoService, ToDoService>();



//Email
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.AddRazorPages();

//Seed
builder.Services.AddScoped<CategorySeedService>();
builder.Services.AddScoped<IdentitySeedService>();

var app = builder.Build();

// Run Seed
using (var scope = app.Services.CreateScope())
{
    var identitySeedService = scope.ServiceProvider
        .GetRequiredService<IdentitySeedService>();

    await identitySeedService.SeedRolesAsync();
}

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
