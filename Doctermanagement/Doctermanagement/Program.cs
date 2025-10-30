
using Microsoft.EntityFrameworkCore;
using Doctermanagement.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DoctermanagentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("apiDocConnection")));
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVue", policy =>
        policy.AllowAnyOrigin()   // use only in dev; restrict in prod
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowVue");

app.UseAuthorization();

app.MapControllers();

app.Run();
