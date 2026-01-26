using BootcampCLT.Api.Response;
using BootcampCLT.Infraestructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BootcampCLT.Application.Query
{
    public class GetProductosHandler : IRequestHandler<GetProductosQuery, IEnumerable<ProductoResponse>>
    {
        private readonly PostgresDbContext _postgresDbContex;

        public GetProductosHandler(PostgresDbContext postgresDbContex)
        {
            _postgresDbContex = postgresDbContex;
        }

        public async Task<IEnumerable<ProductoResponse>> Handle(
            GetProductosQuery request,
            CancellationToken cancellationToken)
        {
            var entities = _postgresDbContex.Productos.AsNoTracking();
            var productos = new List<ProductoResponse>();
            await foreach (var entity in entities.AsAsyncEnumerable().WithCancellation(cancellationToken))
            {
                productos.Add(new ProductoResponse(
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
                ));
            }
            return productos;
        }
    }
}
