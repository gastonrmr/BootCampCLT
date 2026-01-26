using BootcampCLT.Api.Request;
using BootcampCLT.Api.Response;
using MediatR;

namespace BootcampCLT.Application.Query
{
    public record CreateProductoQuery(CreateProductoRequest Request) : IRequest<ProductoResponse?>;
}
