namespace CongthuongHY.Core.Entities;

// Bảng liên kết N-N giữa TaikhoanNguoidung và Quyentruycap
public class NguoidungQuyen
{
    public int IdNguoidung { get; set; }
    public int IdQuyen { get; set; }

    public DateTime NgayGan { get; set; } = DateTime.Now;

    // Navigation
    public TaikhoanNguoidung? Nguoidung { get; set; }
    public Quyentruycap? Quyen { get; set; }
}
