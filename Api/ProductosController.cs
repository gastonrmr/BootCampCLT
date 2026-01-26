using BootcampCLT.Api.Request;
using BootcampCLT.Api.Response;
using BootcampCLT.Application.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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
        /// Obtiene el detalle de todos los productos.
        /// </summary>
        /// <returns>Productos encontrados.</returns>
        [HttpGet("v1/api/productos")]
        [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ProductoResponse>>> GetProductos()
        {
            try
            {
                _logger.LogInformation("Inicia la petición GetProductos");
                var result = await _mediator.Send(new GetProductosQuery());

                if (result is null)
                {
                    _logger.LogWarning("No se encontró ningún producto");
                    return NotFound();
                }

                _logger.LogInformation("Finaliza la petición GetProductos");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el detalle de todos los productos");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        /// <param name="request">Datos del producto a crear.</param>
        /// <returns>Producto creado.</returns>
        [HttpPost("v1/api/productos")]
        [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductoResponse>> CreateProducto([FromBody] CreateProductoRequest request)
        {
            try
            {
                _logger.LogInformation("Inicia la petición CreateProducto Codigo={Codigo}", request.Codigo);
                var result = await _mediator.Send(new CreateProductoQuery(request));

                if (result is null)
                {
                    _logger.LogWarning("No se pudo crear el producto Codigo={Codigo}", request.Codigo);
                    return BadRequest();
                }

                _logger.LogInformation("Producto creado Id={ProductoId}", result.Id);
                return CreatedAtAction(nameof(GetProductoById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el producto Codigo={Codigo}", request.Codigo);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Actualiza un producto (actualización parcial soportada).
        /// </summary>
        /// <param name="id">Identificador del producto a actualizar.</param>
        /// <param name="request">Propiedades a actualizar. Solo las no nulas serán aplicadas.</param>
        [HttpPut("v1/api/productos/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateProducto([FromRoute] int id, [FromBody] UpdateProductoQuery request)
        {
            try
            {
                _logger.LogInformation("Inicia la petición UpdateProducto ProductoId={ProductoId}", id);

                var command = request with { Id = id };

                var updated = await _mediator.Send(command);

                if (!updated)
                {
                    _logger.LogWarning("No se actualizó el producto ProductoId={ProductoId}. Puede que no exista o la validación falló.", id);
                    return NotFound();
                }

                _logger.LogInformation("Producto actualizado ProductoId={ProductoId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el producto ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Elimina un producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        [HttpDelete("v1/api/productos/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteProducto([FromRoute] int id)
        {
            try
            {
                _logger.LogInformation("Inicia la petición DeleteProducto ProductoId={ProductoId}", id);
                var deleted = await _mediator.Send(new DeleteProductoQuery(id));

                if (!deleted)
                {
                    _logger.LogWarning("No se encontró el producto con ProductoId={ProductoId} para eliminar", id);
                    return NotFound();
                }

                _logger.LogInformation("Producto eliminado ProductoId={ProductoId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el producto ProductoId={ProductoId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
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
