namespace Library_Management_System;

internal class Librarian
{
    public int LibrarianId { get; set; }
    public string Name { get; init; }
    public string Department { get; init; }

    public string PrintDetails()
    {
        return $"Librarian Id: {LibrarianId}, Name: {Name}, Department: {Department}";
    }

}
