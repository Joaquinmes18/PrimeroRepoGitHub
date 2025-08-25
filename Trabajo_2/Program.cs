using System.Numerics;
using Trabajo_2;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/day", () => $"The day is: {DateTime.Now.DayOfWeek}");
app.MapPost("/multiply", (Multiply datos) =>
{
    int resultado = datos.a * datos.b;
    return Results.Ok($"The result is: {resultado}");
});

app.Run();