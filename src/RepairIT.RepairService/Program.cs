using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RepairDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("RepairDb")));

builder.Services.AddScoped<IReparationService, ReparationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<RepairDbContext>();

    context.Database.Migrate();

    RepairInitializer.Initialiser(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();