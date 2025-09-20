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
    public class VatTuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VatTuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: VatTu
        public async Task<IActionResult> Index()
        {
            var vatTus = await _context.VatTus
                .Include(v => v.NhomVatTu)
                .Include(v => v.DonViTinh)
                .OrderBy(v => v.TenVatTu)
                .ToListAsync();

            return View(vatTus);
        }

        // GET: VatTu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus
                .Include(v => v.NhomVatTu)
                .Include(v => v.DonViTinh)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vatTu == null)
            {
                return NotFound();
            }

            return View(vatTu);
        }

        // GET: VatTu/Create
        public IActionResult Create()
        {
            try
            {
                // Kiểm tra xem có dữ liệu cho dropdown không
                if (!_context.DonViTinhs.Any())
                {
                    TempData["Error"] = "Chưa có dữ liệu đơn vị tính. Vui lòng thêm đơn vị tính trước.";
                    return RedirectToAction("Index");
                }

                if (!_context.NhomVatTus.Any())
                {
                    TempData["Error"] = "Chưa có dữ liệu nhóm vật tư. Vui lòng thêm nhóm vật tư trước.";
                    return RedirectToAction("Index");
                }

                ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi");
                ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom");
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // POST: VatTu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VatTu vatTu)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Kiểm tra mã vật tư trùng
                    if (await _context.VatTus.AnyAsync(v => v.MaVatTu == vatTu.MaVatTu))
                    {
                        ModelState.AddModelError("MaVatTu", "Mã vật tư đã tồn tại");
                        ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
                        ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
                        return View(vatTu);
                    }

                    _context.Add(vatTu);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Thêm vật tư thành công!";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
                ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
                return View(vatTu);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi thêm vật tư: {ex.Message}";
                ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
                ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
                return View(vatTu);
            }
        }

        // GET: VatTu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus.FindAsync(id);
            if (vatTu == null)
            {
                return NotFound();
            }

            ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
            ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
            return View(vatTu);
        }

        // POST: VatTu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VatTu vatTu)
        {
            if (id != vatTu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra mã vật tư trùng (trừ vật tư hiện tại)
                    if (await _context.VatTus.AnyAsync(v => v.MaVatTu == vatTu.MaVatTu && v.Id != id))
                    {
                        ModelState.AddModelError("MaVatTu", "Mã vật tư đã tồn tại");
                        ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
                        ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
                        return View(vatTu);
                    }

                    _context.Update(vatTu);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật vật tư thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VatTuExists(vatTu.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["DonViTinhId"] = new SelectList(_context.DonViTinhs, "Id", "TenDonVi", vatTu.DonViTinhId);
            ViewData["NhomVatTuId"] = new SelectList(_context.NhomVatTus, "Id", "TenNhom", vatTu.NhomVatTuId);
            return View(vatTu);
        }

        // GET: VatTu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vatTu = await _context.VatTus
                .Include(v => v.NhomVatTu)
                .Include(v => v.DonViTinh)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vatTu == null)
            {
                return NotFound();
            }

            return View(vatTu);
        }

        // POST: VatTu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var vatTu = await _context.VatTus.FindAsync(id);
                if (vatTu == null)
                {
                    return NotFound();
                }

                _context.VatTus.Remove(vatTu);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa vật tư thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi xóa vật tư: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool VatTuExists(int id)
        {
            return _context.VatTus.Any(e => e.Id == id);
        }
    }
}