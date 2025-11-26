namespace Seician_Cristina_lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName 
        {
            get {  return FirstName+" "+LastName; } 
        }
        // RELAȚIA CU BOOK
        public ICollection<Book>? Books { get; set; }
    }
}
