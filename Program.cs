using Microsoft.EntityFrameworkCore;
using AdminMonitoring.API.Data;
using AdminMonitoring.API.GraphQL;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);





builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

builder.Services.AddDbContext<LabelDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("LabelDb")));

builder.Services.AddDbContext<MigrationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MigrationDb")));

builder.Services.AddOpenApi();


var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LabelDbContext>();

    try
    {
        var connected = db.Database.CanConnect();

        Console.WriteLine(
            connected
                ? "================================="
                : "================================="
        );

        Console.WriteLine(
            connected
                ? "POSTGRESQL CONNECTION SUCCESS"
                : "POSTGRESQL CONNECTION FAILED"
        );

        Console.WriteLine("=================================");
    }
    catch (Exception ex)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("POSTGRESQL CONNECTION ERROR");
        Console.WriteLine(ex.Message);
        Console.WriteLine("=================================");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("Angular");

app.MapGraphQL();

app.MapGet("/", () => "Hello DK");

app.Run();