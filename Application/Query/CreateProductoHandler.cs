using BootcampCLT.Api.Response;
using BootcampCLT.Domain.Entity;
using BootcampCLT.Infraestructure.Context;
using MediatR;

namespace BootcampCLT.Application.Query
{
    public class CreateProductoHandler : IRequestHandler<CreateProductoQuery, ProductoResponse?>
    {
        private readonly PostgresDbContext _postgresDbContex;

        public CreateProductoHandler(PostgresDbContext postgresDbContex)
        {
            _postgresDbContex = postgresDbContex;
        }

        public async Task<ProductoResponse?> Handle(CreateProductoQuery request, CancellationToken cancellationToken)
        {
            var dto = request.Request;

            var entity = new Producto
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Activo = dto.Activo,
                CategoriaId = dto.CategoriaId,
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = null,
                CantidadStock = 0
            };

            _postgresDbContex.Productos.Add(entity);
            await _postgresDbContex.SaveChangesAsync(cancellationToken);

            return new ProductoResponse(
                Id: entity.Id,
                Codigo: entity.Codigo,
                Nombre: entity.Nombre,
                Descripcion: entity.Descripcion ?? string.Empty,
                Precio: entity.Precio,
                Activo: entity.Activo,
                CategoriaId: entity.CategoriaId,
                FechaCreacion: entity.FechaCreacion,
                FechaActualizacion: entity.FechaActualizacion,
                CantidadStock: entity.CantidadStock
            );
        }
    }
}
