using MediatR;

namespace BootcampCLT.Application.Query
{
    public record DeleteProductoQuery(int Id) : IRequest<bool>;
}
