using MediatR;
using ProductService.Domain;

namespace ProductService.Application.Queries
{
   public record GetProductByIdQuery(Guid Id):IRequest<Product?>;
}
