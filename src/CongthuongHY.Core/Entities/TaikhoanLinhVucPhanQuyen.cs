namespace CongthuongHY.Core.Entities;

public class TaikhoanLinhVucPhanQuyen
{
    public int IdTaikhoan { get; set; }
    public int IdLinhVuc { get; set; }
    public TaikhoanNguoidung? Taikhoan { get; set; }
    public LinhvucThongke? LinhVuc { get; set; }
}
