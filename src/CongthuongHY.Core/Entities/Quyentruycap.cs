using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class Quyentruycap
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string TenQuyen { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string MaQuyen { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MoTa { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<NguoidungQuyen> NguoidungQuyens { get; set; } = new List<NguoidungQuyen>();
}
