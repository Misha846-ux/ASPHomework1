namespace ASP_24_0_WEB
{
    public class BookStore
    {
        public static List<Book> Books {  get; set; } = new List<Book>();

        
        public static List<Book> GetAllBook()
        {
            Books.Add(new Book(1, "Summer", 20.9m));
            Books.Add(new Book(2, "Spring", 10.9m));
            Books.Add(new Book(3, "Winter", 19.9m));
            Books.Add(new Book(4, "Autumn", 99.9m));
            return Books;
        }
    }
}
