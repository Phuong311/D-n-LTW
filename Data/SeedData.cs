using Microsoft.EntityFrameworkCore;
using QuanLyVatTu.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVatTu.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Kiểm tra nếu đã có dữ liệu thì không seed lại
            if (await context.DonViTinhs.AnyAsync())
                return;

            await SeedDonViTinh(context);
            await SeedNhomVatTu(context);
            await SeedNhaCungCap(context);
            await SeedVatTu(context);
        }

        private static async Task SeedDonViTinh(ApplicationDbContext context)
        {
            var donViTinhList = new[]
            {
                new DonViTinh { TenDonVi = "Cái", MoTa = "Đơn vị tính theo cái" },
                new DonViTinh { TenDonVi = "Kg", MoTa = "Đơn vị tính theo kilogram" },
                new DonViTinh { TenDonVi = "Mét", MoTa = "Đơn vị tính theo mét" },
                new DonViTinh { TenDonVi = "Thùng", MoTa = "Đơn vị tính theo thùng" }
            };

            await context.DonViTinhs.AddRangeAsync(donViTinhList);
            await context.SaveChangesAsync();
        }

        private static async Task SeedNhomVatTu(ApplicationDbContext context)
        {
            var nhomVatTuList = new[]
            {
                new NhomVatTu { MaNhom = "VTXD", TenNhom = "Vật tư xây dựng", MoTa = "Các loại vật tư dùng trong xây dựng" },
                new NhomVatTu { MaNhom = "VTD", TenNhom = "Vật tư điện", MoTa = "Các loại vật tư ngành điện" },
                new NhomVatTu { MaNhom = "VTN", TenNhom = "Vật tư nước", MoTa = "Các loại vật tư ngành nước" }
            };

            await context.NhomVatTus.AddRangeAsync(nhomVatTuList);
            await context.SaveChangesAsync();
        }

        private static async Task SeedNhaCungCap(ApplicationDbContext context)
        {
            var nhaCungCapList = new[]
            {
                new NhaCungCap { MaNCC = "NCC01", TenNCC = "Công ty Vật tư Xây dựng Miền Nam", DiaChi = "123 Nguyễn Văn Linh, Q.7, TP.HCM", DienThoai = "02838210123", Email = "info@vattumiennam.com" },
                new NhaCungCap { MaNCC = "NCC02", TenNCC = "Công ty Thiết bị Đông Á", DiaChi = "45 Lê Lợi, Q.1, TP.HCM", DienThoai = "02838245678", Email = "contact@thietbidonga.com" }
            };

            await context.NhaCungCaps.AddRangeAsync(nhaCungCapList);
            await context.SaveChangesAsync();
        }

        private static async Task SeedVatTu(ApplicationDbContext context)
        {
            var vatTuList = new[]
            {
                new VatTu { MaVatTu = "VT001", TenVatTu = "Ốc vít inox 4mm", NhomVatTuId = 1, DonViTinhId = 1, SoLuongTon = 1250, GiaVon = 850, MoTa = "Ốc vít inox chống gỉ, đường kính 4mm" },
                new VatTu { MaVatTu = "VT002", TenVatTu = "Tôn lợp mái", NhomVatTuId = 1, DonViTinhId = 3, SoLuongTon = 42, GiaVon = 850000, MoTa = "Tôn lợp mái dày 0.4mm, màu đỏ" },
                new VatTu { MaVatTu = "VT003", TenVatTu = "Bóng đèn LED 9W", NhomVatTuId = 2, DonViTinhId = 1, SoLuongTon = 120, GiaVon = 45000, MoTa = "Bóng đèn LED tiết kiệm điện, ánh sáng trắng" }
            };

            await context.VatTus.AddRangeAsync(vatTuList);
            await context.SaveChangesAsync();
        }
    }
}