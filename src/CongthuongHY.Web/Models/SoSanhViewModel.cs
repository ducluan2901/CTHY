using CongthuongHY.Core.Entities;

namespace CongthuongHY.Web.Models;

public class SoSanhCotValues
{
    public decimal? KyCu  { get; set; }
    public decimal? KyMoi { get; set; }
    public decimal? Delta => KyMoi.HasValue || KyCu.HasValue
        ? (KyMoi ?? 0) - (KyCu ?? 0)
        : null;
    public double? PhanTram => KyCu.HasValue && KyCu.Value != 0 && Delta.HasValue
        ? (double)(Delta.Value / KyCu.Value * 100)
        : null;
}

public class SoSanhChitieuRow
{
    public int     IdChitieu  { get; set; }
    public string  MaChitieu  { get; set; } = string.Empty;
    public string  TenChitieu { get; set; } = string.Empty;
    public string? DonViTinh  { get; set; }
    public int     ThuTu      { get; set; }
    public Dictionary<string, SoSanhCotValues> CotValues { get; set; } = new();
}

public class SoSanhNhomRow
{
    public string  MaNhom    { get; set; } = string.Empty;
    public string  TenNhom   { get; set; } = string.Empty;
    public int     ThuTu     { get; set; }
    public List<BieumauCotConfig>   InputCols { get; set; } = new();
    public List<SoSanhChitieuRow>   Chitieus  { get; set; } = new();
}

public class SoSanhLinhvucRow
{
    public string MaLinhVuc  { get; set; } = string.Empty;
    public string TenLinhVuc { get; set; } = string.Empty;
    public int    ThuTu      { get; set; }
    public List<SoSanhNhomRow> Nhoms { get; set; } = new();
}

public class SoSanhViewModel
{
    public KyBaocao          KyMoi          { get; set; } = null!;
    public KyBaocao          KyCu           { get; set; } = null!;
    public List<KyBaocao>    AllKy          { get; set; } = new();
    public string            TrangThaiFilter { get; set; } = "DaDuyet";
    public List<SoSanhLinhvucRow> LinhvucGroups { get; set; } = new();

    // Top thay đổi lớn nhất (cho chart + summary)
    public List<(string TenChitieu, string MaCot, string TenCot, decimal Delta, double PhanTram)> TopThayDoi
        { get; set; } = new();
}
