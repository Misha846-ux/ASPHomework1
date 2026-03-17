namespace ASP_24_0_WEB
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = String.Empty;
        public decimal Price { get; set; }

        public Book(int id, string title, decimal price)
        {
            Id = id;
            Title = title;
            Price = price;
        }
    }
}
