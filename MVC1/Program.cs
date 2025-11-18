using Microsoft.EntityFrameworkCore;
using MVC1.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    // Seed reference data if missing
    if (!db.Groups.Any())
    {
        db.Groups.AddRange(
            new Group { Name = "Group A" },
            new Group { Name = "Group B" }
        );
        db.SaveChanges();
    }

    if (!db.Subjects.Any())
    {
        db.Subjects.AddRange(
            new Subject { Name = "Math" },
            new Subject { Name = "English" }
        );
        db.SaveChanges();
    }

    // NOTE: student seeding removed to avoid unexpected data creation in production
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
