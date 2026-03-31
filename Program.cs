//LIBRARY BOOK MANAGEMENT

using LibraryBookManagement;

var running = true;

while (running)
{
    Console.WriteLine("\n===== ROLE SELECTION =====");
    Console.WriteLine("1. Admin");
    Console.WriteLine("2. User");
    Console.WriteLine("3. Exit");
    Console.Write("Enter your choice: ");

    var role = Console.ReadLine();

    switch (role)
    {
        case "1":
            AdminMenu();
            break;

        case "2":
            UserMenu();
            break;

        case "3":
            running = false;
            Console.WriteLine("Exiting program...");
            break;

        default:
            Console.WriteLine("Invalid choice");
            break;
    }
}


void AdminMenu()
{
    var adminRunning = true;

    while (adminRunning)
    {
        Console.WriteLine("\n===== ADMIN MENU =====");
        Console.WriteLine("1. Add Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Find Book by ISBN");
        Console.WriteLine("4. Delete Book");
        Console.WriteLine("5. Count Available Books");
        Console.WriteLine("6. Main Menu");
        Console.Write("Enter choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Enter title: ");
                string title = Console.ReadLine();

                Console.Write("Enter author: ");
                string author = Console.ReadLine();

                LibraryService.AddBook(title, author);
                break;

            case "2":
                LibraryService.ViewAllBooks();
                break;

            case "3":
                Console.Write("Enter ISBN: ");
                string isbn = Console.ReadLine();

                LibraryService.FindBookByISBN(isbn);
                break;

            case "4":
                Console.Write("Enter ISBN: ");
                string delIsbn = Console.ReadLine();

                LibraryService.DeleteBook(delIsbn);
                break;

            case "5":
                LibraryService.CountAvailableBooks();
                break;

            case "6":
                adminRunning = false;
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}


void UserMenu()
{
    var userRunning = true;

    while (userRunning)
    {
        Console.WriteLine("\n===== USER MENU =====");
        Console.WriteLine("1. View Available Books");
        Console.WriteLine("2. Borrow Book");
        Console.WriteLine("3. Return Book");
        Console.WriteLine("4. Find Book by ISBN");
        Console.WriteLine("5. Main Menu");
        Console.Write("Enter choice: ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                LibraryService.ViewAvailableBooks();
                break;

            case "2":
                Console.Write("Enter ISBN: ");
                string borrowIsbn = Console.ReadLine();

                LibraryService.BorrowBook(borrowIsbn);
                break;

            case "3":
                Console.Write("Enter ISBN: ");
                string returnIsbn = Console.ReadLine();

                LibraryService.ReturnBook(returnIsbn);
                break;

            case "4":
                Console.Write("Enter ISBN: ");
                string isbn = Console.ReadLine();

                LibraryService.FindBookByISBN(isbn);
                break;

            case "5":
                userRunning = false;
                break;

            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}

