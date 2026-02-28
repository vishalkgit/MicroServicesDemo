using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Command;
using ProductService.Application.Queries;
using ProductService.Domain;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var res = await
                _mediator.Send(new GetProductByIdQuery(id));
            if(res!=null)
            {
                return Ok(res);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProductStock(Guid id, [FromBody] UpdateStockDto dto )
        {

            var command = new UpdateStockCommand(id, dto.Stock);

            var res = await _mediator.Send(command);
            return Ok(new
            {
                ProductId = id,
                Stock = res
            });
        }

    }
}
