namespace Library_Management_System;

internal class Book
{
    public int BookId { get; init; }
    public string Title { get; init; }

    public string Author { get; set; }

    public bool IsAvailable { get; set; }

    public string PrintDetails()
    {
        return $"Book ID: {BookId}, Title: {Title}, Author: {Author}, Is Available: {IsAvailable}";
    }




}
