using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class CoquanDonviViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã đơn vị không được để trống")]
    [MaxLength(50)]
    [Display(Name = "Mã đơn vị")]
    public string MaDonvi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên đơn vị không được để trống")]
    [MaxLength(500)]
    [Display(Name = "Tên đơn vị")]
    public string TenDonvi { get; set; } = string.Empty;

    [Display(Name = "Đơn vị cha")]
    public int? IdParent { get; set; }

    [Required(ErrorMessage = "Cấp đơn vị không được để trống")]
    [Display(Name = "Cấp đơn vị")]
    public string CapDonvi { get; set; } = "Xa";

    [Display(Name = "Địa chỉ")]
    [MaxLength(500)]
    public string? DiaChi { get; set; }

    [Display(Name = "Điện thoại")]
    [MaxLength(20)]
    public string? DienThoai { get; set; }

    [Display(Name = "Email")]
    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string? Email { get; set; }

    [Display(Name = "Trạng thái")]
    public bool IsActive { get; set; } = true;

    // For display
    public string? TenParent { get; set; }
    public int SoTaiKhoan { get; set; }
    public List<CoquanDonviViewModel> Children { get; set; } = new();
}
