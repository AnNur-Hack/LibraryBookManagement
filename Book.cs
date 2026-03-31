namespace LibraryBookManagement;


    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; private set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; private set; }

        public Book()
        {
            CreatedAt = DateTime.Now;
        }

        public void GenerateISBN()
        {
            Random random = new Random();
            ISBN = "ISBN/" + random.Next(10000, 100000);
        }
    }
