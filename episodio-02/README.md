# Código del episodio 02 · PrimeraApi con códigos de estado

Parte del episodio 01 y muestra cómo declarar las respuestas HTTP con `TypedResults`.

[Ver el episodio de C# Claro](https://youtu.be/087bGpZxrEc)

## Ejecutar

Desde `PrimeraApi`, con el SDK de .NET 10:

```powershell
dotnet run --no-launch-profile --urls http://127.0.0.1:5077
```

Abre [peticiones.http](PrimeraApi/peticiones.http) con REST Client para probar los nueve ejemplos.

| Petición | Respuesta |
| --- | --- |
| `GET /productos/1` | 200 con el producto |
| `GET /productos/99` | 404 que devuelve la ruta |
| `GET /productos/abc` | 404 porque la ruta requiere un entero |
| `POST /productos` con datos aceptados | 201 con el encabezado `Location` |
| `POST /productos` con nombre vacío o JSON mal escrito | 400 |
| `GET /fallo` | 500 provocado para la demostración |

## Reto

Agrega `DELETE /productos/{id}`. Devuelve 204 al borrar un producto y 404 cuando no exista.
