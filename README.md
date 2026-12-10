# CarritoDeComprasJWT - Sesiones 5, 6 y 7

Ejercicio Modulo 3 - Sesiones 5, 6 y 7: implementacion de interfaces siguiendo SOLID, capa de servicio y patron repositorio, sobre el proyecto base CarritoDeComprasJWT.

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
- `IPasarelaPago`: pago del carrito con dos implementaciones, `PagoYapeService` (limite S/ 500) y `PagoTarjetaService`. Se registran con keyed services (`AddKeyedScoped` con clave `yape` y `tarjeta`) y el controlador pide cada una con `[FromKeyedServices]`.
- `ICuponService`: cupones de descuento `BOOTCAMP10` (10%) y `NAVIDAD20` (20%). Se registra como `Singleton` porque los cupones no cambian; los repositorios y servicios que usan el `AppDbContext` son `Scoped`.

- `ITipoCambioService` (API externa, sesion 7): consume https://open.er-api.com para mostrar el carrito en otra moneda. La URL y la API key van en la seccion `ExternalApis` del `appsettings.json` y se leen con `ExternalApisOptions` / `ProviderOptions` (esta API no pide key, por eso va vacia). Se registra con `AddHttpClient`, que la deja como `Transient`. Si la API no responde, el endpoint devuelve 503.

Ciclos de vida usados: `Transient` para el cliente HTTP, `Scoped` para repositorios y servicios que usan el `AppDbContext`, `Singleton` para los cupones.

Endpoints nuevos: `GET api/carrito/mis-items/{moneda}` (ej: USD, EUR), `POST api/carrito/pagar/yape` y `POST api/carrito/pagar/tarjeta`. Si el pago se aprueba se vacia el carrito.

Los controladores ya no usan el `AppDbContext` ni `SqlConnection` para el carrito y productos, solo reciben las interfaces (inversion de dependencias) y se registran en `Program.cs` con `AddScoped`.

## Cambios al proyecto base

- Actualizado a .NET 10.
- El login ahora devuelve el token como texto (antes devolvia el objeto `JwtSecurityToken`).
- En la consulta Dapper del carrito el alias `Producto` no coincidia con `ProductoNombre` del DTO.
- El endpoint de eliminar producto ya borra de verdad.

## Ejecutar

Revisar la cadena de conexion en `appsettings.json` (uso LocalDB). Al iniciar se aplica la migracion y se crea la base de datos.
