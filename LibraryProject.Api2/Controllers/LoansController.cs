using LibraryProject.Core.IServices;
using LibraryProject.Core.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] // ✅ רק מחוברים
[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    // שליפת כל ההשאלות
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await _loanService.GetAllAsync());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // שליפת השאלה לפי ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            return Ok(await _loanService.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // שליפת כל ההשאלות של חבר מסוים
    [HttpGet("member/{memberId}")]
    public async Task<IActionResult> GetByMember(int memberId)
    {
        try
        {
            return Ok(await _loanService.GetByMemberAsync(memberId));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // השאלת ספר
    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow(BorrowRequest request) // ✅ במקום LoanResource
    {
        try
        {
            await _loanService.BorrowBookAsync(request.BookId, request.MemberId);
            return Ok("הספר הושאל בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    // החזרת ספר
    [HttpPut("return/{loanId}")]
    public async Task<IActionResult> Return(int loanId)
    {
        try
        {
            await _loanService.ReturnBookAsync(loanId);
            return Ok("הספר הוחזר בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}