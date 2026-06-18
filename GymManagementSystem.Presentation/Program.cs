using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
    });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!db.Plans.Any())
    {
        db.Plans.AddRange(
            new Plan { Name = "Basic", Price = 299, Duration = 30, Description = "Basic gym access", IsActive = true },
            new Plan { Name = "Premium", Price = 599, Duration = 30, Description = "Full gym access + classes", IsActive = true },
            new Plan { Name = "VIP", Price = 999, Duration = 30, Description = "All access + personal trainer", IsActive = true }
        );
    }

    if (!db.Trainers.Any())
    {
        db.Trainers.AddRange(
            new Trainer { Name = "Ahmed Hassan", Email = "ahmed@gym.com", Phone = "01000000001", Specialization = "Bodybuilding" },
            new Trainer { Name = "Sara Mohamed", Email = "sara@gym.com", Phone = "01000000002", Specialization = "Yoga" },
            new Trainer { Name = "Karim Ali", Email = "karim@gym.com", Phone = "01000000003", Specialization = "Cardio" }
        );
    }

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { CategoryName = "Yoga" },
            new Category { CategoryName = "Cardio" },
            new Category { CategoryName = "Strength Training" },
            new Category { CategoryName = "HIIT" },
            new Category { CategoryName = "Pilates" }
        );
    }

    db.SaveChanges();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
