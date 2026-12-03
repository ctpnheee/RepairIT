// Ce service est encore vide : il sera développé dans une prochaine version

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Swagger : une page web pour voir et tester toutes les routes de l'API (/swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
