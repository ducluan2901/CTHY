using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class DanhmucBieumau
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string MaBieumau { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string TenBieumau { get; set; } = string.Empty;

    [MaxLength(50)]
    public string LoaiBieumau { get; set; } = "SoLieu"; // SoLieu | VanBan

    public int? IdLinhVuc { get; set; }

    [MaxLength(1000)]
    public string? MoTa { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public LinhvucThongke? LinhVuc { get; set; }
    public ICollection<BieumauVanban> BieumauVanbans { get; set; } = new List<BieumauVanban>();
}
