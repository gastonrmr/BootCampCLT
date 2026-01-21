using BootcampCLT.Api.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using BootcampCLT.Application.Query;

namespace BootcampCLT.Api
{
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ProductosController> _logger;

        public ProductosController(IMediator mediator, ILogger<ProductosController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene el detalle de un producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <returns>Producto encontrado.</returns>
        [HttpGet("v1/api/productos/{id:int}")]
        [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductoResponse>> GetProductoById([FromRoute] int id)
        {
            try 
            {
                _logger.LogInformation("Inicia la petición con ProductoId={ProductoId}", id);
                var result = await _mediator.Send(new GetProductoByIdQuery(id));

                if (result is null) 
                {
                    _logger.LogWarning("No se encontró el producto con ProductoId={ProductoId}", id);
                    return NotFound();
                }

                _logger.LogInformation("Finaliza la petición con ProductoId={ProductoId}", id);
                return Ok(result);
            } 
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error al obtener el producto con ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
