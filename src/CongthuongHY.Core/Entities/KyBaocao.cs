using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class KyBaocao
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string TenKy { get; set; } = string.Empty; // VD: "Tháng 6/2026", "Quý II/2026"

    [Required, MaxLength(20)]
    public string LoaiKy { get; set; } = "Thang"; // Thang | Quy | Nam

    public DateTime TuNgay { get; set; }

    public DateTime DenNgay { get; set; }

    public DateTime HanNopBaocao { get; set; }

    [Required, MaxLength(50)]
    public string TrangThai { get; set; } = "Mo"; // Mo | DangThuThap | DaDong

    public int? IdNguoiTao { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    // Navigation
    public TaikhoanNguoidung? NguoiTao { get; set; }
    public ICollection<BaocaoDientu> BaocaoDietus { get; set; } = new List<BaocaoDientu>();
}
