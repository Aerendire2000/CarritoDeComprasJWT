# CarritoDeComprasJWT - Sesiones 5 a 8 y 11

Ejercicio Modulo 3 sobre el proyecto base CarritoDeComprasJWT: interfaces siguiendo SOLID, capa de servicio y patron repositorio (sesiones 5 y 6), API externa (sesion 7), documentacion en Swagger y separacion fisica en proyectos (sesion 8) y pruebas unitarias con xUnit y Moq (sesion 11).

## Organizacion (separacion fisica)

La solucion `CarritoDeComprasJWT.slnx` tiene 4 proyectos:

```
CarritoDeComprasJWT.Core/            -> biblioteca de clases, C# puro sin paquetes NuGet
  Models, DTOs, Interfaces, Services (logica de negocio)
CarritoDeComprasJWT.Infrastructure/  -> biblioteca de clases, referencia a Core
  Data (AppDbContext), Migrations, Repositories (EF Core + Dapper),
  Services (TokenService JWT), Pagos, ExternalApis
CarritoDeComprasJWT/                 -> Web API, referencia a Core e Infrastructure
  Controllers, Program.cs (registro de dependencias), appsettings.json
CarritoDeComprasJWT.Tests/           -> pruebas unitarias xUnit + Moq, referencia a Core e Infrastructure
```

Core no depende de nadie, Infrastructure implementa las interfaces de Core y la API solo usa las interfaces.

## Interfaces

- `ICarritoRepository` (repositorio): `ObtenerPorUsuarioAsync`, `AgregarItemAsync`, `ActualizarCantidadAsync`, `EliminarItemAsync`, `VaciarCarritoAsync`.
- `ICarritoService` (adicional 1): capa de servicio, valida que el producto exista y que haya stock.
- `IProductoRepository` (adicional 2): catalogo con Dapper y eliminar producto con EF Core.
- `ITokenService`: genera el JWT fuera del AuthController.
- `IPasarelaPago`: pago del carrito con dos implementaciones, `PagoYapeService` (limite S/ 500) y `PagoTarjetaService`. Se registran con keyed services (`AddKeyedScoped` con clave `yape` y `tarjeta`) y el controlador pide cada una con `[FromKeyedServices]`.
- `ICuponService`: cupones de descuento `BOOTCAMP10` (10%) y `NAVIDAD20` (20%).
- `ITipoCambioService` (API externa): consume https://open.er-api.com para mostrar el carrito en otra moneda. La URL y la API key van en la seccion `ExternalApis` del `appsettings.json` y se leen con `ExternalApisOptions` / `ProviderOptions` (esta API no pide key, por eso va vacia). Si la API no responde, el endpoint devuelve 503.

Ciclos de vida usados: `Transient` para el cliente HTTP (`AddHttpClient`), `Scoped` para repositorios y servicios que usan el `AppDbContext`, `Singleton` para los cupones porque no cambian.

## Documentacion en Swagger

- `GenerateDocumentationFile` activado en la API y en Core, y `IncludeXmlComments` en `Program.cs` para cargar los dos XML.
- Comentarios `/// <summary>`, `<param>`, `<remarks>` y `<response>` en todos los endpoints.
- `[ProducesResponseType]` con los codigos 200, 400, 401, 403, 404, 422 y 503 segun el endpoint.
- Titulo y descripcion con `OpenApiInfo`, titulo de la pestaña con `DocumentTitle`.
- Candado JWT: boton Authorize, se pega solo el token.

## Pruebas unitarias (sesion 11)

Proyecto `CarritoDeComprasJWT.Tests` con xUnit y Moq. Son 21 casos distintos (28 ejecuciones porque los `[Theory]` corren una vez por cada `[InlineData]`). Todas siguen el patron Arrange - Act - Assert y no usan base de datos ni internet: los repositorios, el cupon, el tipo de cambio y la pasarela se reemplazan con `Mock<>`.

| Clase | Que se prueba |
|---|---|
| `CarritoServiceTests` | total del carrito, carrito vacio, cantidad invalida (0, -1 y -5 con `[Theory]`), producto que no existe, stock suficiente, stock insuficiente sumando lo que ya esta en el carrito, actualizar cantidad mayor al stock, producto que no esta en el carrito, remover, pagar con carrito vacio, cupon invalido, cupon valido (cobra con descuento y vacia el carrito), pago rechazado (no vacia el carrito), conversion de moneda con redondeo, moneda que no existe y que no se llame a la API externa si el carrito esta vacio |
| `CuponServiceTests` | cupones validos (sin importar mayusculas) y cupon que no existe |
| `PagoYapeServiceTests` | montos hasta S/ 500 aprobados y mayor a S/ 500 rechazado sin cobrar |
| `PagoTarjetaServiceTests` | aprueba y genera el codigo `TRJ-XXXXXXXX` |

Con `Verify(..., Times.Once)` y `Times.Never` se comprueba que el repositorio o la pasarela se llamen solo cuando corresponde.

Ejecutar desde la carpeta de la solucion:

```
dotnet test
```

o en Visual Studio: Prueba > Explorador de pruebas > Ejecutar todas.

## Endpoints

| Metodo | Ruta | Acceso |
|---|---|---|
| POST | api/auth/registro | publico |
| POST | api/auth/login | publico |
| GET | api/productos/catalogo | publico |
| DELETE | api/productos/{id} | Administrador |
| GET | api/carrito/mis-items | Cliente |
| GET | api/carrito/mis-items/{moneda} | Cliente |
| POST | api/carrito/agregar | Cliente |
| PUT | api/carrito/actualizar-cantidad/{productoId} | Cliente |
| DELETE | api/carrito/remover/{productoId} | Cliente |
| POST | api/carrito/pagar/yape | Cliente |
| POST | api/carrito/pagar/tarjeta | Cliente |

## Cambios al proyecto base

- Actualizado a .NET 10.
- El login ahora devuelve el token como texto (antes devolvia el objeto `JwtSecurityToken`).
- En la consulta Dapper del carrito el alias `Producto` no coincidia con `ProductoNombre` del DTO.
- El endpoint de eliminar producto ya borra de verdad.

## Ejecutar

Revisar la cadena de conexion en `CarritoDeComprasJWT/appsettings.json` (uso LocalDB). Ejecutar el proyecto `CarritoDeComprasJWT`; al iniciar se aplica la migracion y se crea la base de datos. Swagger abre en `/swagger`.

Para crear migraciones nuevas:

```
dotnet ef migrations add NombreMigracion --project CarritoDeComprasJWT.Infrastructure --startup-project CarritoDeComprasJWT
```
