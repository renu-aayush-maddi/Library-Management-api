using LibraryManagement.API.Models.DTOs;
using LibraryManagement.API.Models;

namespace LibraryManagement.API.Interfaces;

public interface IBookService
{
    void AddBook(AddBookRequestDto dto);

    List<BookResponseDto> GetAllBooks();

    BookResponseDto? GetBookById(int id);

    List<BookResponseDto> SearchBooks(string title);
}