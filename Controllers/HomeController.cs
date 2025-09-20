using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Chỉ lấy những thông tin CẦN THIẾT nhất
            var dashboardInfo = new
            {
                TongVatTu = await _context.VatTus.CountAsync(),
                TongPhieuNhap = await _context.PhieuNhaps.CountAsync(),
                TongPhieuXuat = await _context.PhieuXuats.CountAsync(),
                TongGiaTriTonKho = await _context.VatTus.SumAsync(v => v.SoLuongTon * v.GiaVon),

                // Vật tư sắp hết hàng (dưới 5 cái)
                VatTuSapHetHang = await _context.VatTus
                    .Where(v => v.SoLuongTon < 5 && v.SoLuongTon > 0)
                    .OrderBy(v => v.SoLuongTon)
                    .Take(5)
                    .Select(v => new { v.TenVatTu, v.SoLuongTon })
                    .ToListAsync(),

                // Phiếu nhập mới nhất
                PhieuNhapMoiNhat = await _context.PhieuNhaps
                    .OrderByDescending(p => p.NgayNhap)
                    .Take(3)
                    .Select(p => new { p.SoPhieu, p.NgayNhap, p.TongTien })
                    .ToListAsync()
            };

            ViewBag.TongVatTu = dashboardInfo.TongVatTu;
            ViewBag.TongPhieuNhap = dashboardInfo.TongPhieuNhap;
            ViewBag.TongPhieuXuat = dashboardInfo.TongPhieuXuat;
            ViewBag.TongGiaTriTonKho = dashboardInfo.TongGiaTriTonKho;
            ViewBag.VatTuSapHetHang = dashboardInfo.VatTuSapHetHang;
            ViewBag.PhieuNhapMoiNhat = dashboardInfo.PhieuNhapMoiNhat;

            return View();
        }
    }
}