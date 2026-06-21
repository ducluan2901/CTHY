using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class TaikhoanNguoidung
{
    public int Id { get; set; }

    public int IdDonvi { get; set; }

    [Required, MaxLength(100)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required]
    public string MatKhau { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string HoTen { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? SoDienThoai { get; set; }

    [Required, MaxLength(50)]
    public string TrangThai { get; set; } = "HoatDong"; // HoatDong | Khoa | ChoKichHoat

    public bool BuocDoiMatKhau { get; set; } = false;

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime? NgayDangNhapCuoi { get; set; }

    // Navigation
    public CoquanDonvi? Donvi { get; set; }
    public ICollection<NguoidungQuyen> NguoidungQuyens { get; set; } = new List<NguoidungQuyen>();
    public ICollection<NhatkyHethong> NhatKys { get; set; } = new List<NhatkyHethong>();
    public ICollection<TaikhoanLinhVucPhanQuyen> LinhVucPhanQuyens { get; set; } = new List<TaikhoanLinhVucPhanQuyen>();
}
