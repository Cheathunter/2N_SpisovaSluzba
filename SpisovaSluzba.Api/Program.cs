using SpisovaSluzba.Api.Endpoints;
using SpisovaSluzba.Application;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOutputCache(x =>
{
    x.AddBasePolicy(c => c.Cache());
    x.AddPolicy("DocumentsCache", c =>
    {
        c.Cache().Expire(TimeSpan.FromMinutes(5)).Tag("documents");
    });
});

builder.Services.AddApplication(config["Variables:DataStorage"]);
builder.Services.AddDatabase(config["ConnectionStrings:DatabaseConnection"]!);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseOutputCache();

app.MapApiEndpoints();

app.Run();
