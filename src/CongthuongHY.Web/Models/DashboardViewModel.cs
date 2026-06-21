using CongthuongHY.Core.Entities;

namespace CongthuongHY.Web.Models;

public class DashboardViewModel
{
    // Tổng quan hệ thống
    public int SoDonViHoatDong { get; set; }
    public int SoTaiKhoan { get; set; }

    // Kỳ báo cáo đang mở
    public KyBaocao? KyDangMo { get; set; }

    // Thống kê báo cáo trong kỳ đang mở
    public int SoDaDuyet { get; set; }
    public int SoChoDuyet { get; set; }
    public int SoDangXuLy { get; set; }    // DaGui + TiepNhan + KiemTra
    public int SoTraLai { get; set; }
    public int SoChuaNop { get; set; }
    public int TongDonViCanNop => SoDaDuyet + SoChoDuyet + SoDangXuLy + SoTraLai + SoChuaNop;

    // Hồ sơ vi phạm
    public int TongVipham { get; set; }
    public int SoViphamDangXuLy { get; set; }
    public decimal TongTienPhat { get; set; }

    // Dashboard nâng cao
    public List<BaocaoDientu>   BaocaosCanXuLy  { get; set; } = new();
    public List<NhatkyHethong>  NhatkyGanDay    { get; set; } = new();
    public List<CoquanDonvi>    DonViChuaNopList { get; set; } = new();

    public int NgayConLaiHanNop => KyDangMo != null
        ? (int)Math.Round((KyDangMo.HanNopBaocao - DateTime.Now).TotalDays)
        : -1;
}
