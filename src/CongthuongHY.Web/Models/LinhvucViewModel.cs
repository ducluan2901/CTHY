using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class LinhvucFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã lĩnh vực không được để trống.")]
    [MaxLength(50), Display(Name = "Mã lĩnh vực")]
    public string MaLinhVuc { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên lĩnh vực không được để trống.")]
    [MaxLength(200), Display(Name = "Tên lĩnh vực")]
    public string TenLinhVuc { get; set; } = string.Empty;

    [Display(Name = "Thứ tự hiển thị")]
    [Range(0, 9999)]
    public int ThuTu { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;
}
