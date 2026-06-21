using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class NhatkyHethong
{
    public long Id { get; set; }

    public int IdNguoidung { get; set; }

    [Required, MaxLength(100)]
    public string HanhDong { get; set; } = string.Empty; // Them | Sua | Xoa | PheDuyet | DangNhap

    [Required, MaxLength(200)]
    public string TenBang { get; set; } = string.Empty;

    public int? IdBanGhi { get; set; }

    [MaxLength(2000)]
    public string? MoTa { get; set; }

    [MaxLength(50)]
    public string? DiaChiIp { get; set; }

    public DateTime ThoiGian { get; set; } = DateTime.Now;

    // Navigation
    public TaikhoanNguoidung? Nguoidung { get; set; }
}
