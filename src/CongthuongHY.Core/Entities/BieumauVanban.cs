using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class BieumauVanban
{
    public int Id { get; set; }

    public int IdBieumau { get; set; }

    [Required, MaxLength(500)]
    public string TenFile { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string DuongDanFile { get; set; } = string.Empty;

    public DateTime NgayHieuLuc { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public DanhmucBieumau? Bieumau { get; set; }
}
