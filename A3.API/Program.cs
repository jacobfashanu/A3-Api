using Microsoft.EntityFrameworkCore;
using A3.Core.Interfaces;
using A3.Infrastructure.Data;
using A3.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add controllers + JSON Patch + Ignore reference loops
builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});

// Configure SQLite Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Authorization middleware
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

app.Run();
