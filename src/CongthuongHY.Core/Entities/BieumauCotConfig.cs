namespace CongthuongHY.Core.Entities;

public class BieumauCotConfig
{
    public int Id { get; set; }
    public int IdNhomChitieu { get; set; }
    public string MaCot { get; set; } = string.Empty;
    public string TenCot { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public bool IsCalculated { get; set; }
    public string? Formula { get; set; }

    public NhomchtieuThongke? NhomChitieu { get; set; }
}
