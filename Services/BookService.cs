using LibraryManagement.API.Interfaces;
using LibraryManagement.API.Models;
using LibraryManagement.API.Enums;
using LibraryManagement.API.Data;
using LibraryManagement.API.Models.DTOs;

namespace LibraryManagement.API.Services;

public class BookService : IBookService
{
    private readonly IBookRepository bookRepository;
    private readonly AppDbContext context;

    public BookService(IBookRepository bookRepository , AppDbContext context)
    {
        this.bookRepository = bookRepository;
        this.context = context;
    }

    public void AddBook(AddBookRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new Exception("Book title is required");
            }

        Bookcategory? category = context.Bookcategories.FirstOrDefault(c =>
                                c.Categoryid == dto.Categoryid);

        if (category == null)
        {
            throw new Exception("Invalid category id");
        }

        bool duplicateIsbn = bookRepository.GetAllBooks().Any(b => b.Isbn == dto.Isbn);

        if (duplicateIsbn)
        {
            throw new Exception("ISBN already exists");
        }

        Book book = new Book()
        {
            Title = dto.Title,
            Isbn = dto.Isbn,
            Publishedyear = dto.Publishedyear,
            Categoryid = dto.Categoryid,
            Publisher = dto.Publisher,
            Description = dto.Description,
            Createdat = DateTime.Now
        };

        bookRepository.AddBook(book);

        bookRepository.SaveChanges();
    }
    

    public void AddBookCopy(Bookcopy copy)
    {
        copy.Status = BookCopyStatus.available;

        copy.Addeddate = DateOnly.FromDateTime(DateTime.Now);

        bookRepository.AddBookCopy(copy);

        bookRepository.SaveChanges();
    }

    public List<BookResponseDto> GetAllBooks()
    {
        return bookRepository
            .GetAllBooks()
            .Select(b => new BookResponseDto
            {
                Bookid = b.Bookid,
                Title = b.Title,
                Isbn = b.Isbn,
                Publishedyear = b.Publishedyear ?? 0,
                Category = b.Category.Categoryname
            })
            .ToList();
    }

    public BookResponseDto? GetBookById(int id)
    {
        var book = bookRepository.GetBookById(id);

        if (book == null)
        {
            return null;
        }

        return new BookResponseDto
        {
            Bookid = book.Bookid,
            Title = book.Title,
            Isbn = book.Isbn,
            Publishedyear = book.Publishedyear ?? 0,
            Category = book.Category.Categoryname
        };
    }

    public List<AvailableBookDto> GetAvailableBooks()
    {
        return context.Books
            .Select(b => new AvailableBookDto
            {
                Bookid = b.Bookid,
                Title = b.Title,
                Category = b.Category.Categoryname,

                AvailableCopies = b.Bookcopies.Count(c =>
                                            c.Status == BookCopyStatus.available)
            })
            .Where(b => b.AvailableCopies > 0)
            .ToList();
    }
    public List<BookResponseDto> SearchBooks(string title)
    {
        return bookRepository
            .SearchBooks(title)
            .Select(b => new BookResponseDto
            {
                Bookid = b.Bookid,
                Title = b.Title,
                Isbn = b.Isbn,
                Publishedyear = b.Publishedyear ?? 0,
                Category = b.Category.Categoryname
            })
            .ToList();
    }

    public void MarkDamaged(int copyId)
    {
        Bookcopy? copy = bookRepository.GetCopyById(copyId);

        if (copy == null)
        {
            throw new Exception("Book copy not found");
        }

        copy.Status = BookCopyStatus.damaged;
        bookRepository.UpdateBookCopy(copy);
        bookRepository.SaveChanges();
    }

    public void AddCategory(Bookcategory category)
    {
        bool categoryExists =
            bookRepository
            .GetAllCategories()
            .Any(c => c.Categoryname.ToLower() == category.Categoryname.ToLower());

        if (categoryExists)
        {
            throw new Exception("Category already exists");
        }

        bookRepository.AddCategory(category);

        bookRepository.SaveChanges();
    }

    public List<Bookcategory> GetAllCategories()
    {
        return bookRepository.GetAllCategories();
    }
}