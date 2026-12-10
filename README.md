# CarritoDeComprasJWT - Sesion 5

Ejercicio Modulo 3 - Sesion 5: implementacion de interfaces siguiendo SOLID, capa de servicio y patron repositorio, sobre el proyecto base CarritoDeComprasJWT.

## Organizacion

```
CarritoDeComprasJWT/
  Core/            -> C# puro: Models, DTOs, Interfaces y Services (logica de negocio)
  Infrastructure/  -> Data (AppDbContext), Migrations, Repositories (EF Core + Dapper) y TokenService (JWT)
  API/             -> Controllers
  Program.cs       -> registro de dependencias
```

## Interfaces

- `ICarritoRepository` (repositorio): `ObtenerPorUsuarioAsync`, `AgregarItemAsync`, `ActualizarCantidadAsync`, `EliminarItemAsync`.
- `ICarritoService` (adicional 1): capa de servicio, valida que el producto exista y que haya stock.
- `IProductoRepository` (adicional 2): catalogo con Dapper y eliminar producto con EF Core.
- `ITokenService`: genera el JWT fuera del AuthController.

Los controladores ya no usan el `AppDbContext` ni `SqlConnection` para el carrito y productos, solo reciben las interfaces (inversion de dependencias) y se registran en `Program.cs` con `AddScoped`.

## Cambios al proyecto base

- Actualizado a .NET 10.
- El login ahora devuelve el token como texto (antes devolvia el objeto `JwtSecurityToken`).
- En la consulta Dapper del carrito el alias `Producto` no coincidia con `ProductoNombre` del DTO.
- El endpoint de eliminar producto ya borra de verdad.

## Ejecutar

Revisar la cadena de conexion en `appsettings.json` (uso LocalDB). Al iniciar se aplica la migracion y se crea la base de datos.
