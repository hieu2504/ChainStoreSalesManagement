using Microsoft.AspNetCore.Mvc;
using ChainStoreSalesManagement.Models;
using ChainStoreSalesManagement.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace ChainStoreSalesManagement.Controllers
{
    public class StoreController : Controller
    {
        private readonly AppDbContext _context;
        public StoreController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Store
        public async Task<IActionResult> Index()
        {
            var stores = await _context.Stores.Include(s => s.Owner).ToListAsync();
            return View(stores);
        }

        // GET: Store/Add
        public IActionResult Add()
        {
            // Lấy danh sách user để chọn chủ sở hữu
            var users = _context.Users
                .Select(u => new { u.Id, u.UserName, u.FullName })
                .ToList();
            ViewBag.Users = users;
            return View();
        }

        // POST: Store/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Store store)
        {
            if (ModelState.IsValid)
            {
                _context.Stores.Add(store);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Nếu lỗi, nạp lại danh sách user
            var users = _context.Users
                .Select(u => new { u.Id, u.UserName, u.FullName })
                .ToList();
            ViewBag.Users = users;
            return View(store);
        }

        // GET: Store/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var store = await _context.Stores.FindAsync(id);
            if (store == null) return NotFound();
            // Lấy danh sách user để chọn chủ sở hữu
            var users = _context.Users
                .Select(u => new { u.Id, u.UserName, u.FullName })
                .ToList();
            ViewBag.Users = users;
            return View(store);
        }

        // POST: Store/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Store store)
        {
            if (id != store.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(store);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Nếu lỗi, nạp lại danh sách user
            var users = _context.Users
                .Select(u => new { u.Id, u.UserName, u.FullName })
                .ToList();
            ViewBag.Users = users;
            return View(store);
        }

        // GET: Store/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var store = await _context.Stores.FindAsync(id);
            if (store == null) return NotFound();
            return View(store);
        }

        // POST: Store/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var store = await _context.Stores.FindAsync(id);
            if (store != null)
            {
                _context.Stores.Remove(store);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
