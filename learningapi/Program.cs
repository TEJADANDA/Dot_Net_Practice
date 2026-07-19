using learningapi.Data;
using learningapi.Services;
using Microsoft.EntityFrameworkCore;
using FluentValidation; // Add this using directive

//using Microsoft.OpenApi.Models; // Add this using directive

var builder = WebApplication.CreateBuilder(args);

// Services (DI container)
builder.Services.AddValidatorsFromAssemblyContaining<Validator>();
builder.Services.AddScoped<ICar, Electriccar>();
//builder.Services.AddScoped<ICar, Petrolcar>();
builder.Services.AddScoped<Car_service>();
builder.Services.AddScoped<Car_Colour>();
builder.Services.AddScoped<CarInventory>();
builder.Services.AddScoped<Phone_Service>();
builder.Services.AddScoped<Adding>();
builder.Services.AddScoped<Put>();
builder.Services.AddScoped<Search>();
builder.Services.AddScoped<Post_new>();
builder.Services.AddScoped<Order>();
builder.Services.AddScoped<Get_All>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // This now works because of the using above
// This line tells C# to create a file called "inventory.db" to store your data
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=inventory.db"));

var app = builder.Build();
app.UseMiddleware<ExceptionalMiddleware>(); 

app.Logger.LogInformation("APP STARTED (logger)");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Our request logging middleware (place early)
app.Use(async (context, next) =>
{
    app.Logger.LogInformation($"--> {context.Request.Method} {context.Request.Path}");

    await next();

    app.Logger.LogInformation($"<-- {context.Response.StatusCode} {context.Request.Path}");
});
app.UseAuthorization();

app.MapControllers();

app.Run();