using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class BaocaoDientu
{
    public int Id { get; set; }

    public int IdDonvi { get; set; }

    public int IdKyBaocao { get; set; }

    [Required, MaxLength(50)]
    public string TrangThai { get; set; } = "DuThao";
    // DuThao | DaGui | TiepNhan | KiemTra | ChoDuyet | DaDuyet | YeuCauLaiLai

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime? NgayGui { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public int? IdNguoiGui { get; set; }

    public int? IdNguoiDuyet { get; set; }

    [MaxLength(2000)]
    public string? LyDoTraLai { get; set; }

    public int LanGui { get; set; } = 1;

    // Navigation
    public CoquanDonvi? Donvi { get; set; }
    public KyBaocao? KyBaocao { get; set; }
    public TaikhoanNguoidung? NguoiGui { get; set; }
    public TaikhoanNguoidung? NguoiDuyet { get; set; }
    public ICollection<ChitieuSolieu> ChitieuSolieus { get; set; } = new List<ChitieuSolieu>();
}
