using LibraryProject.Core.IServices;
using LibraryProject.Core.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")] // ✅ רק אדמין!
[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    // שליפת כל החברים
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            return Ok(await _memberService.GetAllAsync());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // שליפת חבר לפי ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            return Ok(await _memberService.GetByIdAsync(id));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // הוספת חבר חדש
    [HttpPost]
    public async Task<IActionResult> Add(MemberResource member)
    {
        try
        {
            await _memberService.AddAsync(member);
            return Ok("החבר נוסף בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // עדכון פרטי חבר
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MemberResource member)
    {
        try
        {
            await _memberService.UpdateAsync(id, member);
            return Ok("החבר עודכן בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // מחיקת חבר — לא יעבוד אם יש ספרים מושאלים!
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _memberService.DeleteAsync(id);
            return Ok("החבר נמחק בהצלחה");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}