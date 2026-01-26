using BootcampCLT.Infraestructure.Context;
using MediatR;

namespace BootcampCLT.Application.Query
{
    public class UpdateProductoHandler : IRequestHandler<UpdateProductoQuery, bool>
    {
        private readonly PostgresDbContext _postgresDbContex;

        public UpdateProductoHandler(PostgresDbContext postgresDbContex)
        {
            _postgresDbContex = postgresDbContex;
        }

        public async Task<bool> Handle(UpdateProductoQuery request, CancellationToken cancellationToken)
        {
            var entity = await _postgresDbContex.Productos.FindAsync(new object[] { request.Id }, cancellationToken);

            if (entity is null)
                return false;

            if (request.Precio.HasValue && request.Precio.Value < 0)
                return false;

            if (request.Codigo is not null)
                entity.Codigo = request.Codigo;

            if (request.Nombre is not null)
                entity.Nombre = request.Nombre;

            if (request.Descripcion is not null)
                entity.Descripcion = request.Descripcion;

            if (request.Precio.HasValue)
                entity.Precio = request.Precio.Value;

            if (request.Activo.HasValue)
                entity.Activo = request.Activo.Value;

            if (request.CategoriaId.HasValue)
                entity.CategoriaId = request.CategoriaId.Value;

            if (request.CantidadStock.HasValue)
                entity.CantidadStock = request.CantidadStock.Value;

            entity.FechaActualizacion = DateTime.UtcNow;

            var changes = await _postgresDbContex.SaveChangesAsync(cancellationToken);
            return changes > 0;
        }
    }
}
