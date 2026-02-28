
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using ProductService.Application.Command;
using ProductService.Domain;
using ProductService.Infrastructure;

namespace ProductService.Application.Handler
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly ApplicationDBContext _context;
        public CreateProductHandler(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var res = new Product
            {
                Id = Guid.NewGuid(),
              Name = request.Name,
             Price = request.Price,
             Stock = request.Stock,
            };

            _context.Products.Add(res);
            await _context.SaveChangesAsync();
            return res.Id;
        }
    }
}
