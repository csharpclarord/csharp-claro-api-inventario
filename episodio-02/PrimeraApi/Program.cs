using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Nuestra "base de datos" por ahora: una lista en memoria.
var productos = new List<Producto>
{
    new(1, "Teclado", 10),
    new(2, "Mouse", 25),
};

// Una ruta (endpoint) = un método HTTP + una dirección.
app.MapGet("/", () => "Mi primera API en C#");

app.MapGet("/productos", () => TypedResults.Ok(productos));

app.MapGet("/productos/{id:int}", Results<Ok<Producto>, NotFound> (int id) =>
{
    var producto = productos.FirstOrDefault(p => p.Id == id);
    return producto is null ? TypedResults.NotFound() : TypedResults.Ok(producto);
});

app.MapPost("/productos", Results<Created<Producto>, BadRequest<string>> (NuevoProducto nuevo) =>
{
    if (string.IsNullOrWhiteSpace(nuevo.Nombre))
    {
        return TypedResults.BadRequest("El nombre es obligatorio.");
    }

    var id = productos.Count == 0 ? 1 : productos.Max(p => p.Id) + 1;
    var producto = new Producto(id, nuevo.Nombre, nuevo.Stock);
    productos.Add(producto);
    return TypedResults.Created($"/productos/{id}", producto);
});

// 500: un fallo nuestro, a propósito, para verlo.
app.MapGet("/fallo", IResult () => throw new InvalidOperationException("Algo se rompió en el servidor."));

app.Run();

record NuevoProducto(string Nombre, int Stock);
record Producto(int Id, string Nombre, int Stock);
