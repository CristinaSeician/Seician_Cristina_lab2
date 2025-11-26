using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Seician_Cristina_lab2.Models;

namespace Seician_Cristina_lab2.Data
{
    public class Seician_Cristina_lab2Context : DbContext
    {
        public Seician_Cristina_lab2Context (DbContextOptions<Seician_Cristina_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Seician_Cristina_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Seician_Cristina_lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Seician_Cristina_lab2.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Seician_Cristina_lab2.Models.Authors> Authors { get; set; } = default!;
        public DbSet<Seician_Cristina_lab2.Models.Order> Order { get; set; } = default!;
    }
}
