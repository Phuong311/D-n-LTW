// File: Controllers/NhaCungCapController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class NhaCungCapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NhaCungCapController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: NhaCungCap
        public async Task<IActionResult> Index()
        {
            return View(await _context.NhaCungCaps.OrderBy(n => n.TenNCC).ToListAsync());
        }

        // GET: NhaCungCap/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NhaCungCap/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhaCungCap nhaCungCap)
        {
            if (ModelState.IsValid)
            {
                if (await _context.NhaCungCaps.AnyAsync(n => n.MaNCC == nhaCungCap.MaNCC))
                {
                    ModelState.AddModelError("MaNCC", "Mã NCC đã tồn tại");
                    return View(nhaCungCap);
                }

                _context.Add(nhaCungCap);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm nhà cung cấp thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(nhaCungCap);
        }

        // GET: NhaCungCap/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nhaCungCap = await _context.NhaCungCaps.FindAsync(id);
            if (nhaCungCap == null) return NotFound();

            return View(nhaCungCap);
        }

        // POST: NhaCungCap/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhaCungCap nhaCungCap)
        {
            if (id != nhaCungCap.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (await _context.NhaCungCaps.AnyAsync(n => n.MaNCC == nhaCungCap.MaNCC && n.Id != id))
                    {
                        ModelState.AddModelError("MaNCC", "Mã NCC đã tồn tại");
                        return View(nhaCungCap);
                    }

                    _context.Update(nhaCungCap);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật nhà cung cấp thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhaCungCapExists(nhaCungCap.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nhaCungCap);
        }

        // GET: NhaCungCap/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var nhaCungCap = await _context.NhaCungCaps
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nhaCungCap == null) return NotFound();

            // Kiểm tra ràng buộc
            if (await _context.PhieuNhaps.AnyAsync(p => p.NhaCungCapId == id))
            {
                TempData["Error"] = "Không thể xóa nhà cung cấp này vì đang có phiếu nhập!";
                return RedirectToAction(nameof(Index));
            }

            return View(nhaCungCap);
        }

        // POST: NhaCungCap/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhaCungCap = await _context.NhaCungCaps.FindAsync(id);
            if (nhaCungCap != null)
            {
                _context.NhaCungCaps.Remove(nhaCungCap);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa nhà cung cấp thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool NhaCungCapExists(int id)
        {
            return _context.NhaCungCaps.Any(e => e.Id == id);
        }
    }
}