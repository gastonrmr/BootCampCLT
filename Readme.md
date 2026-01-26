# BootcampCLT - API Productos

Descripción
- API REST para gestión (ABM) de productos.
- Tecnologías: .NET 10, Entity Framework Core (Npgsql), MediatR, Serilog, Swagger.

Requisitos
- .NET 10 SDK
- PostgreSQL (local o en contenedor)
- Visual Studio 2026 o `dotnet` CLI

Estructura relevante
- `Api/ProductosController.cs` — endpoints HTTP.
- `Application/*` — handlers y queries con MediatR.
- `Infraestructure/Context/PostgresDbContext.cs` — EF Core DbContext.
- `Domain/Entity/Producto.cs` — entidad de dominio.
- `appsettings.json` — Serilog y `ConnectionStrings`.

Ejecutar localmente
- Visual Studio 2026: Abrir solución → Build → Start Debugging.
- CLI:
  - `dotnet restore`
  - `dotnet build`
  - `dotnet run --project Api`

Endpoints principales
- Obtener todos
  - `GET /v1/api/productos`
  - 200 OK — lista de `ProductoResponse`
  - 404 Not Found — si no hay resultados (como está implementado actualmente)
- Obtener por id
  - `GET /v1/api/productos/{id:int}`
  - 200 OK — `ProductoResponse`
  - 404 Not Found — si no existe
- Crear producto
  - `POST /v1/api/productos`
  - Body: `CreateProductoRequest` (JSON)
    - `Codigo`, `Nombre`, `Descripcion?`, `Precio`, `Activo?`, `CategoriaId`
  - 201 Created — `CreatedAtAction` con `ProductoResponse`
  - 400 Bad Request — si el handler devuelve null o validación simple falla
- Actualizar producto (parcial soportado)
  - `PUT /v1/api/productos/{id:int}`
  - Body: `UpdateProductoQuery` (propiedades opcionales; se aplican solo las no nulas)
  - 204 No Content — éxito
  - 404 Not Found — si no existe o falla la validación mínima
- Eliminar producto
  - `DELETE /v1/api/productos/{id:int}`
  - 204 No Content — eliminado
  - 404 Not Found — si no existe

Observabilidad y pruebas
- Swagger UI disponible en `/swagger` cuando la app está en ejecución.
- Logs con Serilog (consola y opcionalmente Seq).

Contribuir
- Fork → rama feature → PR. Mantén las convenciones de logging y handlers via MediatR.

Contacto / Repo
- https://github.com/gastonrmr/BootCampCLT
