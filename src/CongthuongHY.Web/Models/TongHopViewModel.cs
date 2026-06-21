using CongthuongHY.Core.Entities;

namespace CongthuongHY.Web.Models;

public class TongHopChitieuRow
{
    public int IdChitieu { get; set; }
    public string MaChitieu { get; set; } = string.Empty;
    public string TenChitieu { get; set; } = string.Empty;
    public string? DonViTinh { get; set; }
    public int ThuTu { get; set; }
    public int SoDonViCoSoLieu { get; set; }
    public decimal? TongHienTrang { get; set; }
    public decimal? TrungBinhHienTrang { get; set; }
    public decimal? TongQuyHoach { get; set; }
}

public class TongHopNhomRow
{
    public string MaNhom { get; set; } = string.Empty;
    public string TenNhom { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public List<TongHopChitieuRow> Chitieus { get; set; } = new();
}

public class TongHopLinhvucRow
{
    public string MaLinhVuc { get; set; } = string.Empty;
    public string TenLinhVuc { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public List<TongHopNhomRow> Nhoms { get; set; } = new();
}

public class TongHopViewModel
{
    public KyBaocao Ky { get; set; } = null!;
    public List<KyBaocao> AllKy { get; set; } = new();
    public string TrangThaiFilter { get; set; } = "DaDuyet";
    public int SoDaDuyet { get; set; }
    public int SoTong { get; set; }
    public List<TongHopLinhvucRow> LinhvucGroups { get; set; } = new();
    public List<CoquanDonvi> DonViChuaNop { get; set; } = new();
    public List<BaocaoDientu> DsDaDuyet { get; set; } = new();
}

// ── M24: In tổng hợp kỳ (EAV dynamic columns) ────────────────────────────────

public class InTongHopChitieuRow
{
    public int IdChitieu { get; set; }
    public string MaChitieu { get; set; } = string.Empty;
    public string TenChitieu { get; set; } = string.Empty;
    public string? DonViTinh { get; set; }
    public int ThuTu { get; set; }
    public int SoDonVi { get; set; }
    public Dictionary<string, decimal> ColSums { get; set; } = new();
}

public class InTongHopNhomRow
{
    public string MaNhom { get; set; } = string.Empty;
    public string TenNhom { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public List<BieumauCotConfig> InputCols { get; set; } = new();
    public List<InTongHopChitieuRow> Chitieus { get; set; } = new();
}

public class InTongHopLinhvucRow
{
    public string MaLinhVuc { get; set; } = string.Empty;
    public string TenLinhVuc { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public List<InTongHopNhomRow> Nhoms { get; set; } = new();
}

public class InTongHopViewModel
{
    public KyBaocao Ky { get; set; } = null!;
    public string TrangThaiFilter { get; set; } = "DaDuyet";
    public int SoDonVi { get; set; }
    public DateTime NgayIn { get; set; }
    public List<InTongHopLinhvucRow> LinhvucGroups { get; set; } = new();
}
