using IdentityDemoAPp.Data;
using IdentityDemoAPp.Filters;
using IdentityDemoAPp.Models;
using IdentityDemoAPp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityDemoAPp.Controllers
{
    [Authorize(Roles = "Admin")]
    [NoCache]   // whole controller is admin-only
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) => _db = db;

        [HttpGet] public IActionResult AddBooks() => View(new Book());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooks(Book book)
        {
            if (!ModelState.IsValid) return View(book);
            book.AvailableCopies = book.TotalCopies;
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            TempData["Msg"] = "Book added.";
            return RedirectToAction("Index", "Books");
        }

        public async Task<IActionResult> Requests()
        {
            var list = await _db.BorrowRequests
                .Include(r => r.Book)
                .Include(r => r.User)
                .OrderBy(r => r.Status == RequestStatus.Pending ? 0 : 1)
                .ThenByDescending(r => r.RequestedOn)
                .ToListAsync();

            return View(list);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var r = await _db.BorrowRequests.Include(x => x.Book).FirstOrDefaultAsync(x => x.Id == id);
            if (r == null || r.Status != RequestStatus.Pending) return RedirectToAction(nameof(Requests));

            if (r.Book!.AvailableCopies < 1)
            {
                TempData["Msg"] = "No copies available to lend.";
                return RedirectToAction(nameof(Requests));
            }
            r.Book.AvailableCopies--;
            r.Status = RequestStatus.Approved;
            r.DecidedOn = DateTime.UtcNow;
            r.DueDate = DateTime.UtcNow.AddDays(14);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Requests));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var r = await _db.BorrowRequests.FindAsync(id);
            if (r != null && r.Status == RequestStatus.Pending)
            {
                r.Status = RequestStatus.Rejected;
                r.DecidedOn = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Requests));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkReturned(int id)
        {
            var r = await _db.BorrowRequests.Include(x => x.Book).FirstOrDefaultAsync(x => x.Id == id);
            if (r != null && r.Status == RequestStatus.Approved)
            {
                r.Status = RequestStatus.Returned;
                r.Book!.AvailableCopies++;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Requests));
        }
    }
}