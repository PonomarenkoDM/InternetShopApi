using InternetShopApi.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetShopApi.Data.Context
{
    public class InternetShopContext:DbContext
    {
        public InternetShopContext(DbContextOptions<InternetShopContext> options) : base(options) { }

        public virtual DbSet<Product> Products { get; set; }

    }


}
