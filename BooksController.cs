using Assignment11._3._1.Data;
using Assignment11._3._1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._3._1.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController(AppDbContext ctx) : ControllerBase
    {
        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
            => await ctx.Books.AsNoTracking().ToListAsync();

        // GET: api/books/9780131103627
        [HttpGet("{isbn}")]
        public async Task<ActionResult<Book>> GetOne(string isbn)
        {
            var book = await ctx.Books.FindAsync(isbn);
            return book is null ? NotFound() : book;
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            if (await ctx.Books.AnyAsync(b => b.ISBN == book.ISBN))
                return Conflict($"ISBN {book.ISBN} already exists.");

            ctx.Books.Add(book);
            await ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOne), new { isbn = book.ISBN }, book);
        }

        // PUT: api/books/9780131103627
        [HttpPut("{isbn}")]
        public async Task<IActionResult> Update(string isbn, Book book)
        {
            if (isbn != book.ISBN) return BadRequest("ISBN in URL and body must match.");

            var exists = await ctx.Books.AnyAsync(b => b.ISBN == isbn);
            if (!exists) return NotFound();

            ctx.Entry(book).State = EntityState.Modified;
            await ctx.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/books/9780131103627
        [HttpDelete("{isbn}")]
        public async Task<IActionResult> Delete(string isbn)
        {
            var book = await ctx.Books.FindAsync(isbn);
            if (book is null) return NotFound();

            ctx.Books.Remove(book);
            await ctx.SaveChangesAsync();
            return NoContent();
        }
    }
}
