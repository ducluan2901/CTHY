using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class CoquanDonvi
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string MaDonvi { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string TenDonvi { get; set; } = string.Empty;

    public int? IdParent { get; set; }

    [Required, MaxLength(50)]
    public string CapDonvi { get; set; } = "Xa"; // Tinh | Xa

    [MaxLength(500)]
    public string? DiaChi { get; set; }

    [MaxLength(20)]
    public string? DienThoai { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.Now;

    // Navigation
    public CoquanDonvi? Parent { get; set; }
    public ICollection<CoquanDonvi> Children { get; set; } = new List<CoquanDonvi>();
    public ICollection<TaikhoanNguoidung> TaiKhoans { get; set; } = new List<TaikhoanNguoidung>();
}
