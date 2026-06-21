using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Core.Entities;

public class LinhvucThongke
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string MaLinhVuc { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string TenLinhVuc { get; set; } = string.Empty;

    public int ThuTu { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<NhomchtieuThongke> NhomChitieus { get; set; } = new List<NhomchtieuThongke>();
    public ICollection<DanhmucChitieu> DanhmucChitieus { get; set; } = new List<DanhmucChitieu>();
}
