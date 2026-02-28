using MediatR;

namespace ProductService.Application.Command
{
    
    public record CreateProductCommand(string Name,decimal Price,int Stock):IRequest<Guid>;
}
