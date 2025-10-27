// File: Controllers/UsersController.cs  <--- add this file
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tapioca.Models;
// using BCrypt.Net; // optional for hashing

namespace tapioca.Controllers
{
    public class UsersController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        // READ: list users
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.AsNoTracking().ToListAsync();
            return View(users);
        }

        // CREATE: show form
        public IActionResult Create() => View();

        // CREATE: handle form post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Password")] User user)
        {
            if (!ModelState.IsValid) return View(user);

            // hash password before saving (recommended)
            //user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            _context.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: show edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            // Clear password field for UI (so edit doesn't reveal hash)
            user.Password = string.Empty;
            return View(user);
        }

        // UPDATE: handle edit post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Password")] User user)
        {
            if (id != user.Id) return NotFound();
            if (!ModelState.IsValid) return View(user);

            var dbUser = await _context.Users.FindAsync(id);
            if (dbUser == null) return NotFound();

            dbUser.Name = user.Name;
            // if (!string.IsNullOrWhiteSpace(user.Password))
            // {
            //     // update hash only if a new password was provided
            //     dbUser.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            // }

            _context.Update(dbUser);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE: confirm
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }

        // DELETE: perform deletion
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
