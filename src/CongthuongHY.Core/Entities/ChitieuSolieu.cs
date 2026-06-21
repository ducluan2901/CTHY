using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

// Lưu số liệu báo cáo theo từng chỉ tiêu - dùng chung cho tất cả lĩnh vực
public class ChitieuSolieu
{
    public long Id { get; set; }

    public int IdBaocao { get; set; }

    public int IdChitieu { get; set; }

    public decimal? SoLieuHienTrang { get; set; }

    public decimal? SoLieuQuyHoach { get; set; }

    [MaxLength(2000)]
    public string? GhiChu { get; set; }

    public DateTime NgayCapNhat { get; set; } = DateTime.Now;

    public int? IdNguoiCapNhat { get; set; }

    // Navigation
    public BaocaoDientu? Baocao { get; set; }
    public DanhmucChitieu? Chitieu { get; set; }
    public TaikhoanNguoidung? NguoiCapNhat { get; set; }
}
