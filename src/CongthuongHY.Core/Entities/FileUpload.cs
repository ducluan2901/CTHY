using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class FileUpload
{
    public int Id { get; set; }

    [Required, MaxLength(500)]
    public string TenGoc { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string TenLuuTru { get; set; } = string.Empty; // UUID-based, ngoài webroot

    [Required, MaxLength(500)]
    public string DuongDan { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string KieuFile { get; set; } = string.Empty; // MIME type

    [Required, MaxLength(10)]
    public string PhanMoRong { get; set; } = string.Empty;

    public long KichThuoc { get; set; }

    public int? IdNguoiUpload { get; set; }

    public DateTime NgayUpload { get; set; } = DateTime.Now;

    // Navigation
    public TaikhoanNguoidung? NguoiUpload { get; set; }
}
