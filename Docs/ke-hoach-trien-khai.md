# KẾ HOẠCH TRIỂN KHAI DỰ ÁN
## Nâng cấp Cơ sở dữ liệu ngành Công thương tỉnh Hưng Yên

**Phiên bản:** 1.0 | **Ngày lập:** 18/06/2026  
**Căn cứ:** Mô tả kỹ thuật BC ngành CT, TT 33/2022/TT-BCT, TT 34/2022/TT-BCT, QĐ 292/QĐ-BKHCN

---

## I. TỔNG QUAN DỰ ÁN

| Thông tin | Nội dung |
|---|---|
| Tên dự án | Nâng cấp CSDL ngành Công thương tỉnh Hưng Yên |
| Phạm vi | Toàn tỉnh Hưng Yên mới (sáp nhập Hưng Yên + Thái Bình) |
| Mô hình chính quyền | 2 cấp: Tỉnh/TP – Xã/Phường |
| Thời gian thực hiện | Năm 2026 (không phân kỳ) |
| Kiến trúc | SOA, 3-Tier, Web-based |
| Công nghệ | .NET Framework 4.8/4.8.1, SQL Server 2022, Windows Server 2022 |
| An toàn thông tin | Cấp độ 3 (NĐ 85/2016, TT 12/2022/TT-BTTTT) |

---

## II. CẤU TRÚC HẠNG MỤC CÔNG VIỆC (WBS)

### HẠNG MỤC 1 – KHỞI ĐỘNG DỰ ÁN & KHẢO SÁT

#### 1.1. Thành lập Ban quản lý dự án
- Bổ nhiệm Quản lý dự án (≥5 năm KN, có chứng chỉ QL dự án CNTT)
- Phân công đội ngũ triển khai:
  - 1 Kiến trúc sư hệ thống (Senior System Architect)
  - 1 Phân tích nghiệp vụ (IT Business Analyst)
  - 1 DBA (Database Administrator)
  - 5 Lập trình viên Backend/Frontend (≥3 năm KN .NET)
  - 1 QA/QC (≥1 năm KN, chứng chỉ ATTT)
  - 1 Cán bộ đào tạo (chứng chỉ sư phạm tin học)
  - 1 Cán bộ triển khai
- Ký kết hợp đồng, bàn giao tài liệu từ UBND/Sở

#### 1.2. Khảo sát hiện trạng hệ thống 2021
- Rà soát toàn bộ cấu trúc CSDL cũ (nền tảng ASP.NET Core 3.1, SQL Server 2019)
- Đánh giá đối soát bộ chỉ tiêu cũ (TT 40/2016, TT 41/2016) so với bộ chỉ tiêu mới (TT 33/2022, TT 34/2022)
- Lập **Bản đồ ánh xạ dữ liệu (Data Mapping)**: chỉ tiêu giữ nguyên / sửa đổi / loại bỏ / bổ sung mới
- Đánh giá lỗ hổng bảo mật module quản lý file hiện tại
- Rà soát quy trình nghiệp vụ hiện hành của từng phòng chuyên môn

#### 1.3. Thiết kế chi tiết kiến trúc mới
- Vẽ sơ đồ kiến trúc SOA 3 tầng
- Thiết kế mô hình phân vùng bảo mật (Public Zone / Private Zone)
- Xác định danh sách API tích hợp với trục LGSP
- Lập tài liệu phân tích thiết kế hệ thống (SDD)

**Sản phẩm đầu ra:**
- [ ] Biên bản khảo sát hiện trạng
- [ ] Bản đồ ánh xạ dữ liệu (Data Mapping Document)
- [ ] Tài liệu SDD (System Design Document)
- [ ] Tài liệu đặc tả API tích hợp LGSP

---

### HẠNG MỤC 2 – HẠ TẦNG KỸ THUẬT

#### 2.1. Chuẩn bị máy chủ
| Thiết bị | CPU | RAM | Storage | Ghi chú |
|---|---|---|---|---|
| Máy chủ ứng dụng (App Server) | 16 Core | 32 GB | 512 GB SSD | Hỗ trợ Load Balancing |
| Máy chủ CSDL (DB Server) | 16 Core | 24 GB | 1 TB SSD/NVMe | Cơ chế Backup/Restore định kỳ |

#### 2.2. Hạ tầng mạng & bảo mật
- Đường truyền: tối thiểu 300 Mbps, 1 IP tĩnh, sẵn sàng IPv6
- Firewall: Cấu hình kiểm soát lưu lượng Public Zone ↔ Private Zone
- IPS (Intrusion Prevention System): Giám sát, ngăn chặn xâm nhập
- Router VPN: Kết nối bảo mật cho quản trị từ xa
- SSL/TLS: Mã hóa toàn bộ đường truyền Internet
- Phòng máy chủ: chống cháy nổ, kiểm soát nhiệt độ/độ ẩm

#### 2.3. Cài đặt nền tảng phần mềm
- Windows Server 2022
- IIS 10+
- .NET Framework 4.8.1
- Microsoft SQL Server 2022 (Enterprise)
- Cấu hình SSL/TLS Certificate

**Sản phẩm đầu ra:**
- [ ] Hệ thống máy chủ vận hành ổn định
- [ ] Biên bản nghiệm thu hạ tầng kỹ thuật
- [ ] Tài liệu cấu hình bảo mật (Security Configuration Document)

---

### HẠNG MỤC 3 – THIẾT KẾ & NÂNG CẤP CƠ SỞ DỮ LIỆU

#### 3.1. Chuyển đổi CSDL (3 bước)

**Bước 1 – Sao lưu & đối soát:**
- Backup toàn bộ CSDL hệ thống 2021
- Đối soát từng chỉ tiêu cũ với chỉ tiêu mới theo TT 33/2022

**Bước 2 – Làm sạch & loại bỏ:**
- Gỡ bỏ các bảng/module liên quan đến chỉ tiêu đã bị loại bỏ
- Làm sạch dữ liệu cũ, xử lý null/orphan records

**Bước 3 – Thiết kế & xây dựng mới:**
- Thiết kế lại cấu trúc bảng cho các chỉ tiêu sửa đổi
- Xây dựng mới cấu trúc CSDL cho chỉ tiêu bổ sung

#### 3.2. Thiết kế ERD và các nhóm bảng chính

**Nhóm 1 – Quản trị & Hệ thống:**
```
CoquanDonvi       (ID, MaDonvi, TenDonvi, ID_Parent[FK self], CapDonvi)
TaikhoanNguoidung (ID, ID_Donvi[FK], TenDangNhap, MatKhau_hash, HoTen, Email, TrangThai)
Quyentruycap      (ID, TenQuyen, MaQuyen)
Nguoidung_Quyen   (ID_Nguoidung[FK], ID_Quyen[FK])  -- bảng liên kết N-N
NhatkyHethong     (ID, ID_Nguoidung[FK], HanhDong, ThoiGian, ID_BanGhiTacDong)
Files             (ID, TenFile, DuongDan, NguoiUpload[FK], NgayUpload)
```

**Nhóm 2 – Danh mục & Chỉ tiêu (theo TT 33/2022):**
```
LinhVucThongke         (ID, TenLinhVuc)  -- Công nghiệp, Năng lượng, Thương mại, XNK
NhomChitieuThongke     (ID, TenNhom, ID_LinhVuc[FK])
DanhmucChitieu         (ID, MaChitieu[UNIQUE], TenChitieu, ID_LinhVuc[FK], ID_NhomChitieu[FK],
                         DonViTinh, LoaiDuLieu, IsActive, GhiChu)
DanhmucBieumau         (ID, TenBieumau, MaBieumau, LoaiBieumau)
BieumauVanban          (ID, ID_Bieumau[FK], NoiDung, NgayHieuLuc)
```

**Nhóm 3 – Quy trình báo cáo (theo TT 34/2022):**
```
KyBaocao               (ID, TenKy, LoaiKy[Tháng/Quý/Năm], TuNgay, DenNgay, TrangThai)
BaocaoDientu           (ID, ID_Donvi[FK], ID_KyBaocao[FK], NgayTao, NgayGui,
                         ID_TrangThai, LyDoTuChoi, ID_NguoiGui[FK], ID_NguoiDuyet[FK])
TrangThaiBaocao        (ID, TenTrangThai)  -- Dự thảo/Đã gửi/Tiếp nhận/Chờ duyệt/Đã duyệt/Làm lại
```

**Nhóm 4 – Dữ liệu chuyên ngành:**
```
Chitieu_CongNghiepNang     (ID, ID_Baocao[FK], ID_Chitieu[FK], SoLieuHienTrang, SoLieuQuyHoach, NamSoLieu)
Chitieu_CongNghiepChetao   (ID, ID_Baocao[FK], ID_Chitieu[FK], SoLieuHienTrang, SoLieuQuyHoach, NamSoLieu)
Chitieu_NangLuong          (ID, ID_Baocao[FK], LoaiNangLuong, CongSuat, SanLuong, NamSoLieu)
Chitieu_CumCongNghiep      (ID, ID_Baocao[FK], TenCum, QuyMo, TiLeLapDay, HienTrangHaTang)
Chitieu_Thuongmai          (ID, ID_Baocao[FK], LoaiHinh, TenDiaDiem, DiaChi, QuyMo)
Chitieu_XangDau            (ID, ID_Baocao[FK], TenDiaDiem, DiaChi, CongSuatBe, HienTrang)
Chitieu_ThuongmaiDientu    (ID, ID_Baocao[FK], TenDonVi, SanPhamChinh, SanLuong, DoanhThu)
Chitieu_KiemtraThitruong   (ID, ID_Baocao[FK], LoaiVipham, SoVuKiemtra, SoVuXuLy, GiaTri)
HosoViphamKinhdoanh        (ID, ID_DonVi, LoaiVipham, NgayKiemtra, KetQua, HinhThucXuLy)
HosoViphamATTP             (ID, ID_DonVi, NoiDungVipham, NgayKiemtra, KetQua, HinhThucXuLy)
BackupLog                  (ID, ThoiGian, LoaiBackup, KetQua, DuongDanFile)
```

**Sản phẩm đầu ra:**
- [ ] Tài liệu ERD chi tiết (Database Design Document)
- [ ] Scripts SQL tạo cấu trúc CSDL mới
- [ ] Data Mapping Document (ánh xạ dữ liệu cũ → mới)
- [ ] Stored Procedures, Views, Indexes

---

### HẠNG MỤC 4 – PHÁT TRIỂN PHẦN MỀM (16 MODULE)

#### Nhóm 4A – Module Quản trị & Hạ tầng (Nâng cấp từ 2021)

| STT | Module | Nội dung nâng cấp | Độ ưu tiên |
|---|---|---|---|
| M01 | Quản lý cơ quan, đơn vị | Thiết kế lại cấu trúc cha-con đa cấp, hỗ trợ mô hình 2 cấp Tỉnh-Xã | Cao |
| M02 | Quản lý tài khoản người dùng | Thêm tính năng khôi phục mật khẩu mặc định, tối ưu UI | Cao |
| M03 | Quản lý quyền truy cập | Mở rộng cơ chế phân quyền, thiết lập vai trò linh hoạt | Cao |
| M04 | Quản lý file & tài nguyên | **Vulnerability remediation** – vá lỗ hổng bảo mật nghiêm trọng | Cao (Khẩn) |
| M13 | Quản lý nhật ký hệ thống | Audit log toàn bộ thao tác người dùng | Trung bình |

**Chi tiết M04 – Vá bảo mật module file:**
- Kiểm tra và vá: path traversal, unrestricted file upload, insecure direct object reference
- Hạn chế loại file upload (whitelist extension)
- Kiểm tra MIME type phía server
- Lưu file ngoài webroot, không cho phép execute

#### Nhóm 4B – Module Nghiệp vụ Thống kê (Theo TT 33 & 34/2022)

| STT | Module | Nội dung | Độ ưu tiên |
|---|---|---|---|
| M05 | Quản lý chỉ tiêu thống kê | Cập nhật toàn bộ danh mục theo TT 33/2022 | Cao |
| M06 | Quản lý kỳ báo cáo | Thiết lập chu kỳ tháng/quý/năm theo TT 34/2022 | Cao |
| M07 | Quản lý biểu mẫu báo cáo | Form nhập liệu động cho 4 lĩnh vực | Cao |
| M08 | Quản lý nhóm chỉ tiêu | Phân loại theo chuyên ngành | Trung bình |
| M09 | Số liệu báo cáo cấp cơ sở | Lưu dữ liệu thô từ các đơn vị gửi lên | Cao |
| M10 | Số liệu báo cáo tại Sở | Tập hợp dữ liệu chuyên ngành toàn tỉnh | Cao |
| M11 | Quản lý báo cáo trong kỳ | Theo dõi tiến độ gửi báo cáo của các đơn vị | Trung bình |
| M12 | Quản lý lĩnh vực thống kê | Phân quyền quản lý theo phòng chuyên môn | Trung bình |

#### Nhóm 4C – Module Báo cáo Trực tuyến (Xây dựng mới hoàn toàn)

| STT | Module | Nội dung | Độ ưu tiên |
|---|---|---|---|
| M14 | Quản lý báo cáo trực tuyến | Công cụ điều phối luồng báo cáo cho quản trị viên Sở | Cao |
| M15 | Gửi báo cáo từ cơ sở | Giao diện nhập liệu & gửi báo cáo cho cán bộ địa phương | Cao |
| M16 | Phê duyệt báo cáo trực tuyến | Xác nhận/thẩm định/phản hồi chỉnh sửa cho lãnh đạo Sở | Cao |

**Quy trình 8 bước cần triển khai trong M14-M16:**
1. Chuyên viên khởi tạo kỳ báo cáo
2. Hệ thống tự động gửi thông báo đến cơ sở + lãnh đạo
3. Cán bộ cơ sở nhập liệu / trích xuất từ biểu mẫu
4. Validation tự động + cán bộ cơ sở gửi báo cáo
5. Chuyên viên Sở tiếp nhận và thẩm định
6. Phê duyệt hoặc trả lại yêu cầu chỉnh sửa
7. Dữ liệu đổ vào Data Warehouse sau khi duyệt
8. Dashboard cập nhật + hỗ trợ xuất báo cáo gửi Bộ

**Yêu cầu kỹ thuật chung cho tất cả module:**
- Validation input tại cả frontend và backend
- Sử dụng listbox/dropdown cho dữ liệu danh mục (không cho gõ tay)
- Hỗ trợ nhập liệu theo lô (import Excel/XML)
- Focus tuần tự các ô khi nhấn Enter
- Giao diện Web-based, tương thích Chrome/Firefox/Safari/Edge
- Ngôn ngữ tiếng Việt Unicode (TCVN 6909:2001)
- Ngày tháng: định dạng DD/MM/YYYY, lưu 4 chữ số năm

**Sản phẩm đầu ra:**
- [ ] Source code 16 module đã hoàn thiện
- [ ] Unit test cho từng module
- [ ] API documentation (cho module tích hợp LGSP)

---

### HẠNG MỤC 5 – TÍCH HỢP & LIÊN THÔNG DỮ LIỆU

#### 5.1. Tích hợp nội bộ
- SSO (Single Sign-On): Đăng nhập một lần với hệ thống của tỉnh
- Phân quyền đa cấp: Giám đốc → Phó GĐ → Lãnh đạo phòng → Chuyên viên → Cán bộ cơ sở

#### 5.2. Tích hợp với trục LGSP
- Xây dựng REST API chuẩn JSON/XML
- Kết nối với các sở ngành: Thuế, Tài chính, Nông nghiệp & Môi trường
- Sẵn sàng kết nối CSDL quốc gia (NGSP – Bộ Công thương)
- Tài liệu đặc tả API theo chuẩn OpenAPI 3.0

#### 5.3. Dashboard & Báo cáo
- KPI Cards: Sản xuất công nghiệp, Bán lẻ hàng hóa, Kim ngạch XNK, Trạng thái báo cáo
- Biểu đồ xu hướng: Công nghiệp, Năng lượng, Thương mại điện tử, Quản lý thị trường
- Bản đồ số: Cụm công nghiệp, mạng lưới phân phối xăng dầu/chợ/siêu thị
- Monitor báo cáo: Danh sách đơn vị chưa hoàn thành báo cáo kỳ hiện tại
- Drill-down: Xem chi tiết hồ sơ từ chỉ số trên biểu đồ

**Sản phẩm đầu ra:**
- [ ] Tài liệu đặc tả API tích hợp (OpenAPI spec)
- [ ] Kết quả kiểm thử tích hợp với LGSP
- [ ] Giao diện Dashboard hoàn chỉnh

---

### HẠNG MỤC 6 – KIỂM THỬ (TESTING)

#### 6.1. Unit Testing
- Kiểm thử từng module chức năng độc lập
- Kiểm thử validation rules, business logic
- Kiểm thử các quy tắc ràng buộc CSDL

#### 6.2. Integration Testing
- Kiểm thử luồng báo cáo 8 bước đầu đến cuối
- Kiểm thử tích hợp SSO
- Kiểm thử kết nối API LGSP

#### 6.3. Security Testing
- Kiểm thử các lỗ hổng OWASP Top 10
- Penetration testing module quản lý file
- Kiểm thử phân quyền: đảm bảo không leo thang đặc quyền
- Kiểm thử mã hóa đường truyền SSL/TLS

#### 6.4. Performance Testing
- Load test: Mô phỏng đồng thời nhiều đơn vị gửi báo cáo
- Stress test: Đánh giá ngưỡng chịu tải của hệ thống
- Kiểm thử thời gian phản hồi Dashboard

#### 6.5. UAT (User Acceptance Testing)
- Thử nghiệm toàn hệ thống với dữ liệu thực tỉnh Hưng Yên mới
- Tham gia bởi: Sở Công thương + đại diện các đơn vị cơ sở
- Xác nhận nghiệp vụ theo TT 33/2022 và TT 34/2022

**Sản phẩm đầu ra:**
- [ ] Test plan và test cases
- [ ] Báo cáo kiểm thử bảo mật (Security Test Report)
- [ ] Biên bản UAT có ký xác nhận
- [ ] Danh sách bug đã fix và retest

---

### HẠNG MỤC 7 – CHUYỂN ĐỔI DỮ LIỆU & TRIỂN KHAI

#### 7.1. Migration dữ liệu từ hệ thống 2021
- Backup toàn bộ dữ liệu cũ (không xóa ngay)
- Chạy script ETL (Extract-Transform-Load) theo Data Mapping Document
- Kiểm tra tính toàn vẹn sau migration: row count, checksum, spot check
- Xử lý dữ liệu không ánh xạ được (manual review)

#### 7.2. Go-live
- Cài đặt hệ thống mới lên môi trường production
- Chạy song song (parallel run) hệ thống cũ và mới trong 2 tuần
- Chuyển hẳn sang hệ thống mới sau khi xác nhận ổn định

#### 7.3. Cài đặt cơ chế vận hành
- Thiết lập lịch backup tự động (daily incremental, weekly full)
- Cấu hình monitoring và cảnh báo (alert khi dịch vụ down)
- Thiết lập quy trình rollback dữ liệu

**Sản phẩm đầu ra:**
- [ ] Scripts ETL migration
- [ ] Báo cáo kiểm tra dữ liệu sau migration
- [ ] Hệ thống vận hành ổn định trên production
- [ ] Tài liệu quy trình backup/restore/rollback

---

### HẠNG MỤC 8 – ĐÀO TẠO & CHUYỂN GIAO

#### 8.1. Đào tạo theo nhóm đối tượng

| Nhóm | Nội dung | Thời lượng |
|---|---|---|
| Quản trị hệ thống | Quản lý user, phân quyền, backup, monitor, xử lý sự cố | 2 ngày |
| Lãnh đạo Sở (Giám đốc, Phó GĐ) | Khai thác Dashboard, xem báo cáo, phê duyệt trực tuyến | 0.5 ngày |
| Lãnh đạo phòng + Chuyên viên | Nhập liệu, quản lý số liệu, trình duyệt, tổng hợp báo cáo | 1 ngày |
| Cán bộ cơ sở (xã/phường) | Đăng nhập, nhập liệu biểu mẫu, gửi báo cáo | 1 ngày |

#### 8.2. Tài liệu chuyển giao
- Tài liệu hướng dẫn sử dụng (User Manual) cho từng nhóm
- Tài liệu kỹ thuật hệ thống (Technical Manual)
- Source code + tài liệu thiết kế (SDD, ERD, API spec)
- Video hướng dẫn sử dụng

#### 8.3. Bàn giao chính thức
- Nghiệm thu từng hạng mục
- Nghiệm thu tổng thể dự án
- Ký biên bản bàn giao
- Bảo hành 12 tháng sau bàn giao

**Sản phẩm đầu ra:**
- [ ] Bộ tài liệu hướng dẫn sử dụng (3 phiên bản theo đối tượng)
- [ ] Tài liệu kỹ thuật đầy đủ
- [ ] Biên bản nghiệm thu từng hạng mục
- [ ] Biên bản bàn giao tổng thể

---

## III. TIẾN ĐỘ TRIỂN KHAI

### Sơ đồ Gantt tổng thể (Năm 2026)

```
Hạng mục                          T1 T2 T3 T4 T5 T6 T7 T8 T9 T10 T11 T12
──────────────────────────────────────────────────────────────────────────
HM1: Khởi động & Khảo sát         ████████
HM2: Hạ tầng kỹ thuật                ████████
HM3: Thiết kế & Nâng cấp CSDL            ████████
HM4A: Module Quản trị (nâng cấp)         ████████████
HM4B: Module Nghiệp vụ TK                    ████████████
HM4C: Module Báo cáo TT (mới)                    ████████████
HM5: Tích hợp & Dashboard                           ████████
HM6: Kiểm thử                                            ████████
HM7: Migration & Triển khai                                  ████████
HM8: Đào tạo & Chuyển giao                                       ████████
──────────────────────────────────────────────────────────────────────────
```

### Phân chia theo Giai đoạn

#### GIAI ĐOẠN 1 – PHÂN TÍCH & THIẾT KẾ (Tháng 1–3)
**Mục tiêu:** Có đầy đủ tài liệu thiết kế để bắt đầu phát triển

| Tuần | Công việc |
|---|---|
| 1-2 | Thành lập nhóm dự án, kickoff meeting, bàn giao tài liệu |
| 3-4 | Khảo sát hiện trạng hệ thống 2021, phỏng vấn người dùng |
| 5-6 | Đối soát chỉ tiêu cũ/mới, lập Data Mapping Document |
| 7-8 | Thiết kế ERD, SDD, đặc tả API |
| 9-10 | Review tài liệu, chỉnh sửa, phê duyệt baseline |
| 11-12 | Chuẩn bị hạ tầng máy chủ, cài đặt môi trường phát triển |

**Milestone M1:** Tài liệu thiết kế được duyệt ✓

#### GIAI ĐOẠN 2 – PHÁT TRIỂN CORE MODULES (Tháng 4–7)
**Mục tiêu:** Hoàn thiện các module nền tảng và nghiệp vụ thống kê

| Tháng | Sprint | Công việc |
|---|---|---|
| T4 | Sprint 1 | M01-M04: Quản trị hệ thống + vá bảo mật file |
| T4-T5 | Sprint 2 | M05-M08: Danh mục chỉ tiêu, kỳ báo cáo, biểu mẫu |
| T5-T6 | Sprint 3 | M09-M10: Module số liệu cơ sở và tại Sở |
| T6-T7 | Sprint 4 | M11-M13: Báo cáo trong kỳ, lĩnh vực TK, nhật ký |
| T7 | Sprint 5 | Unit test + fix bugs toàn bộ HM4A, HM4B |

**Milestone M2:** Các module cũ nâng cấp xong, unit test pass ✓

#### GIAI ĐOẠN 3 – MODULE MỚI & TÍCH HỢP (Tháng 7–10)
**Mục tiêu:** Xây dựng module báo cáo trực tuyến và Dashboard

| Tháng | Sprint | Công việc |
|---|---|---|
| T7-T8 | Sprint 6 | M14-M16: 3 module báo cáo trực tuyến (xây dựng mới) |
| T8-T9 | Sprint 7 | Dashboard KPI + biểu đồ + bản đồ số |
| T9 | Sprint 8 | Tích hợp SSO + API LGSP |
| T10 | Sprint 9 | Integration testing toàn hệ thống |

**Milestone M3:** Hệ thống tích hợp chạy end-to-end ✓

#### GIAI ĐOẠN 4 – KIỂM THỬ & GO-LIVE (Tháng 10–11)
**Mục tiêu:** Đảm bảo chất lượng trước khi bàn giao

| Tuần | Công việc |
|---|---|
| 1-2 | Security testing + Performance testing |
| 3-4 | UAT với đội ngũ Sở Công thương |
| 5-6 | Fix bugs từ UAT, regression testing |
| 7-8 | Data migration từ hệ thống 2021 |
| 9 | Parallel run (chạy song song cũ & mới) |
| 10 | Go-live chính thức |

**Milestone M4:** Hệ thống go-live, biên bản UAT ký xác nhận ✓

#### GIAI ĐOẠN 5 – ĐÀO TẠO & CHUYỂN GIAO (Tháng 11–12)
**Mục tiêu:** Bàn giao đầy đủ, đào tạo người dùng

| Tuần | Công việc |
|---|---|
| 1-2 | Đào tạo Quản trị hệ thống |
| 2-3 | Đào tạo Lãnh đạo Sở + Chuyên viên |
| 3-4 | Đào tạo Cán bộ cơ sở (theo huyện/xã) |
| 4-5 | Hoàn thiện tài liệu kỹ thuật |
| 6 | Nghiệm thu tổng thể + ký biên bản bàn giao |

**Milestone M5:** Bàn giao hoàn tất, bắt đầu bảo hành ✓

---

## IV. PHÂN CÔNG TRÁCH NHIỆM

| Vai trò | Số lượng | Trách nhiệm chính | Hạng mục tham gia |
|---|---|---|---|
| Quản lý dự án | 1 | Điều phối tiến độ, quản lý rủi ro, báo cáo chủ đầu tư | Tất cả |
| Kiến trúc sư hệ thống | 1 | Thiết kế SOA, chuẩn hóa API, review kỹ thuật | HM1, HM2, HM5 |
| Phân tích nghiệp vụ | 1 | Data Mapping, SDD, đặc tả use cases | HM1, HM4 |
| DBA | 1 | ERD, SQL scripts, cơ chế backup, security CSDL | HM3, HM2 |
| Lập trình viên Backend | 3 | Phát triển API, business logic, module nghiệp vụ | HM4A, HM4B, HM4C |
| Lập trình viên Frontend | 2 | Giao diện web, Dashboard, form báo cáo | HM4, HM5 |
| QA/QC | 1 | Test plan, test cases, security test, UAT support | HM6 |
| Cán bộ đào tạo | 1 | Soạn tài liệu hướng dẫn, tổ chức đào tạo | HM8 |
| Cán bộ triển khai | 1 | Cài đặt hạ tầng, migration, go-live | HM2, HM7 |

---

## V. QUẢN LÝ RỦI RO

| Rủi ro | Mức độ | Biện pháp giảm thiểu |
|---|---|---|
| Dữ liệu cũ không ánh xạ được với TT 33/2022 | Cao | Tiến hành Data Mapping sớm, manual review trước migration |
| Cán bộ cơ sở chậm thích nghi hệ thống mới | Trung bình | Đào tạo trực tiếp, video hướng dẫn, hotline hỗ trợ |
| Lỗ hổng bảo mật module file chưa vá hết | Cao | Penetration testing chuyên sâu, ưu tiên fix trước go-live |
| Tích hợp LGSP gặp vấn đề tương thích | Trung bình | Làm việc sớm với đơn vị quản lý LGSP tỉnh |
| Trễ tiến độ do thay đổi yêu cầu | Trung bình | Freeze requirements sau Giai đoạn 1, change control process |
| Mất dữ liệu trong quá trình migration | Thấp | Backup đa bản, parallel run, rollback plan |

---

## VI. TIÊU CHÍ NGHIỆM THU

### Tiêu chí kỹ thuật
- [ ] 16 module chức năng hoạt động đúng theo đặc tả
- [ ] Quy trình báo cáo 8 bước chạy end-to-end không lỗi
- [ ] Phân quyền đúng cho 5 nhóm người dùng
- [ ] Module quản lý file không còn lỗ hổng bảo mật nghiêm trọng
- [ ] API LGSP kết nối thành công, dữ liệu trao đổi đúng chuẩn JSON/XML
- [ ] Thời gian đăng nhập < 3 giây, tải trang < 5 giây (đường truyền 300Mbps)
- [ ] Hệ thống xử lý đồng thời ≥ 100 người dùng mà không giảm hiệu suất

### Tiêu chí nghiệp vụ
- [ ] Dữ liệu sau migration khớp ≥ 99% với dữ liệu hệ thống 2021
- [ ] Đầy đủ chỉ tiêu theo TT 33/2022 và biểu mẫu theo TT 34/2022
- [ ] Dashboard hiển thị đúng số liệu tổng hợp từ cơ sở
- [ ] Biên bản UAT được ký xác nhận bởi đại diện Sở Công thương

### Tiêu chí an toàn thông tin
- [ ] Đạt cấp độ 3 theo NĐ 85/2016/NĐ-CP
- [ ] Không còn lỗ hổng Critical/High sau security testing
- [ ] SSL/TLS hoạt động đúng, mã hóa toàn bộ traffic
- [ ] Audit log ghi đầy đủ các thao tác người dùng

---

## VII. TÀI LIỆU CẦN SẢN XUẤT

| STT | Tài liệu | Giai đoạn | Người phụ trách |
|---|---|---|---|
| 1 | Biên bản khảo sát hiện trạng | GĐ 1 | BA |
| 2 | Data Mapping Document | GĐ 1 | BA + DBA |
| 3 | System Design Document (SDD) | GĐ 1 | Architect + BA |
| 4 | ERD (Database Design) | GĐ 1 | DBA |
| 5 | API Specification (OpenAPI 3.0) | GĐ 1 | Architect + Dev |
| 6 | Security Configuration Document | GĐ 2 | DBA + QA |
| 7 | Test Plan & Test Cases | GĐ 2 | QA |
| 8 | ETL/Migration Scripts | GĐ 4 | DBA |
| 9 | Báo cáo kiểm thử bảo mật | GĐ 4 | QA |
| 10 | Biên bản UAT | GĐ 4 | PM + BA |
| 11 | Hướng dẫn sử dụng (3 phiên bản) | GĐ 5 | Cán bộ đào tạo |
| 12 | Technical Manual | GĐ 5 | Architect + Dev |
| 13 | Biên bản nghiệm thu & bàn giao | GĐ 5 | PM |

---

*Kế hoạch này được lập dựa trên: "Mô tả kỹ thuật BC ngành CT.pdf", "phân tich.md", "tai lieu kỹ thuật.md"*
*Cần review và phê duyệt bởi Quản lý dự án và đại diện Sở Công thương trước khi triển khai.*
