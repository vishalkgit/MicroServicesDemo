using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using ProductService.Application.Command;
using ProductService.Domain;
using ProductService.Infrastructure;
using ProductService.Migrations;

namespace ProductService.Application.Handler
{
    public class UpdateStockCommandHandler : IRequestHandler<UpdateStockCommand, int>
    {

        private readonly ApplicationDBContext _context;

        public UpdateStockCommandHandler(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateStockCommand request, CancellationToken cancellationToken)
        {
           var res = _context.Products.FirstOrDefault(x=>x.Id==request.id);
            if (res == null)
                throw new Exception("Product Not Found");

            if (res.Stock < request.stock)
                throw new Exception("Insufficient Stock");

            res.Stock = res.Stock -request.stock;
            await _context.SaveChangesAsync();
            return res.Stock;
        }
    }
}
