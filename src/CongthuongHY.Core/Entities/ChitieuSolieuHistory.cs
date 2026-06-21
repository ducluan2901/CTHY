namespace CongthuongHY.Core.Entities;

public class ChitieuSolieuHistory
{
    public long Id { get; set; }
    public int IdBaocao { get; set; }
    public int IdChitieu { get; set; }
    public string MaCot { get; set; } = string.Empty;
    public decimal? GiaTriCu { get; set; }
    public decimal? GiaTriMoi { get; set; }
    public int? IdNguoiSua { get; set; }
    public DateTime NgaySua { get; set; } = DateTime.Now;
    public string HanhDong { get; set; } = "Luu"; // Luu | Gui
    public int LanGui { get; set; } = 1;

    // Navigation
    public BaocaoDientu? Baocao { get; set; }
    public DanhmucChitieu? Chitieu { get; set; }
    public TaikhoanNguoidung? NguoiSua { get; set; }
}
