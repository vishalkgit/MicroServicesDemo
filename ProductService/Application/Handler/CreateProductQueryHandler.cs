using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Application.Queries;
using ProductService.Domain;
using ProductService.Infrastructure;

namespace ProductService.Application.Handler
{
    public class GetProductQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
    {
        private readonly ApplicationDBContext _context;

        public GetProductQueryHandler(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            
        }
    }
}
