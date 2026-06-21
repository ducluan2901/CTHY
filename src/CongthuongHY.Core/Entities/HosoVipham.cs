using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongthuongHY.Core.Entities;

public class HosoVipham
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string LoaiVipham { get; set; } = "HangHoa"; // HangHoa | ATTP

    [Required, MaxLength(500)]
    public string TenDonViViPham { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? DiaChi { get; set; }

    [Required]
    public string NoiDungVipham { get; set; } = string.Empty;

    public DateTime NgayKiemTra { get; set; }

    [MaxLength(500)]
    public string? HinhThucXuLy { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal? SoTienPhat { get; set; }

    [MaxLength(50)]
    public string TrangThai { get; set; } = "DangXuLy"; // DangXuLy | DaXuLy | DinhChi

    public int? IdDonViQuanLy { get; set; }

    public int? IdNguoiTao { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    // Navigation
    public CoquanDonvi? DonViQuanLy { get; set; }
    public TaikhoanNguoidung? NguoiTao { get; set; }
}
