using Microsoft.AspNetCore.Mvc;
using ChainStoreSalesManagement.Models;
using ChainStoreSalesManagement.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq;
using System.IO;
using System;
using System.Collections.Generic;

namespace ChainStoreSalesManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly string _uploadFolder = "/uploads/product/";
        public ProductController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.ProductCategory)
                .Include(p => p.Store)
                .Include(p => p.ProductImages)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Add()
        {
            ViewBag.Categories = await _context.ProductCategories.ToListAsync();
            ViewBag.Stores = await _context.Stores.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product product)
        {
            var files = Request.Form.Files["ImageFiles"];
            TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            if (ModelState.IsValid)
            {
                product.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                var user = await _userManager.GetUserAsync(User);
                product.CreatedBy = user?.Id;
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                // Lưu ảnh
                if (Request.Form.Files.Count > 0)
                {
                    foreach (var file in Request.Form.Files)
                    {
                        if (file.Length > 0)
                        {
                            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _uploadFolder);
                            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(uploads, fileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            var img = new ProductImage
                            {
                                ProductId = product.Id,
                                ImageUrl = _uploadFolder + fileName
                            };
                            _context.ProductImages.Add(img);
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            // Nếu ModelState không hợp lệ, vẫn set CreatedAt nếu là giá trị mặc định
            if (product.CreatedAt == default)
            {
                product.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            }
            ViewBag.Categories = await _context.ProductCategories.ToListAsync();
            ViewBag.Stores = await _context.Stores.ToListAsync();
            return View(product);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            ViewBag.Categories = await _context.ProductCategories.ToListAsync();
            ViewBag.Stores = await _context.Stores.ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();
            var oldProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (ModelState.IsValid)
            {
                TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                product.UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                var user = await _userManager.GetUserAsync(User);
                product.UpdatedBy = user?.Id;
                _context.Update(product);
                await _context.SaveChangesAsync();
                // Lưu ảnh mới nếu có
                if (Request.Form.Files.Count > 0)
                {
                    foreach (var file in Request.Form.Files)
                    {
                        if (file.Length > 0)
                        {
                            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _uploadFolder);
                            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var filePath = Path.Combine(uploads, fileName);
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }
                            var img = new ProductImage
                            {
                                ProductId = product.Id,
                                ImageUrl = _uploadFolder + fileName
                            };
                            _context.ProductImages.Add(img);
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = await _context.ProductCategories.ToListAsync();
            ViewBag.Stores = await _context.Stores.ToListAsync();
            return View(product);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product != null)
            {
                // Xóa file ảnh
                foreach (var img in product.ProductImages)
                {
                    var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imgPath))
                        System.IO.File.Delete(imgPath);
                }
                _context.ProductImages.RemoveRange(product.ProductImages);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
