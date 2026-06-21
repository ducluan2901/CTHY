using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class NhomchtieuFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn lĩnh vực")]
    [Display(Name = "Lĩnh vực")]
    public int IdLinhVuc { get; set; }

    [Required(ErrorMessage = "Mã nhóm không được để trống")]
    [MaxLength(50)]
    [Display(Name = "Mã nhóm")]
    public string MaNhom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên nhóm không được để trống")]
    [MaxLength(500)]
    [Display(Name = "Tên nhóm chỉ tiêu")]
    public string TenNhom { get; set; } = string.Empty;

    [Display(Name = "Thứ tự hiển thị")]
    public int ThuTu { get; set; } = 0;

    [Display(Name = "Hoạt động")]
    public bool IsActive { get; set; } = true;
}
