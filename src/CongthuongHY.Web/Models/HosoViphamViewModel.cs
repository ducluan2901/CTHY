using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class HosoViphamFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại vi phạm.")]
    [Display(Name = "Loại vi phạm")]
    public string LoaiVipham { get; set; } = "HangHoa";

    [Required(ErrorMessage = "Tên đơn vị vi phạm không được để trống.")]
    [MaxLength(500), Display(Name = "Đơn vị / cá nhân vi phạm")]
    public string TenDonViViPham { get; set; } = string.Empty;

    [MaxLength(1000), Display(Name = "Địa chỉ")]
    public string? DiaChi { get; set; }

    [Required(ErrorMessage = "Nội dung vi phạm không được để trống.")]
    [Display(Name = "Nội dung vi phạm")]
    public string NoiDungVipham { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ngày kiểm tra không được để trống.")]
    [Display(Name = "Ngày kiểm tra")]
    [DataType(DataType.Date)]
    public DateTime NgayKiemTra { get; set; } = DateTime.Today;

    [MaxLength(500), Display(Name = "Hình thức xử lý")]
    public string? HinhThucXuLy { get; set; }

    [Display(Name = "Số tiền phạt (đồng)")]
    [Range(0, 999_999_999_999)]
    public decimal? SoTienPhat { get; set; }

    [Required]
    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "DangXuLy";
}
