using LibraryManagement.API.Data;
using LibraryManagement.API.Interfaces;
using LibraryManagement.API.Repositories;
using LibraryManagement.API.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql
    (
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddScoped<IMemberRepository, MemberRepository>();



builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IMemberService, MemberService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
