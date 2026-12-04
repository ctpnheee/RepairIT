using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Services;

var builder = WebApplication.CreateBuilder(args);

// Les enums (SSD, Neuf...) sont envoyés et reçus en texte dans le JSON
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Swagger : une page web pour voir et tester toutes les routes de l'API (/swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// La chaîne de connexion PostgreSQL se trouve dans appsettings.json
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CatalogDb")));

builder.Services.AddScoped<IOrdinateurService, OrdinateurService>();

var app = builder.Build();

// Au lancement, on crée la base si elle n'existe pas encore (grâce aux migrations),
// puis on la remplit avec quelques ordinateurs si elle est vide.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    context.Database.Migrate();
    CatalogInitializer.Initialiser(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
