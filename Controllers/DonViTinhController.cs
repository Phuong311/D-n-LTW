// File: Controllers/DonViTinhController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class DonViTinhController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonViTinhController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DonViTinh
        public async Task<IActionResult> Index()
        {
            var donViTinhs = await _context.DonViTinhs
                .Include(d => d.VatTus)
                .OrderBy(d => d.TenDonVi)
                .ToListAsync();

            return View(donViTinhs);
        }

        // GET: DonViTinh/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donViTinh = await _context.DonViTinhs
                .Include(d => d.VatTus)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (donViTinh == null) return NotFound();

            return View(donViTinh);
        }

        // GET: DonViTinh/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DonViTinh/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonViTinh donViTinh)
        {
            if (ModelState.IsValid)
            {
                

                _context.Add(donViTinh);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm đơn vị tính thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(donViTinh);
        }

        // GET: DonViTinh/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var donViTinh = await _context.DonViTinhs.FindAsync(id);
            if (donViTinh == null) return NotFound();

            return View(donViTinh);
        }

        // POST: DonViTinh/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonViTinh donViTinh)
        {
            if (id != donViTinh.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                   

                    _context.Update(donViTinh);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật đơn vị tính thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonViTinhExists(donViTinh.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(donViTinh);
        }

        // GET: DonViTinh/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donViTinh = await _context.DonViTinhs
                .Include(d => d.VatTus)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (donViTinh == null) return NotFound();

            // Kiểm tra ràng buộc
            if (donViTinh.VatTus?.Count > 0)
            {
                TempData["Error"] = "Không thể xóa đơn vị tính này vì đang có vật tư sử dụng!";
                return RedirectToAction(nameof(Index));
            }

            return View(donViTinh);
        }

        // POST: DonViTinh/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donViTinh = await _context.DonViTinhs.FindAsync(id);
            if (donViTinh != null)
            {
                _context.DonViTinhs.Remove(donViTinh);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa đơn vị tính thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DonViTinhExists(int id)
        {
            return _context.DonViTinhs.Any(e => e.Id == id);
        }
    }
}