using System.ComponentModel.DataAnnotations;
using CongthuongHY.Core.Entities;

namespace CongthuongHY.Web.Models;

public class ProfileViewModel
{
    // Hiển thị (read-only)
    public string TenDangNhap { get; set; } = string.Empty;
    public string TenDonvi { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public DateTime NgayTao { get; set; }
    public DateTime? NgayDangNhapCuoi { get; set; }
    public List<string> VaiTros { get; set; } = new();
    public List<NhatkyHethong> HoatDongGanDay { get; set; } = new();

    // Có thể chỉnh sửa
    [Required(ErrorMessage = "Họ tên không được trống.")]
    [MaxLength(200)]
    public string HoTen { get; set; } = string.Empty;

    [MaxLength(200), EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? SoDienThoai { get; set; }
}
