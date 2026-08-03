namespace Library_Management_System;

internal class Member

{
    public int MemberId { get; init; }
    public string Name { get; init; }

    public List<Book> BorrowedBooks { get; set; } = new();

    public bool BorrowBook(Book book)
    {
        if (book.IsAvailable)
        {
            BorrowedBooks.Add(book);
            book.IsAvailable = false;
            return true;
        }
        else
            return false;
    }
    public string PrintDetails()
    {
        return $"Member Id:{MemberId} , Name: {Name}, Borrowed Books Count: {BorrowedBooks.Count}";
    }

}
