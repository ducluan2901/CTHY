using CongthuongHY.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongthuongHY.Infrastructure.Data;

/// <summary>
/// Seed dữ liệu danh mục theo Thông tư 34/2022/TT-BCT
/// Quy định chế độ báo cáo thống kê áp dụng đối với Sở Công Thương.
/// </summary>
public static class TT34DataSeeder
{
    // ── Lĩnh vực (7 nhóm chủ đề) ──────────────────────────────────────────
    static readonly (string Ma, string Ten, int ThuTu)[] _linhVucs =
    {
        ("SX-CN",       "Sản xuất công nghiệp",                    1),
        ("TM-DV",       "Thương mại - Dịch vụ",                    2),
        ("GRDP",        "Tổng sản phẩm địa bàn (GRDP)",            3),
        ("KHUYENCONG",  "Khuyến công",                             4),
        ("HATANG-TM",   "Hạ tầng thương mại",                      5),
        ("TMDT",        "Thương mại điện tử",                      6),
        ("CUM-CN",      "Cụm công nghiệp - Môi trường",            7),
    };

    // ── Nhóm chỉ tiêu = 13 biểu TT34 ──────────────────────────────────────
    // (MaNhom, TenNhom, ThuTu, MaLinhVuc)
    static readonly (string MaNhom, string TenNhom, int ThuTu, string MaLinhVuc)[] _nhoms =
    {
        ("01/SCT-BCT", "Chỉ số sản xuất công nghiệp",                                  1,  "SX-CN"),
        ("02/SCT-BCT", "Sản phẩm công nghiệp chủ yếu",                                 2,  "SX-CN"),
        ("03/SCT-BCT", "Tổng mức bán lẻ hàng hóa và doanh thu dịch vụ",               3,  "TM-DV"),
        ("04/SCT-BCT", "Tốc độ phát triển tổng sản phẩm trên địa bàn (GRDP)",         4,  "GRDP"),
        ("05/SCT-BCT", "Tổng sản phẩm trên địa bàn (GRDP)",                           5,  "GRDP"),
        ("06/SCT-BCT", "Kết quả thực hiện kinh phí khuyến công quốc gia",             6,  "KHUYENCONG"),
        ("07/SCT-BCT", "Kết quả thực hiện kinh phí khuyến công địa phương",           7,  "KHUYENCONG"),
        ("08/SCT-BCT", "Bình chọn sản phẩm công nghiệp nông thôn tiêu biểu",         8,  "KHUYENCONG"),
        ("09/SCT-BCT", "Phát triển cửa hàng xăng dầu",                               9,  "HATANG-TM"),
        ("10/SCT-BCT", "Phát triển chợ",                                              10, "HATANG-TM"),
        ("11/SCT-BCT", "Phát triển siêu thị, trung tâm thương mại",                  11, "HATANG-TM"),
        ("12/SCT-BCT", "Số thương nhân có giao dịch thương mại điện tử",             12, "TMDT"),
        ("13/SCT-BCT", "Tỷ lệ cụm CN có hệ thống xử lý nước thải đạt chuẩn MT",     13, "CUM-CN"),
    };

    // ── Chỉ tiêu (MaChitieu, TenChitieu, DonViTinh, ThuTu, MaNhom) ────────
    static readonly (string Ma, string Ten, string DvT, int ThuTu, string MaNhom)[] _chitieus =
    {
        // Biểu 01 – Chỉ số SXCN (Kỳ: Tháng | Hạn: 29 hàng tháng | Cục CTĐP)
        ("B01-01", "Toàn ngành công nghiệp",                                                         "%",              1, "01/SCT-BCT"),
        ("B01-02", "Khai khoáng",                                                                    "%",              2, "01/SCT-BCT"),
        ("B01-03", "Công nghiệp chế biến, chế tạo",                                                  "%",              3, "01/SCT-BCT"),
        ("B01-04", "Sản xuất và phân phối điện, khí đốt, nước nóng, hơi nước",                      "%",              4, "01/SCT-BCT"),
        ("B01-05", "Cung cấp nước, hoạt động quản lý và xử lý rác thải, nước thải",                 "%",              5, "01/SCT-BCT"),

        // Biểu 02 – SP CN chủ yếu (Kỳ: Tháng | Hạn: 29 hàng tháng | Cục CTĐP)
        ("B02-01", "Sản lượng sản phẩm công nghiệp chủ yếu (ghi theo VSIC cấp 5)",                  "Đơn vị hiện vật",1, "02/SCT-BCT"),

        // Biểu 03 – Tổng mức bán lẻ (Kỳ: Tháng | Hạn: 29 hàng tháng | Vụ TTTN)
        ("B03-01", "Tổng mức bán lẻ hàng hóa và doanh thu dịch vụ",                                 "Tỷ đồng",        1, "03/SCT-BCT"),
        ("B03-02", "Bán lẻ hàng hóa",                                                               "Tỷ đồng",        2, "03/SCT-BCT"),
        ("B03-03", "Lưu trú, ăn uống",                                                              "Tỷ đồng",        3, "03/SCT-BCT"),
        ("B03-04", "Du lịch",                                                                        "Tỷ đồng",        4, "03/SCT-BCT"),
        ("B03-05", "Dịch vụ khác",                                                                   "Tỷ đồng",        5, "03/SCT-BCT"),

        // Biểu 04 – Tốc độ GRDP (Kỳ: 3t/6t/9t | Hạn: 29/3, 29/6, 29/9 | Cục CTĐP)
        ("B04-01", "Tổng sản phẩm trên địa bàn",                                                    "%",              1, "04/SCT-BCT"),
        ("B04-02", "Nông, lâm nghiệp, thủy sản",                                                    "%",              2, "04/SCT-BCT"),
        ("B04-03", "Công nghiệp - Xây dựng",                                                        "%",              3, "04/SCT-BCT"),
        ("B04-04", "  Trong đó, Công nghiệp",                                                        "%",              4, "04/SCT-BCT"),
        ("B04-05", "Dịch vụ",                                                                        "%",              5, "04/SCT-BCT"),
        ("B04-06", "Thuế sản phẩm trừ trợ cấp sản phẩm",                                           "%",              6, "04/SCT-BCT"),

        // Biểu 05 – GRDP (Kỳ: Năm | Hạn: 29/12 | Cục CTĐP)
        ("B05-01", "Tổng sản phẩm trên địa bàn",                                                    "Tỷ đồng",        1, "05/SCT-BCT"),
        ("B05-02", "Nông, lâm nghiệp, thủy sản",                                                    "Tỷ đồng",        2, "05/SCT-BCT"),
        ("B05-03", "Công nghiệp - Xây dựng",                                                        "Tỷ đồng",        3, "05/SCT-BCT"),
        ("B05-04", "  Trong đó, Công nghiệp",                                                        "Tỷ đồng",        4, "05/SCT-BCT"),
        ("B05-05", "Dịch vụ",                                                                        "Tỷ đồng",        5, "05/SCT-BCT"),
        ("B05-06", "Thuế sản phẩm trừ trợ cấp sản phẩm",                                           "Tỷ đồng",        6, "05/SCT-BCT"),

        // Biểu 06 – Khuyến công quốc gia (Kỳ: Năm | Hạn: 29/12 | Cục CTĐP)
        ("B06-01", "Tổng cộng kinh phí khuyến công quốc gia",                                       "Triệu đồng",     1, "06/SCT-BCT"),
        ("B06-02", "KP hỗ trợ ứng dụng máy móc tiên tiến, mô hình trình diễn",                     "Triệu đồng",     2, "06/SCT-BCT"),
        ("B06-03", "KP hỗ trợ phát triển sản phẩm công nghiệp nông thôn tiêu biểu",                "Triệu đồng",     3, "06/SCT-BCT"),
        ("B06-04", "KP hỗ trợ liên doanh, liên kết; cụm liên kết ngành, cụm công nghiệp",          "Triệu đồng",     4, "06/SCT-BCT"),
        ("B06-05", "KP hỗ trợ phát triển nguồn nhân lực, tư vấn trợ giúp cơ sở CNNT",             "Triệu đồng",     5, "06/SCT-BCT"),
        ("B06-06", "KP hỗ trợ tư vấn cơ sở công nghiệp nông thôn",                                "Triệu đồng",     6, "06/SCT-BCT"),
        ("B06-07", "KP chi cho các nội dung hoạt động khác",                                        "Triệu đồng",     7, "06/SCT-BCT"),

        // Biểu 07 – Khuyến công địa phương (Kỳ: Năm | Hạn: 29/12 | Cục CTĐP)
        ("B07-01", "Tổng cộng kinh phí khuyến công địa phương",                                     "Triệu đồng",     1, "07/SCT-BCT"),
        ("B07-02", "KP hỗ trợ ứng dụng máy móc tiên tiến, mô hình trình diễn",                     "Triệu đồng",     2, "07/SCT-BCT"),
        ("B07-03", "KP hỗ trợ phát triển sản phẩm công nghiệp nông thôn tiêu biểu",                "Triệu đồng",     3, "07/SCT-BCT"),
        ("B07-04", "KP hỗ trợ liên doanh, liên kết; cụm liên kết ngành, cụm công nghiệp",          "Triệu đồng",     4, "07/SCT-BCT"),
        ("B07-05", "KP hỗ trợ phát triển nguồn nhân lực, tư vấn trợ giúp cơ sở CNNT",             "Triệu đồng",     5, "07/SCT-BCT"),
        ("B07-06", "KP hỗ trợ tư vấn cơ sở công nghiệp nông thôn",                                "Triệu đồng",     6, "07/SCT-BCT"),
        ("B07-07", "KP hỗ trợ các hoạt động tuyên truyền về chương trình khuyến công",             "Triệu đồng",     7, "07/SCT-BCT"),
        ("B07-08", "KP đầu tư trang thiết bị, phương tiện làm việc tại TT khuyến công",            "Triệu đồng",     8, "07/SCT-BCT"),
        ("B07-09", "KP kiểm tra, giám sát, tổng kết chương trình khuyến công",                     "Triệu đồng",     9, "07/SCT-BCT"),
        ("B07-10", "KP chi cho các nội dung hoạt động khác",                                        "Triệu đồng",    10, "07/SCT-BCT"),

        // Biểu 08 – SP CNNTTB (Kỳ: Năm | Hạn: 20/01 năm sau | Cục CTĐP)
        ("B08-01", "Số sản phẩm đăng ký tham gia bình chọn - Cấp huyện",                           "Sản phẩm",       1, "08/SCT-BCT"),
        ("B08-02", "Số sản phẩm đăng ký tham gia bình chọn - Cấp tỉnh",                            "Sản phẩm",       2, "08/SCT-BCT"),
        ("B08-03", "Số sản phẩm được cấp CN CNNTTB - Cấp huyện",                                   "Sản phẩm",       3, "08/SCT-BCT"),
        ("B08-04", "Số sản phẩm được cấp CN CNNTTB - Cấp tỉnh",                                    "Sản phẩm",       4, "08/SCT-BCT"),
        ("B08-05", "  Nhóm thủ công mỹ nghệ",                                                       "Sản phẩm",       5, "08/SCT-BCT"),
        ("B08-06", "  Nhóm chế biến nông, lâm, thủy sản và thực phẩm",                              "Sản phẩm",       6, "08/SCT-BCT"),
        ("B08-07", "  Nhóm phụ tùng, máy móc, thiết bị, cơ khí",                                   "Sản phẩm",       7, "08/SCT-BCT"),
        ("B08-08", "  Nhóm sản phẩm khác",                                                           "Sản phẩm",       8, "08/SCT-BCT"),

        // Biểu 09 – Cửa hàng xăng dầu (Kỳ: Năm | Hạn: 20/01 năm sau | Vụ TTTN)
        ("B09-01", "Số cửa hàng xăng dầu đang hoạt động",                                           "Cửa hàng",       1, "09/SCT-BCT"),
        ("B09-02", "  Trong đó, số cửa hàng xây dựng mới trong năm",                                "Cửa hàng",       2, "09/SCT-BCT"),
        ("B09-03", "Số cửa hàng xăng dầu ngừng hoạt động trong năm",                               "Cửa hàng",       3, "09/SCT-BCT"),

        // Biểu 10 – Phát triển chợ (Kỳ: Năm | Hạn: 15/3 năm sau | Vụ TTTN)
        ("B10-01", "Tổng số chợ",                                                                   "Chợ",            1, "10/SCT-BCT"),
        ("B10-02", "  Số chợ xây dựng mới trong năm",                                               "Chợ",            2, "10/SCT-BCT"),
        ("B10-03", "  Số chợ cải tạo, nâng cấp trong năm",                                          "Chợ",            3, "10/SCT-BCT"),
        ("B10-04", "  Số chợ ngừng hoạt động",                                                      "Chợ",            4, "10/SCT-BCT"),
        ("B10-05", "  Số chợ chuyển đổi chức năng hoạt động",                                       "Chợ",            5, "10/SCT-BCT"),
        ("B10-06", "Tổng vốn đầu tư chợ",                                                           "Tỷ đồng",        6, "10/SCT-BCT"),
        ("B10-07", "  Vốn ngân sách trung ương",                                                    "Tỷ đồng",        7, "10/SCT-BCT"),
        ("B10-08", "  Vốn ngân sách địa phương",                                                    "Tỷ đồng",        8, "10/SCT-BCT"),
        ("B10-09", "  Vốn doanh nghiệp, hợp tác xã, hộ kinh doanh",                                "Tỷ đồng",        9, "10/SCT-BCT"),
        ("B10-10", "  Vốn khác",                                                                    "Tỷ đồng",       10, "10/SCT-BCT"),

        // Biểu 11 – Siêu thị, TTTM (Kỳ: Năm | Hạn: 15/3 năm sau | Vụ TTTN)
        ("B11-01", "Tổng số siêu thị, trung tâm thương mại",                                       "Cái",            1, "11/SCT-BCT"),
        ("B11-02", "  Trong đó, Siêu thị",                                                          "Cái",            2, "11/SCT-BCT"),
        ("B11-03", "  Trung tâm thương mại",                                                        "Cái",            3, "11/SCT-BCT"),
        ("B11-04", "Số siêu thị, TTTM thành lập mới trong năm",                                    "Cái",            4, "11/SCT-BCT"),
        ("B11-05", "Số siêu thị, TTTM ngừng hoạt động trong năm",                                  "Cái",            5, "11/SCT-BCT"),
        ("B11-06", "Tổng vốn đầu tư siêu thị, trung tâm thương mại",                               "Tỷ đồng",        6, "11/SCT-BCT"),

        // Biểu 12 – Thương nhân TMĐT (Kỳ: 2 năm | Hạn: 15/3 năm chẵn | Cục TMĐT&KTS)
        ("B12-01", "Số thương nhân có giao dịch thương mại điện tử",                               "Thương nhân",    1, "12/SCT-BCT"),
        ("B12-02", "  Khu vực nhà nước",                                                            "Thương nhân",    2, "12/SCT-BCT"),
        ("B12-03", "  Khu vực ngoài nhà nước",                                                      "Thương nhân",    3, "12/SCT-BCT"),
        ("B12-04", "  Có vốn đầu tư trực tiếp nước ngoài",                                         "Thương nhân",    4, "12/SCT-BCT"),

        // Biểu 13 – Cụm CN - XLNT (Kỳ: Năm | Hạn: 15/3 năm sau | Cục CTĐP)
        ("B13-01", "Tổng số cụm công nghiệp đang hoạt động",                                       "Cụm CN",         1, "13/SCT-BCT"),
        ("B13-02", "Số CCN có hệ thống XLNT tập trung đạt tiêu chuẩn môi trường",                 "Cụm CN",         2, "13/SCT-BCT"),
        ("B13-03", "Tỷ lệ CCN đang hoạt động có HTXLNT đạt chuẩn môi trường",                     "%",              3, "13/SCT-BCT"),
    };

    // ── DanhmucBieumau (13 biểu mẫu chính thức TT34) ──────────────────────
    // (MaBieumau, TenBieumau, MaLinhVuc, MoTa)
    static readonly (string Ma, string Ten, string MaLinhVuc, string MoTa)[] _bieumaus =
    {
        ("01/SCT-BCT", "Báo cáo chỉ số sản xuất công nghiệp",
            "SX-CN",      "Kỳ: Tháng | Hạn: Ngày 29 hàng tháng | Nhận: Cục Công Thương địa phương"),
        ("02/SCT-BCT", "Báo cáo sản phẩm công nghiệp chủ yếu",
            "SX-CN",      "Kỳ: Tháng | Hạn: Ngày 29 hàng tháng | Nhận: Cục Công Thương địa phương"),
        ("03/SCT-BCT", "Tổng mức bán lẻ hàng hóa và doanh thu dịch vụ",
            "TM-DV",      "Kỳ: Tháng | Hạn: Ngày 29 hàng tháng | Nhận: Vụ Thị trường trong nước"),
        ("04/SCT-BCT", "Báo cáo tốc độ phát triển tổng sản phẩm trên địa bàn (GRDP)",
            "GRDP",       "Kỳ: 3t/6t/9t | Hạn: Ngày 29 tháng 3, 6, 9 | Nhận: Cục Công Thương địa phương"),
        ("05/SCT-BCT", "Báo cáo tổng sản phẩm trên địa bàn (GRDP)",
            "GRDP",       "Kỳ: Năm | Hạn: Ngày 29 tháng 12 | Nhận: Cục Công Thương địa phương"),
        ("06/SCT-BCT", "Báo cáo kết quả thực hiện kinh phí khuyến công quốc gia",
            "KHUYENCONG", "Kỳ: Năm | Hạn: Ngày 29 tháng 12 | Nhận: Cục Công Thương địa phương"),
        ("07/SCT-BCT", "Báo cáo kết quả thực hiện kinh phí khuyến công địa phương",
            "KHUYENCONG", "Kỳ: Năm | Hạn: Ngày 29 tháng 12 | Nhận: Cục Công Thương địa phương"),
        ("08/SCT-BCT", "Báo cáo kết quả bình chọn sản phẩm công nghiệp nông thôn tiêu biểu",
            "KHUYENCONG", "Kỳ: Năm | Hạn: Ngày 20 tháng 01 năm sau | Nhận: Cục Công Thương địa phương"),
        ("09/SCT-BCT", "Báo cáo công tác phát triển cửa hàng xăng dầu",
            "HATANG-TM",  "Kỳ: Năm | Hạn: Ngày 20 tháng 01 năm sau | Nhận: Vụ Thị trường trong nước"),
        ("10/SCT-BCT", "Báo cáo công tác phát triển chợ",
            "HATANG-TM",  "Kỳ: Năm | Hạn: Ngày 15 tháng 3 năm sau | Nhận: Vụ Thị trường trong nước"),
        ("11/SCT-BCT", "Báo cáo công tác phát triển siêu thị, trung tâm thương mại",
            "HATANG-TM",  "Kỳ: Năm | Hạn: Ngày 15 tháng 3 năm sau | Nhận: Vụ Thị trường trong nước"),
        ("12/SCT-BCT", "Báo cáo số thương nhân có giao dịch thương mại điện tử",
            "TMDT",       "Kỳ: 2 năm | Hạn: Ngày 15 tháng 3 năm chẵn (0,2,4,6,8) | Nhận: Cục TMĐT và Kinh tế số"),
        ("13/SCT-BCT", "Tỷ lệ cụm CN đang hoạt động có HTXLNT đạt chuẩn môi trường",
            "CUM-CN",     "Kỳ: Năm | Hạn: Ngày 15 tháng 3 năm sau | Nhận: Cục Công Thương địa phương"),
    };

    // ── Cấu hình cột cho từng biểu mẫu (MaNhom, MaCot, TenCot, ThuTu, IsCalc, Formula) ──
    static readonly (string MaNhom, string MaCot, string TenCot, int ThuTu, bool IsCalc, string? Formula)[] _cotConfigs =
    {
        // Biểu 01 – Chỉ số SXCN: 3 cột nhập
        ("01/SCT-BCT","cot1","Tháng BC/tháng trước (%)",        1,false,null),
        ("01/SCT-BCT","cot2","Tháng BC/cùng kỳ năm trước (%)", 2,false,null),
        ("01/SCT-BCT","cot3","Lũy kế/cùng kỳ năm trước (%)",   3,false,null),

        // Biểu 02 – Sản phẩm CN: 5 nhập + 3 tính
        ("02/SCT-BCT","cot1","TH tháng trước",              1,false,null),
        ("02/SCT-BCT","cot2","Ước tháng BC",                2,false,null),
        ("02/SCT-BCT","cot3","Cộng dồn từ đầu năm",         3,false,null),
        ("02/SCT-BCT","cot4","TH tháng cùng kỳ năm trước",  4,false,null),
        ("02/SCT-BCT","cot5","Cộng dồn cùng kỳ năm trước",  5,false,null),
        ("02/SCT-BCT","cot6","Tháng BC/tháng trước (%)",    6,true,"cot2/cot1*100"),
        ("02/SCT-BCT","cot7","Tháng BC/cùng kỳ (%)",        7,true,"cot2/cot4*100"),
        ("02/SCT-BCT","cot8","Lũy kế/cùng kỳ (%)",          8,true,"cot3/cot5*100"),

        // Biểu 03 – Tổng mức bán lẻ: cùng cấu trúc biểu 02
        ("03/SCT-BCT","cot1","TH tháng trước",              1,false,null),
        ("03/SCT-BCT","cot2","Ước tháng BC",                2,false,null),
        ("03/SCT-BCT","cot3","Cộng dồn từ đầu năm",         3,false,null),
        ("03/SCT-BCT","cot4","TH tháng cùng kỳ năm trước",  4,false,null),
        ("03/SCT-BCT","cot5","Cộng dồn cùng kỳ năm trước",  5,false,null),
        ("03/SCT-BCT","cot6","Tháng BC/tháng trước (%)",    6,true,"cot2/cot1*100"),
        ("03/SCT-BCT","cot7","Tháng BC/cùng kỳ (%)",        7,true,"cot2/cot4*100"),
        ("03/SCT-BCT","cot8","Lũy kế/cùng kỳ (%)",          8,true,"cot3/cot5*100"),

        // Biểu 04 – Tốc độ GRDP: 2 cột nhập
        ("04/SCT-BCT","cot1","Tốc độ phát triển cùng kỳ (%)",          1,false,null),
        ("04/SCT-BCT","cot2","Tốc độ phát triển kỳ BC/cùng kỳ (%)",   2,false,null),

        // Biểu 05 – GRDP giá trị: 6 cột nhập
        ("05/SCT-BCT","cot1","TH năm trước (giá SS, tỷ đ)",  1,false,null),
        ("05/SCT-BCT","cot2","Ước TH (giá SS, tỷ đ)",        2,false,null),
        ("05/SCT-BCT","cot3","Tốc độ phát triển (%)",        3,false,null),
        ("05/SCT-BCT","cot4","TH năm trước (giá HH, tỷ đ)", 4,false,null),
        ("05/SCT-BCT","cot5","Ước TH (giá HH, tỷ đ)",       5,false,null),
        ("05/SCT-BCT","cot6","Cơ cấu trong GRDP (%)",        6,false,null),

        // Biểu 06 – KC Quốc gia: 4 nhập + 3 tính
        ("06/SCT-BCT","cot1","TH năm trước (tr.đ)",          1,false,null),
        ("06/SCT-BCT","cot2","KH năm BC (tr.đ)",             2,false,null),
        ("06/SCT-BCT","cot3","Ước TH năm BC (tr.đ)",         3,false,null),
        ("06/SCT-BCT","cot4","KH năm sau (tr.đ)",            4,false,null),
        ("06/SCT-BCT","cot5","Ước TH/TH năm trước (%)",      5,true,"cot3/cot1*100"),
        ("06/SCT-BCT","cot6","Ước TH/KH năm BC (%)",         6,true,"cot3/cot2*100"),
        ("06/SCT-BCT","cot7","KH sau/ước TH (%)",            7,true,"cot4/cot3*100"),

        // Biểu 07 – KC Địa phương: cùng cấu trúc biểu 06
        ("07/SCT-BCT","cot1","TH năm trước (tr.đ)",          1,false,null),
        ("07/SCT-BCT","cot2","KH năm BC (tr.đ)",             2,false,null),
        ("07/SCT-BCT","cot3","Ước TH năm BC (tr.đ)",         3,false,null),
        ("07/SCT-BCT","cot4","KH năm sau (tr.đ)",            4,false,null),
        ("07/SCT-BCT","cot5","Ước TH/TH năm trước (%)",      5,true,"cot3/cot1*100"),
        ("07/SCT-BCT","cot6","Ước TH/KH năm BC (%)",         6,true,"cot3/cot2*100"),
        ("07/SCT-BCT","cot7","KH sau/ước TH (%)",            7,true,"cot4/cot3*100"),

        // Biểu 08 – SP CNNTTB: 2 nhập + 1 tính
        ("08/SCT-BCT","cot1","TH năm trước",                 1,false,null),
        ("08/SCT-BCT","cot2","Ước TH năm BC",                2,false,null),
        ("08/SCT-BCT","cot3","Ước TH/TH năm trước (%)",      3,true,"cot2/cot1*100"),

        // Biểu 09 – Cửa hàng xăng dầu: 2 nhập + 1 tính
        ("09/SCT-BCT","cot1","TH năm trước",                 1,false,null),
        ("09/SCT-BCT","cot2","Ước TH năm BC",                2,false,null),
        ("09/SCT-BCT","cot3","So với năm trước (%)",         3,true,"cot2/cot1*100"),

        // Biểu 10 – Phát triển chợ: 6 cột nhập
        ("10/SCT-BCT","cot1","Tổng số",          1,false,null),
        ("10/SCT-BCT","cot2","Hạng 1",           2,false,null),
        ("10/SCT-BCT","cot3","Hạng 2",           3,false,null),
        ("10/SCT-BCT","cot4","Hạng 3",           4,false,null),
        ("10/SCT-BCT","cot5","Trong quy hoạch",  5,false,null),
        ("10/SCT-BCT","cot6","Chợ đầu mối",      6,false,null),

        // Biểu 11 – Siêu thị, TTTM: 11 cột nhập
        ("11/SCT-BCT","cot1", "Tổng số",           1,false,null),
        ("11/SCT-BCT","cot2", "ST - Tổng số",      2,false,null),
        ("11/SCT-BCT","cot3", "ST - Nhà nước",     3,false,null),
        ("11/SCT-BCT","cot4", "ST - Ngoài NN",     4,false,null),
        ("11/SCT-BCT","cot5", "ST - FDI",          5,false,null),
        ("11/SCT-BCT","cot6", "ST - Tổng hợp",     6,false,null),
        ("11/SCT-BCT","cot7", "ST - Chuyên doanh", 7,false,null),
        ("11/SCT-BCT","cot8", "TTTM - Tổng số",    8,false,null),
        ("11/SCT-BCT","cot9", "TTTM - Nhà nước",   9,false,null),
        ("11/SCT-BCT","cot10","TTTM - Ngoài NN",  10,false,null),
        ("11/SCT-BCT","cot11","TTTM - FDI",       11,false,null),

        // Biểu 12 – Thương nhân TMĐT: 8 cột nhập
        ("12/SCT-BCT","cot1","Năm trước - Tổng số",    1,false,null),
        ("12/SCT-BCT","cot2","Năm trước - Nhà nước",   2,false,null),
        ("12/SCT-BCT","cot3","Năm trước - Ngoài NN",   3,false,null),
        ("12/SCT-BCT","cot4","Năm trước - FDI",        4,false,null),
        ("12/SCT-BCT","cot5","Năm BC - Tổng số",       5,false,null),
        ("12/SCT-BCT","cot6","Năm BC - Nhà nước",      6,false,null),
        ("12/SCT-BCT","cot7","Năm BC - Ngoài NN",      7,false,null),
        ("12/SCT-BCT","cot8","Năm BC - FDI",           8,false,null),

        // Biểu 13 – Cụm CN: 2 nhập + 1 tính
        ("13/SCT-BCT","cot1","Tổng số cụm CN đang HĐ",           1,false,null),
        ("13/SCT-BCT","cot2","Số có HTXLNT đạt chuẩn MT",        2,false,null),
        ("13/SCT-BCT","cot3","Tỷ lệ (%)",                        3,true,"cot2/cot1*100"),
    };

    // ── Entry point ─────────────────────────────────────────────────────────
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        var lvMap  = await SeedLinhVucAsync(db);
        var nhomMap = await SeedNhomAsync(db, lvMap);
        await SeedChitieuAsync(db, lvMap, nhomMap);
        await SeedBieumauAsync(db, lvMap);
        await SeedBieumauCotAsync(db, nhomMap);
    }

    static async Task<Dictionary<string, int>> SeedLinhVucAsync(ApplicationDbContext db)
    {
        var existing = await db.LinhvucThongkes
            .ToDictionaryAsync(x => x.MaLinhVuc, x => x.Id);

        foreach (var (ma, ten, thuTu) in _linhVucs)
        {
            if (!existing.ContainsKey(ma))
            {
                var lv = new LinhvucThongke { MaLinhVuc = ma, TenLinhVuc = ten, ThuTu = thuTu, IsActive = true };
                db.LinhvucThongkes.Add(lv);
                await db.SaveChangesAsync();
                existing[ma] = lv.Id;
            }
        }
        return existing;
    }

    static async Task<Dictionary<string, int>> SeedNhomAsync(
        ApplicationDbContext db, Dictionary<string, int> lvMap)
    {
        var existing = await db.NhomchtieuThongkes
            .ToDictionaryAsync(x => x.MaNhom, x => x.Id);

        foreach (var (maNhom, tenNhom, thuTu, maLinhVuc) in _nhoms)
        {
            if (!existing.ContainsKey(maNhom) && lvMap.TryGetValue(maLinhVuc, out var idLv))
            {
                var nhom = new NhomchtieuThongke
                {
                    MaNhom = maNhom, TenNhom = tenNhom, ThuTu = thuTu,
                    IdLinhVuc = idLv, IsActive = true
                };
                db.NhomchtieuThongkes.Add(nhom);
                await db.SaveChangesAsync();
                existing[maNhom] = nhom.Id;
            }
        }
        return existing;
    }

    static async Task SeedChitieuAsync(
        ApplicationDbContext db,
        Dictionary<string, int> lvMap,
        Dictionary<string, int> nhomMap)
    {
        var existingList = await db.DanhmucChitieus.Select(x => x.MaChitieu).ToListAsync();
        var existing = existingList.ToHashSet();

        // Xây dựng mapping maNhom -> maLinhVuc
        var nhomToLv = _nhoms.ToDictionary(n => n.MaNhom, n => n.MaLinhVuc);

        foreach (var (ma, ten, dvt, thuTu, maNhom) in _chitieus)
        {
            if (existing.Contains(ma)) continue;
            if (!nhomMap.TryGetValue(maNhom, out var idNhom)) continue;
            if (!nhomToLv.TryGetValue(maNhom, out var maLv)) continue;
            if (!lvMap.TryGetValue(maLv, out var idLv)) continue;

            db.DanhmucChitieus.Add(new DanhmucChitieu
            {
                MaChitieu     = ma,
                TenChitieu    = ten,
                DonViTinh     = dvt,
                ThuTu         = thuTu,
                IdNhomChitieu = idNhom,
                IdLinhVuc     = idLv,
                LoaiDuLieu    = "So",
                IsActive      = true
            });
        }
        await db.SaveChangesAsync();
    }

    static async Task SeedBieumauAsync(ApplicationDbContext db, Dictionary<string, int> lvMap)
    {
        var existingList2 = await db.DanhmucBieumaus.Select(x => x.MaBieumau).ToListAsync();
        var existing = existingList2.ToHashSet();

        foreach (var (ma, ten, maLv, moTa) in _bieumaus)
        {
            if (existing.Contains(ma)) continue;
            if (!lvMap.TryGetValue(maLv, out var idLv)) continue;

            db.DanhmucBieumaus.Add(new DanhmucBieumau
            {
                MaBieumau  = ma,
                TenBieumau = ten,
                IdLinhVuc  = idLv,
                LoaiBieumau = "SoLieu",
                MoTa       = moTa,
                IsActive   = true
            });
        }
        await db.SaveChangesAsync();
    }

    static async Task SeedBieumauCotAsync(ApplicationDbContext db, Dictionary<string, int> nhomMap)
    {
        // Only seed if no configs exist at all (idempotent)
        if (await db.BieumauCotConfigs.AnyAsync()) return;

        foreach (var (maNhom, maCot, tenCot, thuTu, isCalc, formula) in _cotConfigs)
        {
            if (!nhomMap.TryGetValue(maNhom, out var idNhom)) continue;
            db.BieumauCotConfigs.Add(new BieumauCotConfig
            {
                IdNhomChitieu = idNhom,
                MaCot         = maCot,
                TenCot        = tenCot,
                ThuTu         = thuTu,
                IsCalculated  = isCalc,
                Formula       = formula
            });
        }
        await db.SaveChangesAsync();
    }
}
