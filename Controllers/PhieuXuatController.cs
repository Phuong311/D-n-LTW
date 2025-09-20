using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class PhieuXuatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PhieuXuatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PhieuXuat
        public async Task<IActionResult> Index()
        {
            var phieuXuats = await _context.PhieuXuats
                .Include(p => p.ChiTietPhieuXuats) // THÊM LIÊN KẾT
                .OrderByDescending(p => p.NgayXuat)
                .ToListAsync();

            return View(phieuXuats);
        }

        // GET: PhieuXuat/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var phieuXuat = await _context.PhieuXuats
                .Include(p => p.ChiTietPhieuXuats) // LIÊN KẾT CHI TIẾT
                    .ThenInclude(ct => ct.VatTu)   // LIÊN KẾT VẬT TƯ
                .FirstOrDefaultAsync(m => m.Id == id);

            if (phieuXuat == null) return NotFound();

            return View(phieuXuat);
        }

        // GET: PhieuXuat/Create
        public IActionResult Create()
        {
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View();
        }

        // POST: PhieuXuat/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhieuXuat phieuXuat, int[] vatTuIds, int[] soLuongs, decimal[] donGias)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra số phiếu trùng
                if (await _context.PhieuXuats.AnyAsync(p => p.SoPhieu == phieuXuat.SoPhieu))
                {
                    ModelState.AddModelError("SoPhieu", "Số phiếu đã tồn tại");
                    ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
                    return View(phieuXuat);
                }

                // Kiểm tra số lượng tồn kho trước khi xuất
                for (int i = 0; i < vatTuIds.Length; i++)
                {
                    var vatTu = await _context.VatTus.FindAsync(vatTuIds[i]);
                    if (vatTu != null && vatTu.SoLuongTon < soLuongs[i])
                    {
                        ModelState.AddModelError("", $"Vật tư {vatTu.TenVatTu} không đủ số lượng tồn kho");
                        ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
                        return View(phieuXuat);
                    }
                }

                // Tính tổng tiền
                phieuXuat.TongTien = 0;
                for (int i = 0; i < vatTuIds.Length; i++)
                {
                    phieuXuat.TongTien += soLuongs[i] * donGias[i];
                }

                _context.Add(phieuXuat);
                await _context.SaveChangesAsync();

                // Thêm chi tiết phiếu xuất
                for (int i = 0; i < vatTuIds.Length; i++)
                {
                    var chiTiet = new ChiTietPhieuXuat
                    {
                        PhieuXuatId = phieuXuat.Id,
                        VatTuId = vatTuIds[i],
                        SoLuong = soLuongs[i],
                        DonGia = donGias[i],
                        ThanhTien = soLuongs[i] * donGias[i]
                    };
                    _context.Add(chiTiet);

                    // Cập nhật số lượng tồn kho (TRỪ đi)
                    var vatTu = await _context.VatTus.FindAsync(vatTuIds[i]);
                    if (vatTu != null)
                    {
                        vatTu.SoLuongTon -= soLuongs[i];
                        _context.Update(vatTu);
                    }
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm phiếu xuất thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View(phieuXuat);
        }

        // GET: PhieuXuat/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var phieuXuat = await _context.PhieuXuats.FindAsync(id);
            if (phieuXuat == null) return NotFound();

            return View(phieuXuat);
        }

        // POST: PhieuXuat/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PhieuXuat phieuXuat)
        {
            if (id != phieuXuat.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra số phiếu trùng (trừ phiếu hiện tại)
                    if (await _context.PhieuXuats.AnyAsync(p => p.SoPhieu == phieuXuat.SoPhieu && p.Id != id))
                    {
                        ModelState.AddModelError("SoPhieu", "Số phiếu đã tồn tại");
                        return View(phieuXuat);
                    }

                    _context.Update(phieuXuat);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật phiếu xuất thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhieuXuatExists(phieuXuat.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(phieuXuat);
        }

        // GET: PhieuXuat/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuXuat = await _context.PhieuXuats
                .FirstOrDefaultAsync(m => m.Id == id);

            if (phieuXuat == null)
            {
                return NotFound();
            }

            return View(phieuXuat);
        }

        // POST: PhieuXuat/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken] // ĐẢM BẢO CÓ ATTRIBUTE NÀY
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var phieuXuat = await _context.PhieuXuats.FindAsync(id);
                if (phieuXuat != null)
                {
                    // Kiểm tra ràng buộc khóa ngoại trước khi xóa
                    var hasChiTiet = await _context.ChiTietPhieuXuats
                        .AnyAsync(ct => ct.PhieuXuatId == id);

                    if (hasChiTiet)
                    {
                        TempData["ErrorMessage"] = "Không thể xóa phiếu xuất vì có chi tiết phiếu xuất liên quan!";
                        return RedirectToAction(nameof(Delete), new { id = id });
                    }

                    _context.PhieuXuats.Remove(phieuXuat);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Xóa phiếu xuất thành công!";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi ràng buộc database
                TempData["ErrorMessage"] = "Không thể xóa phiếu xuất do có dữ liệu liên quan!";
                return RedirectToAction(nameof(Delete), new { id = id });
            }
            catch (Exception ex)
            {
                // Xử lý lỗi khác
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi xóa: " + ex.Message;
                return RedirectToAction(nameof(Delete), new { id = id });
            }
        }
        private bool PhieuXuatExists(int id)
        {
            return _context.PhieuXuats.Any(e => e.Id == id);
        }
    }
}
