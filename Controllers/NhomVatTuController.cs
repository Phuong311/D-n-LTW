// File: Controllers/NhomVatTuController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class NhomVatTuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NhomVatTuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: NhomVatTu
        public async Task<IActionResult> Index()
        {
            return View(await _context.NhomVatTus.OrderBy(n => n.TenNhom).ToListAsync());
        }

        // GET: NhomVatTu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var nhomVatTu = await _context.NhomVatTus
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nhomVatTu == null) return NotFound();

            return View(nhomVatTu);
        }

        // GET: NhomVatTu/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NhomVatTu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhomVatTu nhomVatTu)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra mã nhóm trùng
                if (await _context.NhomVatTus.AnyAsync(n => n.MaNhom == nhomVatTu.MaNhom))
                {
                    ModelState.AddModelError("MaNhom", "Mã nhóm đã tồn tại");
                    return View(nhomVatTu);
                }

                _context.Add(nhomVatTu);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm nhóm vật tư thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(nhomVatTu);
        }

        // GET: NhomVatTu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nhomVatTu = await _context.NhomVatTus.FindAsync(id);
            if (nhomVatTu == null) return NotFound();

            return View(nhomVatTu);
        }

        // POST: NhomVatTu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhomVatTu nhomVatTu)
        {
            if (id != nhomVatTu.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra mã nhóm trùng (trừ nhóm hiện tại)
                    if (await _context.NhomVatTus.AnyAsync(n => n.MaNhom == nhomVatTu.MaNhom && n.Id != id))
                    {
                        ModelState.AddModelError("MaNhom", "Mã nhóm đã tồn tại");
                        return View(nhomVatTu);
                    }

                    _context.Update(nhomVatTu);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật nhóm vật tư thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NhomVatTuExists(nhomVatTu.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nhomVatTu);
        }

        // GET: NhomVatTu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var nhomVatTu = await _context.NhomVatTus
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nhomVatTu == null) return NotFound();

            // Kiểm tra ràng buộc dữ liệu
            if (await _context.VatTus.AnyAsync(v => v.NhomVatTuId == id))
            {
                TempData["Error"] = "Không thể xóa nhóm vật tư này vì đang có vật tư thuộc nhóm!";
                return RedirectToAction(nameof(Index));
            }

            return View(nhomVatTu);
        }

        // POST: NhomVatTu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhomVatTu = await _context.NhomVatTus.FindAsync(id);
            if (nhomVatTu != null)
            {
                _context.NhomVatTus.Remove(nhomVatTu);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa nhóm vật tư thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool NhomVatTuExists(int id)
        {
            return _context.NhomVatTus.Any(e => e.Id == id);
        }
    }
}