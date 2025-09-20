using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Data;
using QuanLyVatTu.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Controllers
{
    public class BaoCaoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BaoCaoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BaoCao/NhapXuatTon
        public async Task<IActionResult> NhapXuatTon(DateTime? fromDate, DateTime? toDate)
        {
            fromDate ??= DateTime.Today.AddMonths(-1);
            toDate ??= DateTime.Today;
            var toDateEnd = toDate.Value.AddDays(1).AddSeconds(-1);

            var vatTus = await _context.VatTus
                .Include(v => v.NhomVatTu)
                .Include(v => v.DonViTinh)
                .Include(v => v.ChiTietPhieuNhaps!)
                    .ThenInclude(ct => ct.PhieuNhap)
                .Include(v => v.ChiTietPhieuXuats!)
                    .ThenInclude(ct => ct.PhieuXuat)
                .OrderBy(v => v.TenVatTu)
                .ToListAsync();

            var nhapXuatTonList = new List<object>();
            decimal tongTonDau = 0, tongNhap = 0, tongXuat = 0, tongTonCuoi = 0;

            foreach (var vatTu in vatTus)
            {
                var tongNhapItem = vatTu.ChiTietPhieuNhaps?
                    .Where(ct => ct.PhieuNhap != null &&
                                ct.PhieuNhap.NgayNhap >= fromDate &&
                                ct.PhieuNhap.NgayNhap <= toDateEnd)
                    .Sum(ct => ct.SoLuong) ?? 0;

                var tongXuatItem = vatTu.ChiTietPhieuXuats?
                    .Where(ct => ct.PhieuXuat != null &&
                                ct.PhieuXuat.NgayXuat >= fromDate &&
                                ct.PhieuXuat.NgayXuat <= toDateEnd)
                    .Sum(ct => ct.SoLuong) ?? 0;

                var tonDauItem = vatTu.SoLuongTon + tongXuatItem - tongNhapItem;
                var tonCuoiItem = vatTu.SoLuongTon;

                // Tính tổng
                tongTonDau += tonDauItem;
                tongNhap += tongNhapItem;
                tongXuat += tongXuatItem;
                tongTonCuoi += tonCuoiItem;

                nhapXuatTonList.Add(new
                {
                    VatTu = vatTu,
                    TongNhap = tongNhapItem,
                    TongXuat = tongXuatItem,
                    TonDau = tonDauItem,
                    TonCuoi = tonCuoiItem
                });
            }

            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TongTonDau = tongTonDau;
            ViewBag.TongNhap = tongNhap;
            ViewBag.TongXuat = tongXuat;
            ViewBag.TongTonCuoi = tongTonCuoi;

            return View(nhapXuatTonList);
        }
    }
}