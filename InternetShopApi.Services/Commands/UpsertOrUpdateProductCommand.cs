using InternetShopApi.Contract.Responses;
using InternetShopApi.Data.Context;
using InternetShopApi.Data.Entities;
using Microsoft.EntityFrameworkCore;
using InternetShopApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace InternetShopApi.Services.Commands
{
    public class UpsertorUpdateProductCommand
    {
        public int ProductId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime ReleaseDate { get; set; }
        public Product UpsertProduct()
        {
            return new Product
            {
                ProductId = ProductId,
                Title = Title,
                Description = Description,
                ReleaseDate = ReleaseDate
            };
        }
    }
    public class UpsertProductCommandHandler : IRequestHandler<UpsertorUpdateProductCommand, ProductResponse>
    {
        private readonly InternetShopContext _context;

        public UpsertProductCommandHandler(InternetShopContext context)
        {
            _context = context;
        }

        public async Task<ProductResponse> Handle(UpsertorUpdateProductCommand request, CancellationToken cancellationToken = default)
        {
            var product = await GetProductAsync(request.ProductId, cancellationToken);

            if (product == null)
            {
                product = request.UpsertProduct();
                await _context.AddAsync(product, cancellationToken);
            }
            else
            {
                product.ProductId = request.ProductId;
                product.Title = request.Title;
                product.Description = request.Description;
                product.ReleaseDate = request.ReleaseDate;
                _context.Update(product);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return new ProductResponse
            {
                ProductId = product.ProductId,
                Title = product.Title,
                Description = product.Description,
                ReleaseDate = product.ReleaseDate
            };
        }

        private async Task<Product> GetProductAsync(int productId, CancellationToken cancellationToken = default)
        {
            return await _context.Products.SingleOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        }
    }
}
