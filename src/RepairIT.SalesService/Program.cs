using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("SalesDb")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IVenteService, VenteService>();

var app = builder.Build();

// On crée la base au démarrage et on ajoute des ventes de test si elle est vide
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<SalesDbContext>();

    context.Database.Migrate();

    SalesInitializer.Initialiser(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
