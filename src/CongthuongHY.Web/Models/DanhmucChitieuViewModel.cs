using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class DanhmucChitieuFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn lĩnh vực")]
    [Display(Name = "Lĩnh vực")]
    public int IdLinhVuc { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhóm chỉ tiêu")]
    [Display(Name = "Nhóm chỉ tiêu")]
    public int IdNhomChitieu { get; set; }

    [Required(ErrorMessage = "Mã chỉ tiêu không được để trống")]
    [MaxLength(50)]
    [Display(Name = "Mã chỉ tiêu")]
    public string MaChitieu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên chỉ tiêu không được để trống")]
    [Display(Name = "Tên chỉ tiêu")]
    public string TenChitieu { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Đơn vị tính")]
    public string? DonViTinh { get; set; }

    [Display(Name = "Loại dữ liệu")]
    public string LoaiDuLieu { get; set; } = "So";

    [Display(Name = "Thứ tự")]
    public int ThuTu { get; set; } = 0;

    [MaxLength(1000)]
    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    [Display(Name = "Hoạt động")]
    public bool IsActive { get; set; } = true;
}
