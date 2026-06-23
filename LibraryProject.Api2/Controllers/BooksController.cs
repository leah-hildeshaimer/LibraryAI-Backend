using LibraryProject.Core.IServices;
using LibraryProject.Core.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] // ✅ רק מחוברים רואים ספרים
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // שליפת כל הספרים
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await _bookService.GetAllAsync());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // שליפת ספר לפי ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            return Ok(await _bookService.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // הוספת ספר חדש
    [HttpPost]
    public async Task<IActionResult> Add(BookResource book)
    {
        try
        {
            await _bookService.AddAsync(book);
            return Ok("הספר נוסף בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // עדכון ספר קיים
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BookResource book)
    {
        try
        {
            await _bookService.UpdateAsync(id, book);
            return Ok("הספר עודכן בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // מחיקת ספר
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _bookService.DeleteAsync(id);
            return Ok("הספר נמחק בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}