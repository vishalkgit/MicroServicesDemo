using MediatR;

namespace ProductService.Application.Command
{
    public record UpdateStockCommand(Guid id,int stock):IRequest<int>;
}
