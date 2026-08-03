using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Library_Management_System;

internal class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();
        int selection;

        do
        {
            Console.WriteLine("1.Add Book");
            Console.WriteLine("2.Add Member");
            Console.WriteLine("3.Add Librarian");
            Console.WriteLine("4.Borrow Book (select Member and Book by id)");
            Console.WriteLine("5.Show All Books");
            Console.WriteLine("6.Show All Members");
            Console.WriteLine("7.Show All Librarians");
            Console.WriteLine("8.Find a Book by id or title");
            Console.WriteLine("9.Find a Member by id or name");
            Console.WriteLine("10.Exit");

            Console.WriteLine("===========================================================");

            Console.WriteLine("Enter your selection");
            selection = Convert.ToInt32(Console.ReadLine());

            switch (selection)
            {
                case 1:
                    {
                        Console.WriteLine("Enter a Book ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter a Title: ");
                        string title = Console.ReadLine();

                        Console.WriteLine("Enter a Author: ");
                        string author = Console.ReadLine();

                        Console.WriteLine("Is Available: ");
                        bool isavailable = Convert.ToBoolean(Console.ReadLine());

                        Book book = new Book()
                        {
                            BookId = id,
                            Title = title,
                            Author = author,
                            IsAvailable = isavailable
                        };
                        if (library.AddBook(book))
                            Console.WriteLine("Book added successfully. ");
                        else
                            Console.WriteLine("Book ID already exists");

                    }
                    break;
                case 2:
                    {
                        Console.WriteLine("Enter a memberId: ");
                        int memberId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter a name: ");
                        string name = Console.ReadLine();

                        Member member = new()
                        {
                            MemberId = memberId,
                            Name = name
                        };

                        if (library.AddMember(member))
                            Console.WriteLine("Member added successfully.");
                        else
                            Console.WriteLine("Member ID already exists");
                    }
                    break;
                case 3:
                    {
                        Console.WriteLine("Enter a Librarian ID: ");
                        int librarianId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter aName: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Enter a Department: ");
                        string department = Console.ReadLine();

                        Librarian librarian = new()
                        {
                            LibrarianId = librarianId,
                            Name = name,
                            Department = department
                        };
                        if (library.AddLibrarian(librarian))
                            Console.WriteLine("Librarian added successfully.");
                        else
                            Console.WriteLine("Librarian ID already exists.");
                    }
                    break;
                case 4:
                    {
                        Console.WriteLine("Enter a MemberId");
                        int memberId = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter a BookID: ");
                        int bookId = Convert.ToInt32(Console.ReadLine());

                        bool borrowed = library.BorrowBookForMember(memberId, bookId);

                        if (borrowed)
                            Console.WriteLine("The book was successfully borrowed");
                        else
                            Console.WriteLine("The book could not be borrowed");




                    }
                    break;
                case 5:
                    {
                        if (library.Books.Count == 0)
                        {
                            Console.WriteLine("No books available.");
                            break;
                        }
                        Console.WriteLine("All Books:");
                        foreach (var book in library.Books)
                            Console.WriteLine(book.PrintDetails());
                    }
                    break;

                case 6:
                    {
                        if (library.Members.Count == 0)
                        {
                            Console.WriteLine("No members available.");
                            break;
                        }
                        Console.WriteLine("All Members:");
                        foreach (var member in library.Members)
                            Console.WriteLine(member.PrintDetails());
                    }
                    break;

                case 7:
                    {
                        if (library.Librarians.Count == 0)
                        {
                            Console.WriteLine("No librarians available.");
                            break;
                        }
                        Console.WriteLine("All Librarians:");
                        foreach (var librarian in library.Librarians)
                            Console.WriteLine(librarian.PrintDetails());
                    }
                    break;

                case 8:
                    {
                        Console.WriteLine("1. Search by ID");
                        Console.WriteLine("2. Search by Title");

                        int choice = Convert.ToInt32(Console.ReadLine());

                        if (choice == 1)
                        {
                            Console.Write("Enter Book ID: ");
                            int bookId = Convert.ToInt32(Console.ReadLine());

                            Book book = library.FindBook(bookId);

                            if (book != null)
                                Console.WriteLine(book.PrintDetails());
                            else
                                Console.WriteLine("Book not found.");
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter Book Title: ");
                            string title = Console.ReadLine();

                            bool found = false;

                            foreach (Book book in library.Books)
                            {
                                if (book.Title == title)
                                {
                                    Console.WriteLine(book.PrintDetails());
                                    found = true;
                                }
                            }

                            if (!found)
                                Console.WriteLine("Book not found.");
                        }
                        else
                            Console.WriteLine("Invalid choice.");

                    }
                    break;


                case 9:
                    {
                        Console.WriteLine("1. Search by ID");
                        Console.WriteLine("2. Search by Name");

                        int choice = Convert.ToInt32(Console.ReadLine());

                        if (choice == 1)
                        {
                            Console.Write("Enter Member ID: ");
                            int memberId = Convert.ToInt32(Console.ReadLine());

                            Member member = library.FindMember(memberId);

                            if (member != null)
                                Console.WriteLine(member.PrintDetails());
                            else
                                Console.WriteLine("Member not found.");
                        }
                        else if (choice == 2)
                        {
                            Console.Write("Enter Member Name: ");
                            string name = Console.ReadLine();

                            bool found = false;

                            foreach (Member member in library.Members)
                            {
                                if (member.Name == name)
                                {
                                    Console.WriteLine(member.PrintDetails());
                                    found = true;
                                }
                            }

                            if (!found)
                                Console.WriteLine("Member not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");
                        }
                    }
                    break;


                case 10:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid selection. Please choose a number between 1 and 10.");
                    break;
            }














        } while (selection != 10);
    }
}
