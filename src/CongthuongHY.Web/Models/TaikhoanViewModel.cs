using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class TaikhoanIndexViewModel
{
    public List<TaikhoanRowViewModel> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public int? IdDonvi { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}

public class TaikhoanRowViewModel
{
    public int Id { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? SoDienThoai { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string TenDonvi { get; set; } = string.Empty;
    public DateTime? NgayDangNhapCuoi { get; set; }
    public List<string> Quyens { get; set; } = new();
}

public class TaikhoanCreateViewModel
{
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [MaxLength(100)]
    [RegularExpression(@"^[a-zA-Z0-9_\.]+$", ErrorMessage = "Chỉ dùng chữ cái, số, dấu _ hoặc .")]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống")]
    [MaxLength(200)]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn đơn vị")]
    [Display(Name = "Đơn vị")]
    public int IdDonvi { get; set; }

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
    [Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
    [Compare("MatKhau", ErrorMessage = "Xác nhận mật khẩu không khớp")]
    [Display(Name = "Xác nhận mật khẩu")]
    public string XacNhanMatKhau { get; set; } = string.Empty;

    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [MaxLength(20)]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    [Display(Name = "Vai trò")]
    public List<int> QuyenIds { get; set; } = new();

    [Display(Name = "Bắt buộc đổi mật khẩu lần đầu đăng nhập")]
    public bool BuocDoiMatKhau { get; set; } = true;
}

public class TaikhoanEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [MaxLength(100)]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống")]
    [MaxLength(200)]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn đơn vị")]
    [Display(Name = "Đơn vị")]
    public int IdDonvi { get; set; }

    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [MaxLength(20)]
    [Display(Name = "Số điện thoại")]
    public string? SoDienThoai { get; set; }

    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "HoatDong";

    [Display(Name = "Vai trò")]
    public List<int> QuyenIds { get; set; } = new();

    // Đổi mật khẩu (tùy chọn khi edit)
    [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
    [Display(Name = "Mật khẩu mới (để trống nếu không đổi)")]
    public string? MatKhauMoi { get; set; }

    [Compare("MatKhauMoi", ErrorMessage = "Xác nhận mật khẩu không khớp")]
    [Display(Name = "Xác nhận mật khẩu mới")]
    public string? XacNhanMatKhauMoi { get; set; }
}
