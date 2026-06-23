using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using LibraryProject.Core.IServices;
using Microsoft.AspNetCore.Authorization;

[Authorize] // ✅ רק מחוברים
[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly IBookService _bookService;
    private readonly ILoanService _loanService;
    private readonly IMemberService _memberService;

    public AiController(IConfiguration configuration, IBookService bookService, ILoanService loanService, IMemberService memberService)
    {
        _httpClient = new HttpClient();
        _apiKey = configuration["GeminiApiKey"];
        _bookService = bookService;
        _loanService = loanService;
        _memberService = memberService;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        var books = await _bookService.GetAllAsync();
        var loans = await _loanService.GetAllAsync();
        var members = await _memberService.GetAllAsync();

        var context = $@"
אתה עוזר חכם של ספרייה. הנה המידע העדכני מהמערכת:
ספרים: {JsonSerializer.Serialize(books)}
השאלות פעילות: {JsonSerializer.Serialize(loans.Where(l => l.ReturnDate == null))}
חברים: {JsonSerializer.Serialize(members)}
ענה בעברית, בצורה ידידותית וקצרה.
שאלת המשתמש: {request.Message}";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = context } } } }
        };

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(url, content);
        var responseString = await response.Content.ReadAsStringAsync();
        var parsed = JsonDocument.Parse(responseString);

        if (parsed.RootElement.TryGetProperty("error", out var error))
            return BadRequest(error.GetProperty("message").GetString());

        var answer = parsed.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return Ok(new { reply = answer });
    }

    [HttpPost("book-details")]
    public async Task<IActionResult> GetBookDetails([FromBody] BookDetailsRequest request)
    {
        var prompt = $@"
אני צריך פרטים על הספר: ""{request.Title}""
החזר תשובה ב-JSON בלבד, בפורמט הזה בדיוק ללא שום טקסט נוסף:
{{
    ""author"": ""שם המחבר"",
    ""isbn"": ""מספר ISBN אם ידוע, אחרת null"",
    ""description"": ""תיאור קצר של 2-3 משפטים"",
    ""ageGroup"": ""ילדים או נוער או מבוגר""
}}";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash:generateContent?key={_apiKey}";
        var body = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } }
        };

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(url, content);
        var responseString = await response.Content.ReadAsStringAsync();
        var parsed = JsonDocument.Parse(responseString);

        if (parsed.RootElement.TryGetProperty("error", out var error))
            return BadRequest(error.GetProperty("message").GetString());

        var answer = parsed.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return Ok(answer);
    }
}

public class ChatRequest
{
    public string Message { get; set; }
}

public class BookDetailsRequest
{
    public string Title { get; set; }
}