namespace CongthuongHY.Core.Entities;

public class ChitieuSolieuCot
{
    public long Id { get; set; }
    public int IdBaocao { get; set; }
    public int IdChitieu { get; set; }
    public string MaCot { get; set; } = string.Empty;
    public decimal? GiaTri { get; set; }
    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    public int? IdNguoiCapNhat { get; set; }

    public BaocaoDientu? Baocao { get; set; }
    public DanhmucChitieu? Chitieu { get; set; }
    public TaikhoanNguoidung? NguoiCapNhat { get; set; }
}
