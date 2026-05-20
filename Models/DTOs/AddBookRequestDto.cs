namespace LibraryManagement.API.Models.DTOs;

public class AddBookRequestDto
{
    public string Title { get; set; }

    public string Isbn { get; set; }

    public int Publishedyear { get; set; }

    public int Categoryid { get; set; }

    public string? Publisher { get; set; }

    public string? Description { get; set; }
}