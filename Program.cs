using NotesApp.Data;
using Microsoft.EntityFrameworkCore;
using NotesApp;
using NotesApp.Models;
using NotesApp.Options;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

//Handle the data directoty
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "data");
Directory.CreateDirectory(dataDir);

//Create the SQLite connection
builder.Services.AddDbContext<NoteDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(dataDir, "note.db")}"));


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options => options.LoginPath = "/Account/Login");
builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection("SiteOptions"));
builder.Services.AddSingleton(new AppInfo("1.0.0"));

var app = builder.Build();

// Create or update the database on startup
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<NoteDbContext>().Database.Migrate();

app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for
    //
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // serves files uploaded at runtime
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages().WithStaticAssets();
app.MapGet("/health", (AppInfo info) =>
    Results.Json(new { status = "Healthy", appVersion = info.Version, timestamp = DateTime.UtcNow }));

//Seed the first user
var usersFile = Path.Combine(dataDir, "users.json");

//CreateUser and Password123 and hash it
if (!File.Exists(usersFile))
{
    var hash = Convert.ToHexString(
        SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("Password123")));
    var user = new[] {new User { Username = "admin", PasswordHash = hash} };
    File.WriteAllText(usersFile, JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true }));
}

app.Run();
