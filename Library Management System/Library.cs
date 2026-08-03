namespace Library_Management_System;

internal class Library
{
    public List<Book> Books { get; set; } = new();
    public List<Member> Members { get; set; } = new();
    public List<Librarian> Librarians { get; set; } = new();

    public bool AddBook(Book book)
    {
        foreach (var item in Books)
        {
            if (item.BookId == book.BookId)
            {
                return false; // Book with the same ID already exists
            }
        }
        Books.Add(book);
        return true;

    }
    public bool AddMember(Member member)
    {
        foreach (var item in Members)
        {
            if (item.MemberId == member.MemberId)
            {
                return false; // Member with the same ID already exists
            }
        }
        Members.Add(member);
        return true;
    }
    public bool AddLibrarian(Librarian librarian)
    {
        foreach (var item in Librarians)
        {
            if (item.LibrarianId == librarian.LibrarianId)
            {
                return false; // Librarian with the same ID already exists
            }
        }
        Librarians.Add(librarian);
        return true;
    }
    // Book FindBook (int bookId)
    public Book FindBook(int bookId)
    {
        foreach (var item in Books)
        {
            if (item.BookId == bookId)
            {
                return item;
            }


        }
        return null; // Book not found
    }
    public Member FindMember(int memberId)
    {
        foreach (var item in Members)
        {
            if (item.MemberId == memberId)
            {
                return item;
            }
        }
        return null; // Member not found
    }
    public Librarian FindLibrarian(int librarianId)
    {
        foreach (var item in Librarians)
        {
            if (item.LibrarianId == librarianId)
                return item;
        }
        return null;
    }
    public bool BorrowBookForMember(int memberId, int bookId)
    {
        Member member = FindMember(memberId);
        Book book = FindBook(bookId);
        if (member == null || book == null)
            return false;

        return member.BorrowBook(book);

    }






}
