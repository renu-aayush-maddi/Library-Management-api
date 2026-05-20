namespace LibraryManagement.API.Models.DTOs;

public class BookResponseDto
{
    public int Bookid { get; set; }

    public string Title { get; set; }

    public string Isbn { get; set; }

    public int Publishedyear { get; set; }

    public string Category { get; set; }
}