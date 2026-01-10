using MeetUp.Business.Interfaces;
using MeetUp.Business.Services;
using MeetUp.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MeetUp.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UserContext>(opt =>
    opt.UseInMemoryDatabase("User"));
builder.Services.AddDbContext<ClientContext>(opt =>
    opt.UseInMemoryDatabase("Client"));
builder.Services.AddDbContext<ProductContext>(opt =>
    opt.UseInMemoryDatabase("Product"));
builder.Services.AddDbContext<OrderContext>(opt =>
    opt.UseInMemoryDatabase("Order"));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCustomMiddleware();
app.UseExceptionHandlerMiddleware();

app.UseAuthorization();

app.MapControllers();

app.Run();