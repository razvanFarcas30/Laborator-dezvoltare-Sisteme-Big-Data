using Microsoft.EntityFrameworkCore;
using Farcas_Razvan_lab2.Models;
namespace Farcas_Razvan_lab2.Data;
using Microsoft.EntityFrameworkCore;
using Farcas_Razvan_lab2.Models;

public class LibraryContext : DbContext
{
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Customer> Customer { get; set; } = default!;
        public DbSet<Genre> Genre { get; set; } = default!;
        
        public DbSet<Author> Author { get; set; } = default!;

public DbSet<Farcas_Razvan_lab2.Models.Order> Order { get; set; } = default!;
    
}