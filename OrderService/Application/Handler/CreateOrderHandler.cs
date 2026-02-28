using MediatR;
using OrderService.Application.Command;
using OrderService.Domain;
using OrderService.Infrastructure;
using OrderService.Services;

namespace OrderService.Application.Handler
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly ApplicationDBContext _context;
        private readonly ProductClient _client;

        public CreateOrderHandler(ApplicationDBContext context, ProductClient client)
        {
            _context= context;  
            _client = client;
        }
        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var productExists = await _client.ProductExists(request.ProductId);

            var updatedStock = await _client.UpdateStock(request.ProductId, request.Quantity);
            if (!productExists)
                throw new Exception("Product does not exist");

            var res = new Order { 

                OrderId = new Guid(),
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            _context.Orders.Add(res);
            await _context.SaveChangesAsync();

            return res.OrderId;
        }
    }
}
