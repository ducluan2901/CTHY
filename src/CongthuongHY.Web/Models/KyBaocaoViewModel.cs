using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class KyBaocaoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên kỳ không được để trống")]
    [MaxLength(200)]
    [Display(Name = "Tên kỳ báo cáo")]
    public string TenKy { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Loại kỳ")]
    public string LoaiKy { get; set; } = "Thang";

    [Required]
    [Display(Name = "Từ ngày")]
    [DataType(DataType.Date)]
    public DateTime TuNgay { get; set; } = DateTime.Today.AddDays(-DateTime.Today.Day + 1);

    [Required]
    [Display(Name = "Đến ngày")]
    [DataType(DataType.Date)]
    public DateTime DenNgay { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Hạn nộp báo cáo")]
    [DataType(DataType.Date)]
    public DateTime HanNopBaocao { get; set; } = DateTime.Today.AddDays(15);

    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "Mo";
}
