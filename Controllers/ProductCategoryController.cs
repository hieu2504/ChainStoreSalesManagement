using Microsoft.AspNetCore.Mvc;
using ChainStoreSalesManagement.Models;
using ChainStoreSalesManagement.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Identity;

namespace ChainStoreSalesManagement.Controllers
{
public class ProductCategoryController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly string _uploadFolder = "/uploads/productcategory/";
    public ProductCategoryController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

        // GET: ProductCategory
        public async Task<IActionResult> Index()
        {
            var categories = await _context.ProductCategories.ToListAsync();
            // Lấy danh sách user Id-UserName
            var userIds = categories
                .SelectMany(c => new[] { c.CreatedBy, c.UpdatedBy })
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName);
            ViewBag.UserDict = users;
            return View(categories);
        }

        // GET: ProductCategory/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: ProductCategory/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductCategory category)
        {
            var file = Request.Form.Files["ImageFile"];
            if (file != null && file.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _uploadFolder);
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                category.ImageUrl = _uploadFolder + fileName;
            }
            if (ModelState.IsValid)
            {
                TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                category.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                var user = await _userManager.GetUserAsync(User);
                category.CreatedBy = user?.Id;
                _context.ProductCategories.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: ProductCategory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: ProductCategory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCategory category)
        {
            if (id != category.Id) return NotFound();
            var file = Request.Form.Files["ImageFile"];
            var oldCategory = await _context.ProductCategories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (file != null && file.Length > 0)
            {
                // Xóa ảnh cũ nếu có
                if (oldCategory != null && !string.IsNullOrEmpty(oldCategory.ImageUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldCategory.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _uploadFolder);
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                category.ImageUrl = _uploadFolder + fileName;
            }
            else if (oldCategory != null)
            {
                // Giữ nguyên ảnh cũ nếu không upload mới
                category.ImageUrl = oldCategory.ImageUrl;
            }
            if (ModelState.IsValid)
            {
                TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                category.UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                var user = await _userManager.GetUserAsync(User);
                category.UpdatedBy = user?.Id;
                _context.Update(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: ProductCategory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: ProductCategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category != null)
            {
                // Xóa file ảnh nếu có
                if (!string.IsNullOrEmpty(category.ImageUrl))
                {
                    var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", category.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imgPath))
                        System.IO.File.Delete(imgPath);
                }
                _context.ProductCategories.Remove(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
