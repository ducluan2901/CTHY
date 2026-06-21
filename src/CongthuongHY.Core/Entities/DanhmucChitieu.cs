using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

// Danh mục chỉ tiêu theo Thông tư 33/2022/TT-BCT
public class DanhmucChitieu
{
    public int Id { get; set; }

    public int IdLinhVuc { get; set; }

    public int IdNhomChitieu { get; set; }

    [Required, MaxLength(50)]
    public string MaChitieu { get; set; } = string.Empty;

    [Required]
    public string TenChitieu { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? DonViTinh { get; set; }

    [MaxLength(50)]
    public string LoaiDuLieu { get; set; } = "So"; // So | NgayThang | VanBan

    public int ThuTu { get; set; } = 0;

    [MaxLength(1000)]
    public string? GhiChu { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public LinhvucThongke? LinhVuc { get; set; }
    public NhomchtieuThongke? NhomChitieu { get; set; }
}
