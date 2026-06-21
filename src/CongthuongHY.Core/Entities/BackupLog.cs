using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class BackupLog
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string LoaiBackup { get; set; } = "Full"; // Full | Incremental | Differential

    public DateTime ThoiGianBatDau { get; set; }

    public DateTime? ThoiGianKetThuc { get; set; }

    [Required, MaxLength(50)]
    public string KetQua { get; set; } = "DangChay"; // DangChay | ThanhCong | ThatBai

    [MaxLength(500)]
    public string? DuongDanFile { get; set; }

    public long? KichThuocBytes { get; set; }

    [MaxLength(1000)]
    public string? GhiChu { get; set; }
}
