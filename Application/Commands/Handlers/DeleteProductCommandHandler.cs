using MediatR;
using CleanCQRSPOC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanCQRSPOC.Application.Commands.Handlers
{
    public class DeleteProductCommandHandler(AppDbContext context) : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}