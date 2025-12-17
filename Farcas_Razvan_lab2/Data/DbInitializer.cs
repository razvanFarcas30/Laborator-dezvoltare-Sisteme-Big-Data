using Microsoft.EntityFrameworkCore;
using Farcas_Razvan_lab2.Models;

namespace Farcas_Razvan_lab2.Data
{
    public class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new LibraryContext(
                       serviceProvider.GetRequiredService<DbContextOptions<LibraryContext>>()))
            {
                if (context.Book.Any())
                {
                    return; // DB was already created
                }

                context.Book.AddRange(
                    new Book
                    {
                        Title = "Baltagul",
                        Author = new Author { FirstName = "Mihail", LastName = "Sadoveanu" },
                        Price = 22m
                    },
                    new Book
                    {
                        Title = "Enigma Otiliei",
                        Author = new Author { FirstName = "George", LastName = "Calinescu" },
                        Price = 18m
                    },
                    new Book
                    {
                        Title = "Maytrei",
                        Author = new Author { FirstName = "Mircea", LastName = "Eliade" },
                        Price = 27m
                    }
                );

                context.Genre.AddRange(
                    new Genre { Name = "Roman" },
                    new Genre { Name = "Nuvela" },
                    new Genre { Name = "Poezie" }
                );

                context.Customer.AddRange(
                    new Customer { Name = "Popescu Marcela", Address = "Str. Plopilor, nr. 24", BirthDate = DateTime.Parse("1979-09-01") },
                    new Customer { Name = "Mihailescu Cornel", Address = "Str. Bucuresti, nr. 45, ap. 2", BirthDate = DateTime.Parse("1969-07-08") }
                );

                context.SaveChanges();
            }
        }
    }
}