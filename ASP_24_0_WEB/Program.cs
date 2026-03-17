using Microsoft.AspNetCore.Mvc;
using ASP_24_0_WEB;
using System.Collections;
namespace ASP_24_0_WEB
{
    
    public class Program
    {
        
        
        public static void Main(string[] args)
        {
            


            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            WebApplication app = builder.Build();

            app.MapGet("/api/status", () => new { message = "MyHomeWeb is running", time = DateTime.Now });

            app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");

            app.MapGet("/", () => "Welcome to MyHomeWeb!");
           
            //app.MapPost("/books", (Book book) =>
            //{
            //    book.Id = list.Count() == 0 ? 0 : list[list.Count()-1].Id + 1;
            //    list.Add(book);
            //    return Results.Created($"/books/{book.Id}", book);
            //});
            //app.MapDelete("/books/{id}", (int id) =>
            //{
            //    try
            //    {
            //        list.RemoveAt(id);
            //        return Results.NoContent();
            //    }
            //    catch
            //    {
            //        return Results.NotFound();
            //    }
            //});
            //app.MapPut("/books/{id}", (int id, Book book) =>
            //{
            //    try
            //    {
            //        book.Id = id;
            //        list[id] = book;
            //        return Results.Ok(book);
            //    }
            //    catch
            //    {
            //        return Results.NotFound();
            //    }
            //});
            app.Run();
        }
    }
}
