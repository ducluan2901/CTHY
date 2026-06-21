using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class NhomchtieuThongke
{
    public int Id { get; set; }

    public int IdLinhVuc { get; set; }

    [Required, MaxLength(50)]
    public string MaNhom { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string TenNhom { get; set; } = string.Empty;

    public int ThuTu { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Navigation
    public LinhvucThongke? LinhVuc { get; set; }
    public ICollection<DanhmucChitieu> DanhmucChitieus { get; set; } = new List<DanhmucChitieu>();
}
