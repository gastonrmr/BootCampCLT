using MediatR;

namespace BootcampCLT.Application.Query
{
    public record UpdateProductoQuery : IRequest<bool>
    {
        public int Id { get; init; }
        public string? Codigo { get; init; }
        public string? Nombre { get; init; }
        public string? Descripcion { get; init; }
        public decimal? Precio { get; init; }
        public bool? Activo { get; init; }
        public int? CategoriaId { get; init; }
        public int? CantidadStock { get; init; }

        public UpdateProductoQuery() { }

        public UpdateProductoQuery(int id)
        {
            Id = id;
        }
    }
}
