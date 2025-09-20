using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class PhieuNhapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PhieuNhapController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PhieuNhap
        public async Task<IActionResult> Index()
        {
            var phieuNhaps = await _context.PhieuNhaps
                .Include(p => p.NhaCungCap)
                .Include(p => p.ChiTietPhieuNhaps) // THÊM LIÊN KẾT
                .OrderByDescending(p => p.NgayNhap)
                .ToListAsync();

            return View(phieuNhaps);
        }

        // GET: PhieuNhap/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var phieuNhap = await _context.PhieuNhaps
                .Include(p => p.NhaCungCap)
                .Include(p => p.ChiTietPhieuNhaps) // LIÊN KẾT CHI TIẾT
                    .ThenInclude(ct => ct.VatTu)   // LIÊN KẾT VẬT TƯ
                .FirstOrDefaultAsync(m => m.Id == id);

            if (phieuNhap == null) return NotFound();

            return View(phieuNhap);
        }

        // GET: PhieuNhap/Create
        public IActionResult Create()
        {
            ViewData["NhaCungCapId"] = new SelectList(_context.NhaCungCaps, "Id", "TenNCC");
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu"); // THÊM DROPDOWN VẬT TƯ
            return View();
        }

        // POST: PhieuNhap/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuNhap = await _context.PhieuNhaps
                .Include(p => p.NhaCungCap)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (phieuNhap == null)
            {
                return NotFound();
            }

            return View(phieuNhap);
        }

        // POST: PhieuNhap/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var phieuNhap = await _context.PhieuNhaps.FindAsync(id);
                if (phieuNhap != null)
                {
                    _context.PhieuNhaps.Remove(phieuNhap);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "Không thể xóa: " + ex.Message);
                return RedirectToAction(nameof(Delete), new { id = id });
            }
        }

        // GET: PhieuNhap/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phieuNhap = await _context.PhieuNhaps.FindAsync(id);
            if (phieuNhap == null)
            {
                return NotFound();
            }

            ViewBag.NhaCungCapId = new SelectList(_context.NhaCungCaps, "Id", "TenNCC", phieuNhap.NhaCungCapId);
            return View(phieuNhap);
        }

        // POST: PhieuNhap/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SoPhieu,NgayNhap,NhaCungCapId,TongTien,GhiChu")] PhieuNhap phieuNhap)
        {
            if (id != phieuNhap.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phieuNhap);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhieuNhapExists(phieuNhap.Id))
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
            ViewBag.NhaCungCapId = new SelectList(_context.NhaCungCaps, "Id", "TenNCC", phieuNhap.NhaCungCapId);
            return View(phieuNhap);
        }

        private bool PhieuNhapExists(int id)
        {
            return _context.PhieuNhaps.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Create(PhieuNhap phieuNhap, int[] vatTuIds, int[] soLuongs, decimal[] donGias)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra số phiếu trùng
                if (await _context.PhieuNhaps.AnyAsync(p => p.SoPhieu == phieuNhap.SoPhieu))
                {
                    ModelState.AddModelError("SoPhieu", "Số phiếu đã tồn tại");
                    ViewData["NhaCungCapId"] = new SelectList(_context.NhaCungCaps, "Id", "TenNCC", phieuNhap.NhaCungCapId);
                    ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
                    return View(phieuNhap);
                }

                // Tính tổng tiền
                phieuNhap.TongTien = 0;
                for (int i = 0; i < vatTuIds.Length; i++)
                {
                    phieuNhap.TongTien += soLuongs[i] * donGias[i];
                }

                _context.Add(phieuNhap);
                await _context.SaveChangesAsync();

                // Thêm chi tiết phiếu nhập
                for (int i = 0; i < vatTuIds.Length; i++)
                {
                    var chiTiet = new ChiTietPhieuNhap
                    {
                        PhieuNhapId = phieuNhap.Id,
                        VatTuId = vatTuIds[i],
                        SoLuong = soLuongs[i],
                        DonGia = donGias[i],
                        ThanhTien = soLuongs[i] * donGias[i]
                    };
                    _context.Add(chiTiet);

                    // Cập nhật số lượng tồn kho
                    var vatTu = await _context.VatTus.FindAsync(vatTuIds[i]);
                    if (vatTu != null)
                    {
                        vatTu.SoLuongTon += soLuongs[i];
                        _context.Update(vatTu);
                    }
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm phiếu nhập thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["NhaCungCapId"] = new SelectList(_context.NhaCungCaps, "Id", "TenNCC", phieuNhap.NhaCungCapId);
            ViewData["VatTuId"] = new SelectList(_context.VatTus, "Id", "TenVatTu");
            return View(phieuNhap);
        }

        // Các action khác giữ nguyên...
    }
}