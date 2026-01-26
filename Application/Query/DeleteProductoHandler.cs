using BootcampCLT.Infraestructure.Context;
using MediatR;

namespace BootcampCLT.Application.Query
{
    public class DeleteProductoHandler : IRequestHandler<DeleteProductoQuery, bool>
    {
        private readonly PostgresDbContext _postgresDbContex;

        public DeleteProductoHandler(PostgresDbContext postgresDbContex)
        {
            _postgresDbContex = postgresDbContex;
        }

        public async Task<bool> Handle(DeleteProductoQuery request, CancellationToken cancellationToken)
        {
            var entity = await _postgresDbContex.Productos.FindAsync([request.Id], cancellationToken);

            if (entity is null)
                return false;

            _postgresDbContex.Productos.Remove(entity);
            var changes = await _postgresDbContex.SaveChangesAsync(cancellationToken);

            return changes > 0;
        }
    }
}
