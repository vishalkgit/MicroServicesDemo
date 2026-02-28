using MediatR;

namespace OrderService.Application.Command
{
    public record CreateOrderCommand(Guid ProductId,int Quantity):IRequest<Guid>;
}
