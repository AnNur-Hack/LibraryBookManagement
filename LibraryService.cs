namespace LibraryBookManagement;



     public static class LibraryService
    {
        private static List<Book> books = new List<Book>();

        // Add Book
        public static void AddBook(string title, string author)
        {
            var book = new Book();
            book.Title = title;
            book.Author = author;
            book.IsAvailable = true;
            book.GenerateISBN();

            books.Add(book);

            Console.WriteLine("-------New Book Added------");
            Console.WriteLine($"Title : {book.Title}");
            Console.WriteLine($"Author : {book.Author}");
            Console.WriteLine($"ISBN : {book.ISBN}");
            Console.WriteLine($"Available : {book.IsAvailable}");
            Console.WriteLine($"DateCreated : {book.CreatedAt}");
        }

        // View All Books
        public static void ViewAllBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No book found");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine("-------Book Details------");
                Console.WriteLine($"Title : {book.Title}");
                Console.WriteLine($"Author : {book.Author}");
                Console.WriteLine($"ISBN : {book.ISBN}");
                Console.WriteLine($"Available : {book.IsAvailable}");
                Console.WriteLine($"DateCreated : {book.CreatedAt}");
            }
        }

        // View Available Books
        public static void ViewAvailableBooks()
        {
            bool found = false;

            foreach (var book in books)
            {
                if (book.IsAvailable == true)
                {
                    found = true;
                    Console.WriteLine("-------Available Book------");
                    Console.WriteLine($"Title : {book.Title}");
                    Console.WriteLine($"Author : {book.Author}");
                    Console.WriteLine($"ISBN : {book.ISBN}");
                    Console.WriteLine($"DateCreated : {book.CreatedAt}");
                }
            }

            if (found == false)
            {
                Console.WriteLine("No available book found");
            }
        }

        // Find Book By ISBN
        public static void FindBookByISBN(string isbn)
        {
            Book getBook = null;

            foreach (var book in books)
            {
                if (book.ISBN == isbn)
                {
                    getBook = book;
                    break;
                }
            }

            if (getBook == null)
            {
                Console.WriteLine("Book not found");
                return;
            }

            Console.WriteLine("-------Book Found------");
            Console.WriteLine($"Title : {getBook.Title}");
            Console.WriteLine($"Author : {getBook.Author}");
            Console.WriteLine($"ISBN : {getBook.ISBN}");
            Console.WriteLine($"Available : {getBook.IsAvailable}");
            Console.WriteLine($"DateCreated : {getBook.CreatedAt}");
        }

        // Delete Book
        public static void DeleteBook(string isbn)
        {
            Book getBook = null;

            foreach (var book in books)
            {
                if (book.ISBN == isbn)
                {
                    getBook = book;
                    break;
                }
            }

            if (getBook == null)
            {
                Console.WriteLine("Book does not exist");
                return;
            }

            books.Remove(getBook);
            Console.WriteLine("Book deleted successfully");
        }

        // Count Available Books
        public static void CountAvailableBooks()
        {
            int count = 0;

            foreach (var book in books)
            {
                if (book.IsAvailable == true)
                {
                    count++;
                }
            }

            Console.WriteLine($"Available books : {count}");
        }

        // Borrow Book
        public static void BorrowBook(string isbn)
        {
            Book getBook = null;

            foreach (var book in books)
            {
                if (book.ISBN == isbn)
                {
                    getBook = book;
                    break;
                }
            }

            if (getBook == null)
            {
                Console.WriteLine("Book does not exist");
                return;
            }

            if (getBook.IsAvailable == false)
            {
                Console.WriteLine("Book is already borrowed");
                return;
            }

            getBook.IsAvailable = false;
            Console.WriteLine("Book borrowed successfully");
        }

        // Return Book
        public static void ReturnBook(string isbn)
        {
            Book getBook = null;

            foreach (var book in books)
            {
                if (book.ISBN == isbn)
                {
                    getBook = book;
                    break;
                }
            }

            if (getBook == null)
            {
                Console.WriteLine("Book does not exist");
                return;
            }

            if (getBook.IsAvailable == true)
            {
                Console.WriteLine("Book is already available in the library");
                return;
            }

            getBook.IsAvailable = true;
            Console.WriteLine("Book returned successfully");
        }
    }
