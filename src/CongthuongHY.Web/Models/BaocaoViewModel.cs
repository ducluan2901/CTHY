using System.ComponentModel.DataAnnotations;

namespace CongthuongHY.Web.Models;

public class CotConfigViewModel
{
    public string MaCot { get; set; } = string.Empty;
    public string TenCot { get; set; } = string.Empty;
    public int ThuTu { get; set; }
    public bool IsCalculated { get; set; }
    public string? Formula { get; set; }
}

public class ChitieuNhapRow
{
    public int IdChitieu { get; set; }
    public string MaChitieu { get; set; } = string.Empty;
    public string TenChitieu { get; set; } = string.Empty;
    public string? DonViTinh { get; set; }
    public string LoaiDuLieu { get; set; } = "So";

    // Values per column: MaCot → GiaTri
    public Dictionary<string, decimal?> SolieuCots { get; set; } = new();
}

public class NhomNhapGroup
{
    public int IdNhom { get; set; }
    public string MaNhom { get; set; } = string.Empty;
    public string TenNhom { get; set; } = string.Empty;
    public List<CotConfigViewModel> CotConfigs { get; set; } = new();
    public List<ChitieuNhapRow> Chitieus { get; set; } = new();
}

public class LinhvucNhapGroup
{
    public int IdLinhVuc { get; set; }
    public string MaLinhVuc { get; set; } = string.Empty;
    public string TenLinhVuc { get; set; } = string.Empty;
    public List<NhomNhapGroup> Nhoms { get; set; } = new();
}

public class NhapBaocaoViewModel
{
    public int IdBaocao { get; set; }
    public string TenDonvi { get; set; } = string.Empty;
    public string TenKy { get; set; } = string.Empty;
    public DateTime HanNop { get; set; }
    public string TrangThai { get; set; } = "DuThao";
    public string? LyDoTraLai { get; set; }
    public int LanGui { get; set; } = 1;
    public List<LinhvucNhapGroup> LinhvucGroups { get; set; } = new();
}

public class BaocaoIndexViewModel
{
    public int Id { get; set; }
    public string TenDonvi { get; set; } = string.Empty;
    public string TenKy { get; set; } = string.Empty;
    public string LoaiKy { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public DateTime? NgayGui { get; set; }
    public DateTime? NgayDuyet { get; set; }
    public DateTime HanNop { get; set; }
    public int LanGui { get; set; }
    public string? LyDoTraLai { get; set; }
    public string? TenNguoiGui { get; set; }
    public string? TenNguoiDuyet { get; set; }
}
