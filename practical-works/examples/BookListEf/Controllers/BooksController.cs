using BookListEf.Data;
using BookListEf.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookListEf.Controllers;

public class BooksController(AppDbContext context) : Controller
{
    private const int PageSize = 3;

    public async Task<IActionResult> Index(
        string? searchString,
        string? genre,
        string? sortOrder,
        int page = 1)
    {
        var query = context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(b =>
                b.Title.Contains(searchString) ||
                b.Author.Contains(searchString));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(b => b.Genre == genre);
        }

        ViewData["CurrentSort"] = sortOrder ?? string.Empty;
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentGenre"] = genre;

        ViewData["YearSort"] = sortOrder == "year_desc" ? "year" : "year_desc";
        ViewData["TitleSort"] = sortOrder == "title" ? "title_desc" : "title";
        ViewData["AuthorSort"] = sortOrder == "author" ? "author_desc" : "author";

        query = sortOrder switch
        {
            "year_desc" => query.OrderByDescending(b => b.Year),
            "year" => query.OrderBy(b => b.Year),
            "title_desc" => query.OrderByDescending(b => b.Title),
            "title" => query.OrderBy(b => b.Title),
            "author_desc" => query.OrderByDescending(b => b.Author),
            "author" => query.OrderBy(b => b.Author),
            _ => query.OrderByDescending(b => b.Year)
        };

        ViewData["Genres"] = await context.Books
            .Select(b => b.Genre)
            .Where(g => g != null)
            .Distinct()
            .OrderBy(g => g)
            .ToListAsync();

        var totalCount = await query.CountAsync();

        if (page < 1)
        {
            page = 1;
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
        }

        var books = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        ViewData["TotalCount"] = totalCount;
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;

        return View(books);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? NotFound() : View(book);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Author,Year,Genre")] Book book)
    {
        if (ModelState.IsValid)
        {
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.FindAsync(id);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Year,Genre")] Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            context.Books.Update(book);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Books.AnyAsync(b => b.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await context.Books.FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await context.Books.FindAsync(id);

        if (book is not null)
        {
            context.Books.Remove(book);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
