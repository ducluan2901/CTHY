# KẾ HOẠCH 30 NGÀY – SPRINT KHỞI ĐỘNG DỰ ÁN
## Nâng cấp CSDL ngành Công thương tỉnh Hưng Yên

**Bắt đầu:** Ngày 1 | **Kết thúc:** Ngày 30  
**Mục tiêu 30 ngày:** Hoàn thành thiết kế nền tảng + các module quản trị + CSDL nâng cấp + bắt đầu module nghiệp vụ thống kê

---

## TỔNG QUAN 30 NGÀY

```
Tuần 1 (N1–N7)   : Khởi động, khảo sát, thiết lập hạ tầng
Tuần 2 (N8–N14)  : Thiết kế CSDL + Module quản trị (M01–M04)
Tuần 3 (N15–N21) : Module nghiệp vụ thống kê (M05–M08) + Bảo mật
Tuần 4 (N22–N30) : Module số liệu (M09–M12) + Kiểm thử nội bộ + Demo
```

---

## TUẦN 1 – NGÀY 1 ĐẾN 7
### Mục tiêu: Kickoff + Khảo sát + Hạ tầng sẵn sàng

---

### Ngày 1 (Thứ 2) – KICKOFF
**Buổi sáng:**
- [ ] Họp kickoff toàn nhóm (PM + Architect + BA + DBA + Dev team + QA)
- [ ] Bàn giao tài liệu từ chủ đầu tư: hệ thống 2021, tài liệu TT 33/34, tài khoản VPN
- [ ] Phân công vai trò, thiết lập kênh liên lạc (chat group, repo git, jira/trello)
- [ ] PM lập project board, tạo sprint backlog

**Buổi chiều:**
- [ ] BA + DBA: Truy cập hệ thống 2021, xuất danh sách bảng CSDL hiện tại
- [ ] Dev team: Thiết lập môi trường phát triển local (.NET 4.8.1, SQL Server 2022 Dev)
- [ ] Architect: Phác thảo sơ đồ kiến trúc SOA 3 tầng

**Output:** Project board + môi trường dev hoạt động

---

### Ngày 2–3 – KHẢO SÁT HỆ THỐNG CŨ
- [ ] **BA:** Phỏng vấn chuyên viên từng phòng (Công nghiệp, Thương mại, Năng lượng, QLTT)
  - Quy trình nhập liệu hiện tại là gì?
  - Đau điểm gặp phải với hệ thống 2021?
  - Biểu mẫu báo cáo nào dùng nhiều nhất?
- [ ] **DBA:** Xuất và phân tích toàn bộ schema CSDL 2021
  - Liệt kê tất cả bảng, cột, kiểu dữ liệu, FK hiện có
  - Đếm record mỗi bảng (để ước lượng migration)
- [ ] **QA:** Khảo sát lỗ hổng bảo mật module file upload hiện tại
  - Test: path traversal, unrestricted upload, MIME bypass

**Output:** Biên bản khảo sát hiện trạng (draft)

---

### Ngày 4–5 – DATA MAPPING
- [ ] **BA + DBA:** Đối soát từng chỉ tiêu TT 40/2016 vs TT 33/2022
  - Phân loại: Giữ nguyên / Sửa đổi / Loại bỏ / Bổ sung mới
  - Lập bảng ánh xạ (Data Mapping Document) trong Excel
- [ ] **Architect:** Hoàn thiện sơ đồ kiến trúc hệ thống mới
  - Sơ đồ phân vùng bảo mật (Public/Private Zone)
  - Sơ đồ luồng dữ liệu API LGSP
- [ ] **Cán bộ triển khai:** Kiểm tra máy chủ được cấp, cài Windows Server 2022

**Output:** Data Mapping Document v1 (Excel)

---

### Ngày 6–7 – HẠ TẦNG + THIẾT KẾ CSDL (bắt đầu)
- [ ] **Cán bộ triển khai:** Cài đặt trên máy chủ:
  - IIS 10, .NET Framework 4.8.1
  - SQL Server 2022 (cấu hình port, authentication, backup plan)
  - Cấu hình Firewall cơ bản (chặn port không dùng)
- [ ] **DBA:** Bắt đầu thiết kế ERD nhóm 1 (Quản trị & Hệ thống):
  - CoquanDonvi, TaikhoanNguoidung, Quyentruycap, NhatkyHethong, Files
- [ ] **BA:** Hoàn thiện đặc tả 32 Use Cases (ưu tiên nhóm A và B trước)

**Output:** Máy chủ staging hoạt động + ERD nhóm 1 draft

---

## TUẦN 2 – NGÀY 8 ĐẾN 14
### Mục tiêu: Thiết kế CSDL hoàn chỉnh + Phát triển M01–M04

---

### Ngày 8–9 – ERD HOÀN CHỈNH
- [ ] **DBA:** Thiết kế ERD nhóm 2 (Danh mục chỉ tiêu theo TT 33/2022):
  - LinhVucThongke, NhomChitieuThongke, DanhmucChitieu
  - DanhmucBieumau, BieumauVanban, KyBaocao
- [ ] **DBA:** Thiết kế ERD nhóm 3 (Quy trình báo cáo):
  - BaocaoDientu, TrangThaiBaocao
- [ ] **DBA:** Thiết kế ERD nhóm 4 (Dữ liệu chuyên ngành):
  - Chitieu_CongNghiep*, Chitieu_NangLuong, Chitieu_Thuongmai*
  - HosoVipham*, BackupLog
- [ ] **Architect:** Review ERD, đảm bảo đúng mô hình 2 cấp Tỉnh-Xã

**Output:** ERD đầy đủ, approved bởi Architect

---

### Ngày 10 – TẠO CSDL & SQL SCRIPTS
- [ ] **DBA:**
  - Tạo database mới trên SQL Server 2022 (staging server)
  - Chạy scripts tạo tất cả bảng, indexes, FK constraints
  - Insert dữ liệu seed (LinhVucThongke, NhomChitieu, TrangThai mẫu)
  - Tạo stored procedures cơ bản cho CRUD
- [ ] **Dev team:** Setup solution .NET 4.8.1:
  - Cấu trúc project: WebApp / BLL / DAL / Models
  - NuGet packages cơ bản, kết nối DB test thành công
  - Thiết lập git repository, branching strategy (main/develop/feature/*)

**Output:** DB schema trên staging + solution .NET đã chạy được

---

### Ngày 11–12 – MODULE M01: QUẢN LÝ CƠ QUAN ĐƠN VỊ
**Dev 1 phụ trách:**
- [ ] CRUD cơ quan/đơn vị với cấu trúc cha-con đa cấp (recursive)
- [ ] UI: TreeView hiển thị cây cơ quan (Tỉnh → Xã/Phường)
- [ ] Tìm kiếm, lọc theo cấp đơn vị
- [ ] Phân cấp: Tỉnh/TP và Xã/Phường (bỏ cấp huyện)
- [ ] Validation: Tên đơn vị không trùng trong cùng cấp cha

---

### Ngày 12–13 – MODULE M02: QUẢN LÝ TÀI KHOẢN
**Dev 2 phụ trách:**
- [ ] CRUD tài khoản người dùng (gắn với CoquanDonvi)
- [ ] Mã hóa mật khẩu (bcrypt/SHA-256)
- [ ] **Tính năng mới:** Khôi phục mật khẩu mặc định (reset về password mặc định, buộc đổi lần đầu)
- [ ] Trạng thái tài khoản: Hoạt động / Khóa / Chờ kích hoạt
- [ ] Tìm kiếm tài khoản theo đơn vị, tên, trạng thái

---

### Ngày 13–14 – MODULE M03: PHÂN QUYỀN + M04 BẢO MẬT FILE
**Dev 1 + QA phụ trách:**

**M03 – Quản lý quyền truy cập:**
- [ ] Thiết lập vai trò: Giám đốc / Phó GĐ / Lãnh đạo phòng / Chuyên viên / Cán bộ cơ sở
- [ ] Gán quyền theo chức năng + theo vùng dữ liệu (phòng ban/địa phương)
- [ ] Middleware kiểm tra quyền trên mọi request

**M04 – Vá bảo mật module file (KHẨN):**
- [ ] Whitelist extension: chỉ cho phép .pdf, .doc, .docx, .xlsx, .jpg, .png
- [ ] Validate MIME type phía server (không tin client)
- [ ] Lưu file ngoài webroot, tên file random UUID (không giữ tên gốc)
- [ ] Chống path traversal: normalize path trước khi xử lý
- [ ] Giới hạn kích thước file tối đa 10MB

**Output cuối tuần 2:** 4 module M01-M04 hoàn thành cơ bản

---

## TUẦN 3 – NGÀY 15 ĐẾN 21
### Mục tiêu: Module nghiệp vụ thống kê M05–M08 + Bảo mật

---

### Ngày 15–16 – MODULE M05: DANH MỤC CHỈ TIÊU THỐNG KÊ
**Dev 3 phụ trách:**
- [ ] Import danh mục chỉ tiêu từ TT 33/2022 vào DB (từ Data Mapping Document)
  - Nhóm Công nghiệp (khai khoáng, chế tạo, chế biến)
  - Nhóm Năng lượng (điện lưới, mặt trời, gió)
  - Nhóm Thương mại (chợ, siêu thị, xăng dầu, TMĐT)
  - Nhóm Xuất nhập khẩu
  - Nhóm Cụm công nghiệp
  - Nhóm Quản lý thị trường
- [ ] CRUD danh mục chỉ tiêu (Admin only)
- [ ] Giao diện phân cấp: Lĩnh vực → Nhóm → Chỉ tiêu
- [ ] Trạng thái: Hoạt động / Ngừng sử dụng (không xóa cứng)

---

### Ngày 16–17 – MODULE M06: KỲ BÁO CÁO + M07: BIỂU MẪU
**Dev 4 phụ trách:**

**M06 – Kỳ báo cáo:**
- [ ] Tạo/sửa/đóng kỳ báo cáo (Tháng / Quý / Năm)
- [ ] Thiết lập thời hạn nộp báo cáo cho từng kỳ
- [ ] Trạng thái kỳ: Mở / Đang thu thập / Đã đóng
- [ ] Danh sách đơn vị phải nộp báo cáo trong kỳ

**M07 – Biểu mẫu báo cáo:**
- [ ] Quản lý danh mục biểu mẫu (tên, mã, loại)
- [ ] Upload/quản lý file biểu mẫu gốc (word/excel mẫu)
- [ ] Gắn biểu mẫu với kỳ báo cáo và lĩnh vực tương ứng

---

### Ngày 17–18 – MODULE M08: NHÓM CHỈ TIÊU + M12: LĨNH VỰC
**Dev 5 phụ trách:**

**M08 – Nhóm chỉ tiêu:**
- [ ] Phân nhóm chỉ tiêu theo đặc thù chuyên ngành
- [ ] Giao diện kéo-thả hoặc phân cấp đơn giản

**M12 – Lĩnh vực thống kê:**
- [ ] CRUD lĩnh vực (Công nghiệp, Thương mại, Năng lượng, XNK, QLTT)
- [ ] Gắn lĩnh vực với phòng chuyên môn (phân quyền theo phòng)

---

### Ngày 19–20 – MODULE M13: NHẬT KÝ HỆ THỐNG
**Dev 1 + Dev 2 phụ trách:**
- [ ] Middleware tự động ghi log mọi thao tác (thêm/sửa/xóa/phê duyệt)
  - Thông tin lưu: ID người dùng, hành động, bảng tác động, ID bản ghi, timestamp, IP
- [ ] Giao diện tra cứu nhật ký: lọc theo người dùng / thời gian / loại hành động
- [ ] Phân quyền: chỉ Quản trị hệ thống xem được nhật ký

---

### Ngày 20–21 – MODULE M11: BACKUP + REVIEW NỘI BỘ TUẦN 3
**DBA + QA phụ trách:**

**M11 – Backup CSDL (phiên backup):**
- [ ] Thiết lập lịch backup tự động SQL Server Agent
  - Daily backup lúc 2:00 AM
  - Full backup Chủ Nhật hàng tuần
- [ ] UI quản lý: xem danh sách phiên backup, trạng thái, dung lượng
- [ ] Restore test: kiểm tra backup khôi phục được

**Review nội bộ:**
- [ ] QA: Test M05–M08, M11–M13
- [ ] Demo nội bộ cho PM, ghi lại danh sách cần fix
- [ ] Fix bugs ưu tiên cao

**Output cuối tuần 3:** Module M01-M08, M11-M13 hoàn thành, pass QA nội bộ

---

## TUẦN 4 – NGÀY 22 ĐẾN 30
### Mục tiêu: Module số liệu M09–M10 + Kiểm thử + Demo cho chủ đầu tư

---

### Ngày 22–24 – MODULE M09: SỐ LIỆU CẤP CƠ SỞ (QUAN TRỌNG)
**Dev 3 + Dev 4 phụ trách:**

Đây là form nhập liệu chính cho cán bộ xã/phường:
- [ ] Giao diện nhập liệu theo biểu mẫu (hiển thị đúng chỉ tiêu của lĩnh vực được phân công)
- [ ] Hỗ trợ 2 hình thức nhập:
  - **Nhập trực tiếp:** form online với listbox cho dữ liệu danh mục
  - **Import Excel:** upload file .xlsx, parse và map vào CSDL
- [ ] Validation realtime: kiểu dữ liệu, bắt buộc (*), giá trị hợp lệ
- [ ] Focus tự động sang ô tiếp theo khi nhấn Enter
- [ ] Lưu nháp tự động (auto-save every 2 phút)
- [ ] Nút "Gửi báo cáo" → chuyển trạng thái sang "Chờ tiếp nhận"
- [ ] Xem lịch sử các lần gửi của đơn vị mình
- [ ] Nhận thông báo kỳ báo cáo mới

---

### Ngày 24–26 – MODULE M10: SỐ LIỆU TẠI SỞ
**Dev 5 + Dev 1 phụ trách:**

Module cho Chuyên viên Sở:
- [ ] Danh sách báo cáo từ cơ sở gửi lên (theo kỳ, lĩnh vực, trạng thái)
- [ ] Tiếp nhận báo cáo: chuyển trạng thái "Đã tiếp nhận"
- [ ] Xem chi tiết số liệu từng đơn vị, so sánh với kỳ trước
- [ ] Phê duyệt → chuyển "Đã duyệt"
- [ ] Trả lại kèm lý do → đơn vị cơ sở nhận thông báo và nhập lại
- [ ] Tổng hợp số liệu toàn tỉnh (aggregate từ cơ sở lên)
- [ ] Xuất báo cáo tổng hợp ra Excel

---

### Ngày 26–27 – KIỂM THỬ TÍCH HỢP (Integration Testing)
**QA + toàn bộ Dev team:**

**Kịch bản test end-to-end:**
1. Admin tạo kỳ báo cáo T6/2026, gán đơn vị phải nộp
2. Cán bộ xã nhận thông báo, đăng nhập, nhập số liệu
3. Validation bắt lỗi khi nhập sai định dạng
4. Cán bộ gửi báo cáo → trạng thái "Chờ tiếp nhận"
5. Chuyên viên Sở tiếp nhận, kiểm tra, trả lại kèm lý do
6. Cán bộ cơ sở nhận thông báo, chỉnh sửa, gửi lại
7. Chuyên viên phê duyệt → dữ liệu vào tổng hợp Sở
8. Admin xem nhật ký hệ thống, kiểm tra log đầy đủ

**Security test nhanh:**
- [ ] Test SQL Injection trên tất cả form input
- [ ] Test XSS trên các field text
- [ ] Test broken access control: cán bộ xã A không xem được dữ liệu xã B
- [ ] Test file upload: thử upload .exe, .php → phải bị chặn

---

### Ngày 28 – FIX BUGS + POLISH UI
- [ ] Fix toàn bộ bug từ integration testing
- [ ] Kiểm tra giao diện trên Chrome, Firefox, Edge
- [ ] Responsive check (nếu cần dùng trên tablet)
- [ ] Chuẩn hóa thông báo lỗi tiếng Việt
- [ ] Performance: các trang load < 5 giây

---

### Ngày 29 – DEMO NỘI BỘ + CHUẨN BỊ DEMO KHÁCH HÀNG
**PM + toàn nhóm:**
- [ ] Demo nội bộ: chạy qua toàn bộ luồng chính trước PM
- [ ] Chuẩn bị data demo thực tế (dùng dữ liệu Hưng Yên)
- [ ] Chuẩn bị slide báo cáo tiến độ 30 ngày
- [ ] Viết release notes: những gì đã làm được, những gì còn lại
- [ ] Deploy lên staging server, kiểm tra lần cuối

---

### Ngày 30 – DEMO VÀ BÁO CÁO TIẾN ĐỘ
- [ ] **Demo cho Sở Công thương** (đại diện lãnh đạo + chuyên viên)
  - Luồng: Tạo kỳ → Cơ sở nhập liệu → Sở phê duyệt → Xem tổng hợp
  - Demo phân quyền: mỗi role chỉ xem được đúng chức năng
  - Demo bảo mật: upload file không hợp lệ bị chặn
- [ ] Họp tổng kết sprint 30 ngày
- [ ] Lập backlog sprint tiếp theo (3 module báo cáo trực tuyến mới + Dashboard)
- [ ] Thu thập feedback từ chủ đầu tư

---

## TỔNG KẾT – KẾT QUẢ SAU 30 NGÀY

### Đã hoàn thành:
| Module | Tên | Trạng thái |
|---|---|---|
| M01 | Quản lý cơ quan đơn vị (đa cấp) | ✅ Xong |
| M02 | Quản lý tài khoản người dùng | ✅ Xong |
| M03 | Quản lý quyền truy cập | ✅ Xong |
| M04 | Bảo mật module file | ✅ Xong (vá lỗ hổng) |
| M05 | Danh mục chỉ tiêu (TT 33/2022) | ✅ Xong |
| M06 | Kỳ báo cáo | ✅ Xong |
| M07 | Biểu mẫu báo cáo | ✅ Xong |
| M08 | Nhóm chỉ tiêu | ✅ Xong |
| M09 | Số liệu báo cáo cấp cơ sở | ✅ Xong |
| M10 | Số liệu báo cáo tại Sở | ✅ Xong |
| M11 | Backup CSDL | ✅ Xong |
| M12 | Lĩnh vực thống kê | ✅ Xong |
| M13 | Nhật ký hệ thống | ✅ Xong |
| – | Hạ tầng máy chủ staging | ✅ Xong |
| – | ERD + CSDL SQL Server 2022 | ✅ Xong |
| – | Data Mapping Document | ✅ Xong |

### Còn lại (Sprint tiếp theo):
| Module | Tên | Ghi chú |
|---|---|---|
| M14 | Quản lý báo cáo trực tuyến | Xây mới – phức tạp |
| M15 | Gửi báo cáo từ cơ sở | Xây mới – UX phức tạp |
| M16 | Phê duyệt báo cáo trực tuyến | Xây mới – quy trình 8 bước |
| – | Dashboard + biểu đồ | Cần tích hợp dữ liệu đủ trước |
| – | Tích hợp SSO + LGSP | Phụ thuộc đơn vị ngoài |
| – | Migration dữ liệu từ hệ thống 2021 | Sau khi Data Mapping xong |
| – | UAT + Đào tạo | Cuối dự án |

---

## PHÂN CÔNG THEO NGÀY

| Người | Tuần 1 | Tuần 2 | Tuần 3 | Tuần 4 |
|---|---|---|---|---|
| **PM** | Kickoff, board, rủi ro | Theo dõi sprint, unblock | Review nội bộ T3 | Demo, báo cáo tiến độ |
| **Architect** | Sơ đồ kiến trúc, API spec | Review ERD | Review code M05-M08 | Review integration |
| **BA** | Phỏng vấn khảo sát | Data Mapping, Use Cases | Đặc tả M09-M10 | Chuẩn bị kịch bản demo |
| **DBA** | Schema 2021, ERD draft | ERD hoàn chỉnh + SQL scripts | M11 backup, stored procs | Kiểm tra query performance |
| **Dev 1** | Setup env | M01 + M04 bảo mật | M13 nhật ký | Integration test + fix |
| **Dev 2** | Setup env | M02 tài khoản | M04 bảo mật (review) | Integration test + fix |
| **Dev 3** | Setup env | M03 phân quyền | M05 chỉ tiêu | M09 số liệu cơ sở |
| **Dev 4** | Setup env | Hỗ trợ M01-M04 | M06+M07 kỳ/biểu mẫu | M10 số liệu Sở |
| **Dev 5** | Setup env | Hỗ trợ DB layer | M08+M12 nhóm/lĩnh vực | M10 hỗ trợ + fix UI |
| **QA** | Audit bảo mật hệ thống cũ | Test M01-M04 | Test M05-M13 | Integration test + security test |
| **Triển khai** | Máy chủ + OS + IIS | SQL Server + .NET | Deploy staging | Deploy, kiểm tra production |
| **Đào tạo** | Nghiên cứu nghiệp vụ | Dự thảo tài liệu | Viết hướng dẫn M01-M04 | Viết hướng dẫn M09-M10 |

---

## QUY TẮC LÀM VIỆC 30 NGÀY

### Git workflow:
```
main          ← chỉ merge khi feature hoàn chỉnh + pass QA
develop       ← nhánh phát triển chung
feature/M01   ← dev 1 làm, merge vào develop khi xong
feature/M02   ← dev 2 làm, tương tự
...
```

### Daily standup (15 phút mỗi sáng):
- Hôm qua làm gì?
- Hôm nay làm gì?
- Vướng mắc gì cần unblock?

### Definition of Done (một module coi là xong khi):
- [ ] Code đã merge vào develop
- [ ] Không có lỗi compile
- [ ] QA test pass (không có bug Critical/High)
- [ ] Code review bởi ít nhất 1 người khác
- [ ] CRUD đầy đủ + validation hoạt động
- [ ] Phân quyền đúng (unauthorized bị redirect/403)

### Ưu tiên bug fix:
| Mức | Mô tả | SLA fix |
|---|---|---|
| Critical | Bảo mật, mất dữ liệu, crash | Trong ngày |
| High | Chức năng sai, không dùng được | Trong 24h |
| Medium | UI lỗi nhỏ, UX không tốt | Trong 48h |
| Low | Cải tiến, đề xuất | Sprint sau |

---

*Kế hoạch 30 ngày này tập trung hoàn thành 13/16 module (M01-M13), đặt nền tảng CSDL vững chắc và hạ tầng sẵn sàng. 3 module báo cáo trực tuyến (M14-M16) và Dashboard sẽ thực hiện trong sprint tiếp theo.*
