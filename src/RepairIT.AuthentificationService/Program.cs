using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.AuthentificationService.Data;
using RepairIT.AuthentificationService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

// Swagger : une page web pour voir et tester toutes les routes de l'API (/swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("UsersDb")));

builder.Services.AddScoped<
    IUtilisateurService,
    UtilisateurService>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider
            .GetRequiredService<UsersDbContext>();

    context.Database.Migrate();
    UsersInitializer.Initialiser(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();