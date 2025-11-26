namespace Seician_Cristina_lab2.Models
{
    public class BookViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string FullName { get; set; }

        public Authors? Authors { get; set; }
        public Genre? Genre { get; set; }

    }
}
