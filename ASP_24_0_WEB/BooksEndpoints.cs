using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace ASP_24_0_WEB
{
    public static class BooksEndpoints
    {
        private static List<Book>? Books = BookStore.GetAllBook();
        public static string GetBookId([FromRoute] int id)
        {
            Book? book = Books.FirstOrDefault(x => x.Id == id);
            if (book != null)
            {
                return book.ToString();
            }
            else
            {
                return "Book not found";
            }

        }
        public static ICollection<Book> GetAllBooks()
        {
            return Books;
        }

        public static IEndpointRouteBuilder MapBooksEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/books", GetAllBooks);
            app.MapGet("/books/{id}", GetBookId);
            return app;
        }
    }
}
