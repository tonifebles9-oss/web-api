var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


// Endpoint principal
app.MapGet("/", () =>
{
    return "Bienvenido a mi primera Web API en ASP.NET Core";
});


// Endpoint personalizado
app.MapGet("/tu-nombre-apellido", () =>
{
    var estudiante = new Dictionary<string, string>
    {
        { "Nombre", "alexander" },
        { "Apellido", "febles" }
    };

    return estudiante;
});


app.Run();