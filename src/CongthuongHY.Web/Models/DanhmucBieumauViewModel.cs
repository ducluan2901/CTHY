using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class DanhmucBieumauFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã biểu mẫu không được để trống")]
    [MaxLength(50)]
    [Display(Name = "Mã biểu mẫu")]
    public string MaBieumau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên biểu mẫu không được để trống")]
    [MaxLength(500)]
    [Display(Name = "Tên biểu mẫu")]
    public string TenBieumau { get; set; } = string.Empty;

    [Display(Name = "Loại biểu mẫu")]
    public string LoaiBieumau { get; set; } = "SoLieu";

    [Display(Name = "Lĩnh vực")]
    public int? IdLinhVuc { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Hoạt động")]
    public bool IsActive { get; set; } = true;
}
