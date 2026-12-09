using IdentityDemoAPp.Models;
using IdentityDemoAPp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using IdentityDemoAPp.Filters;
namespace LibraryApp.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly ApplicationDbContext _db;
    public BooksController(ApplicationDbContext db) => _db = db;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Everyone logged in can browse
    public async Task<IActionResult> Index(string? search)
    {
        var q = _db.Books.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(b => b.Title.Contains(search) || b.Author.Contains(search));

        // this user's pending/approved requests
        var active = await _db.BorrowRequests
            .Where(r => r.UserId == CurrentUserId &&
                   (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Approved))
            .ToListAsync();

        ViewBag.Pending = active.Where(r => r.Status == RequestStatus.Pending)
                                 .Select(r => r.BookId).ToList();
        ViewBag.Approved = active.Where(r => r.Status == RequestStatus.Approved)
                                 .Select(r => r.BookId).ToList();

        return View(await q.OrderBy(b => b.Title).ToListAsync());
    }

    [Authorize(Roles = "User")]
    [NoCache]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestBook(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book == null) return NotFound();

        var exists = await _db.BorrowRequests.AnyAsync(r => r.BookId == bookId && r.UserId == CurrentUserId &&
            (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Approved));
        if (exists) { TempData["Msg"] = "You already have an active request for this book."; return RedirectToAction(nameof(Index)); }

        _db.BorrowRequests.Add(new BorrowRequest { BookId = bookId, UserId = CurrentUserId });
        await _db.SaveChangesAsync();
        TempData["Msg"] = $"Request sent for \"{book.Title}\". An admin will review it.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize(Roles = "User")]
    [NoCache]
    public async Task<IActionResult> MyRequests()
    {
        var list = await _db.BorrowRequests.Include(r => r.Book)
            .Where(r => r.UserId == CurrentUserId)
            .OrderByDescending(r => r.RequestedOn).ToListAsync();
        return View(list);
    }
}
