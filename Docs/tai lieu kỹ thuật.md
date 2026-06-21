TÀI LIỆU THIẾT KẾ KỸ THUẬT: DỰ ÁN NÂNG CẤP CƠ SỞ DỮ LIỆU NGÀNH CÔNG THƯƠNG

1. Tổng quan dự án và Căn cứ pháp lý

1.1. Bối cảnh dự án

Hệ thống Cơ sở dữ liệu (CSDL) ngành Công thương hiện tại được đầu tư từ năm 2021 trên nền tảng công nghệ cũ, phục vụ phạm vi địa giới hành chính tỉnh Hưng Yên trước đây. Tuy nhiên, theo chủ trương sáp nhập địa giới hành chính giữa tỉnh Hưng Yên và tỉnh Thái Bình thành tỉnh Hưng Yên mới, quy mô quản lý đã mở rộng gấp nhiều lần.

Sự gia tăng đột biến về số lượng doanh nghiệp, cụm công nghiệp và mạng lưới thương mại từ hai tỉnh đòi hỏi hệ thống phải được nâng cấp toàn diện. Đồng thời, mô hình chính quyền mới (Trung ương - Tỉnh/TP - Xã/Phường) yêu cầu một giải pháp dữ liệu tập trung, xóa bỏ tình trạng phân tán để phục vụ công tác điều hành và quản lý nhà nước hiệu quả trong bối cảnh chuyển đổi số quốc gia.

1.2. Căn cứ pháp lý

Dự án được triển khai dựa trên các văn bản pháp quy và tiêu chuẩn kỹ thuật sau:

STT	Văn bản/Quy định	Nội dung trọng tâm
1	Nghị quyết 57 NQ/TW (2024)	Đổi mới mô hình quản trị quốc gia dựa trên dữ liệu và công nghệ số; đột phá chiến lược trong hạ tầng công nghiệp, thương mại.
2	Thông tư 33/2022/TT-BCT	Ban hành Hệ thống chỉ tiêu thống kê ngành Công thương (thay thế Thông tư 40/2016/TT-BCT).
3	Thông tư 34/2022/TT-BCT	Quy định Chế độ báo cáo thống kê đối với Sở Công thương (thay thế Thông tư 41/2016/TT-BCT).
4	Quyết định 292/QĐ-BKHCN (25/03/2025)	Ban hành Khung kiến trúc Chính phủ số Việt Nam phiên bản 4.0.
5	Quyết định 3411/QĐ-BCT	Danh mục CSDL và CSDL mở của Bộ Công thương.
6	Quyết định 672/QĐ-UBND	Phê duyệt kiến trúc chính quyền điện tử tỉnh Hưng Yên phiên bản 2.0.

1.3. Mục tiêu chiến lược

1. Quản lý nhà nước: Hoàn thiện CSDL theo mô hình 2 cấp, tập trung dữ liệu từ các phòng chuyên môn (Công nghiệp, Thương mại, Năng lượng, Kế hoạch) vào một kho dữ liệu duy nhất (Centralized Data Warehouse).
2. Phục vụ người dân và doanh nghiệp: Tích hợp dịch vụ công trực tuyến mức độ toàn trình; công khai quy hoạch bản đồ số và xây dựng hệ sinh thái xúc tiến thương mại cho các sản phẩm thế mạnh như Long nhãn, Sản phẩm OCOP ra thị trường quốc tế.
3. Chuyển đổi số: Sẵn sàng kết nối, liên thông với CSDL quốc gia (Bộ Công thương) và các hệ thống dùng chung (Thuế, Tài chính, Nông nghiệp & Môi trường, Dân cư, Đất đai) qua giao thức API.
4. Đảm bảo an toàn thông tin: Nâng cao bảo mật, rút ngắn 30% thời gian tổng hợp báo cáo và chuẩn hóa quy tắc nghiệp vụ để loại bỏ sai sót hành chính.

2. Kiến trúc hệ thống và Nền tảng công nghệ

2.1. Mô hình kiến trúc SOA & 3-Tier

Hệ thống được thiết kế theo Kiến trúc hướng dịch vụ (SOA) nhằm đảm bảo tính khả dụng cao và khả năng liên thông dữ liệu linh hoạt thông qua các Web Services/APIs. Cấu trúc gồm 3 lớp tách biệt:

* Lớp tương tác (Presentation Layer): Giao diện Web-based hiện đại, tương thích đa thiết bị, hỗ trợ khai thác qua mạng nội bộ và Internet bảo mật.
* Lớp nghiệp vụ (Business Logic Layer): Xử lý quy trình báo cáo 8 bước, các quy tắc kiểm tra dữ liệu thống kê và quản lý phiên làm việc.
* Lớp dữ liệu (Data Layer): Hệ quản trị CSDL quan hệ đảm bảo tính toàn vẹn và thực thi các giao dịch (Transactions) phức tạp.

2.2. Nền tảng công nghệ nâng cấp

* Framework ứng dụng: Microsoft .NET Framework 4.8 hoặc 4.8.1 (tối ưu hóa hiệu năng và bảo mật).
* Hệ quản trị CSDL: Microsoft SQL Server 2022 (hỗ trợ phân tích dữ liệu lớn và tính năng bảo mật tiên tiến).
* Hệ điều hành: Windows Server 2022 trở lên.
* Cơ chế bảo mật: Triển khai SSL/TLS cho đường truyền, cơ chế mã hóa dữ liệu nhạy cảm và xác thực đa nhân tố.

2.3. Đặc tính kỹ thuật cốt lõi

* Scalability (Tính mở rộng): Thiết kế sẵn sàng cho việc mở rộng quy mô dữ liệu khi tỉnh Hưng Yên tiếp tục phát triển các cụm công nghiệp mới.
* Interoperability (Tính liên thông): Sử dụng các chuẩn kết nối mở để tích hợp với Trục liên thông văn bản quốc gia và Cổng dịch vụ công của tỉnh.
* High Availability (Tính sẵn sàng cao): Khuyến nghị triển khai mô hình Load Balancing cho máy chủ ứng dụng để đáp ứng lưu lượng truy cập lớn sau sáp nhập.

3. Yêu cầu hạ tầng triển khai

Hệ thống yêu cầu hạ tầng máy chủ đặt trong phân vùng bảo mật (Security Zone) với cấu hình tối thiểu như sau:

Thông số kỹ thuật	Máy chủ ứng dụng (App Server)	Máy chủ CSDL (DB Server)
CPU Core	16 Core	16 Core
RAM	32 GB	24 GB
Lưu trữ (Storage)	512 GB	1 TB (Ưu tiên SSD/NVMe)
Đường truyền	300 Mbps; 01 IP tĩnh	300 Mbps; 01 IP tĩnh
Ghi chú	Cấu hình hỗ trợ Load Balancing	Thiết lập cơ chế Backup/Restore định kỳ

4. Phân tích chức năng và 16 Module thành phần

Dựa trên khảo sát hiện trạng và nhu cầu nâng cấp, hệ thống bao gồm 16 module chức năng chính:

4.1. Nhóm module Quản trị & Hạ tầng (Nâng cấp từ hệ thống 2021)

1. Module quản lý cơ quan, đơn vị (1): Thiết kế lại cấu trúc để hỗ trợ mô hình đơn vị Cha - Con đa cấp, phù hợp với cơ cấu mới của Sở.
2. Module quản lý tài khoản người dùng (2): Bổ sung tính năng khôi phục mật khẩu mặc định, tối ưu giao diện cấp tài khoản tường minh.
3. Module quản lý quyền truy cập (3): Mở rộng giới hạn quyền, cho phép thiết lập vai trò người dùng linh hoạt theo thực tế công tác.
4. Module quản lý file và tài nguyên (4): Vulnerability remediation - Vá các lỗ hổng bảo mật nghiêm trọng hiện có để bảo vệ tài nguyên hệ thống.
5. Module quản lý nhật ký hệ thống (13): Ghi vết toàn bộ hoạt động quản trị và thay đổi dữ liệu (Audit Log).

4.2. Nhóm module Nghiệp vụ Thống kê (Theo Thông tư 33 & 34/2022)

1. Module quản lý chỉ tiêu thống kê (5): Cập nhật danh mục theo bộ chỉ tiêu mới.
2. Module quản lý kỳ báo cáo (6): Thiết lập các chu kỳ (tháng, quý, năm) theo quy định.
3. Module quản lý biểu mẫu báo cáo (7): Xây dựng các form nhập liệu động cho các lĩnh vực Công nghiệp, Thương mại, Năng lượng, XNK.
4. Module quản lý nhóm chỉ tiêu (8): Phân loại chỉ tiêu theo chuyên ngành.
5. Module quản lý số liệu báo cáo cấp cơ sở (9): Lưu trữ dữ liệu thô từ các đơn vị gửi lên.
6. Module quản lý số liệu báo cáo tại Sở (10): Tập hợp dữ liệu chuyên ngành toàn tỉnh.
7. Module quản lý báo cáo trong kỳ (11): Theo dõi tiến độ gửi báo cáo của các đơn vị.
8. Module quản lý lĩnh vực thống kê (12): Phân quyền quản lý theo phòng chuyên môn.

4.3. Nhóm module Báo cáo trực tuyến (Xây dựng mới hoàn toàn)

1. Module quản lý báo cáo trực tuyến (14): Công cụ dành cho quản trị viên Sở điều phối luồng báo cáo.
2. Module gửi báo cáo dành cho cơ sở (15): Giao diện nhập liệu và gửi báo cáo trực tuyến cho cán bộ tại các địa phương/đơn vị cơ sở.
3. Module phê duyệt báo cáo trực tuyến (16): Chức năng xác nhận, thẩm định hoặc phản hồi chỉnh sửa báo cáo dành cho cán bộ/Lãnh đạo Sở.

5. Quy trình nghiệp vụ báo cáo thống kê 8 bước

Quy trình được chuẩn hóa theo Chế độ báo cáo thống kê tại Thông tư 34/2022/TT-BCT:

1. Bước 1 - Khởi tạo kỳ báo cáo: Cán bộ Sở thiết lập thời hạn, danh mục biểu mẫu và danh sách các đơn vị phải báo cáo.
2. Bước 2 - Phát hành thông báo: Hệ thống tự động gửi thông báo qua email/tài khoản đến các Cán bộ cơ sở.
3. Bước 3 - Nhập liệu trực tuyến: Cán bộ cơ sở đăng nhập, thực hiện nhập số liệu trực tiếp vào biểu mẫu điện tử trên hệ thống.
4. Bước 4 - Tự kiểm tra và Gửi: Hệ thống tự động kiểm tra các ràng buộc logic (Validation rules). Cán bộ cơ sở thực hiện lệnh gửi báo cáo về Sở.
5. Bước 5 - Tiếp nhận và Thẩm định: Cán bộ phòng chuyên môn tại Sở rà soát tính hợp lệ, đối soát với dữ liệu lịch sử.
6. Bước 6 - Phê duyệt/Phản hồi: Lãnh đạo Sở hoặc cán bộ phụ trách thực hiện phê duyệt mức độ toàn trình hoặc trả lại yêu cầu giải trình/chỉnh sửa nếu số liệu bất thường.
7. Bước 7 - Tổng hợp dữ liệu: Sau khi phê duyệt, dữ liệu tự động được đổ vào kho dữ liệu chung (Data Warehouse) để tổng hợp toàn tỉnh.
8. Bước 8 - Khai thác và Công bố: Hệ thống cập nhật số liệu lên các Dashboard phân tích và hỗ trợ kết xuất báo cáo gửi Bộ Công thương.

6. Thiết kế Cơ sở dữ liệu và Ràng buộc kỹ thuật

6.1. Ràng buộc dữ liệu & Toàn vẹn

* Bảng mã: Sử dụng duy nhất chuẩn Unicode (UTF-8) cho toàn bộ dữ liệu văn bản tiếng Việt.
* Cơ chế Rollback: Triển khai giao dịch (Transaction Management) trong SQL Server 2022. Đảm bảo nếu một bước trong quá trình cập nhật gặp lỗi, hệ thống sẽ tự động khôi phục (rollback) về trạng thái an toàn gần nhất, tránh tình trạng dữ liệu mồ côi hoặc sai lệch.

6.2. Quy trình chuyển đổi CSDL (3 bước)

Để đảm bảo chuyển đổi mượt mà từ hệ thống cũ sang hệ thống mới:

1. Khảo sát & Đối soát: Rà soát toàn bộ bộ chỉ tiêu cũ (Thông tư 40, 41) so với bộ chỉ tiêu mới (Thông tư 33, 34). Lập bản đồ ánh xạ (Mapping) dữ liệu.
2. Làm sạch & Chuyển đổi: Thực hiện sao lưu dữ liệu hiện tại. Gỡ bỏ các module và cấu trúc bảng liên quan đến các chỉ tiêu đã bị loại bỏ.
3. Cập nhật & Xây dựng mới: Thiết kế lại cấu trúc bảng cho các chỉ tiêu sửa đổi và xây dựng mới cấu trúc CSDL cho các chỉ tiêu mới. Nâng cấp thư viện mã nguồn (Source code libraries) tương ứng để đảm bảo tính tương thích.

7. Yêu cầu triển khai và Nhân sự

7.1. Lộ trình triển khai

* Giai đoạn 1: Khảo sát hiện trạng và thiết kế chi tiết cấu trúc CSDL mới.
* Giai đoạn 2: Nâng cấp nền tảng (.NET 4.8.1, SQL 2022) và phát triển/cập nhật 16 module chức năng.
* Giai đoạn 3: Chuyển đổi dữ liệu và vận hành thử nghiệm (UAT) trên quy mô tỉnh Hưng Yên mới.
* Giai đoạn 4: Đào tạo chuyển giao và bàn giao chính thức.

7.2. Đội ngũ dự án

* Project Manager: Quản lý tiến độ và cam kết chất lượng.
* Senior System Architect: Thiết kế kiến trúc SOA và đảm bảo tính liên thông.
* IT Business Analyst: Phân tích nghiệp vụ thống kê theo Thông tư 33, 34.
* Database Administrator (DBA): Quản trị SQL Server, thiết lập cơ chế sao lưu và bảo mật CSDL.
* Backend/Frontend Developers: Phát triển mã nguồn trên nền tảng .NET.
* QA/QC: Kiểm thử tính đúng đắn của các công thức tổng hợp báo cáo.

8. Đánh giá sự tuân thủ Kiến trúc Chính quyền số

Hệ thống được thiết kế đảm bảo sự tương thích tuyệt đối với các khung kiến trúc hiện hành:

* Khung kiến trúc Chính phủ số 4.0: Tuân thủ theo Quyết định số 292/QĐ-BKHCN ngày 25/03/2025 của Bộ Khoa học và Công nghệ.
* Kiến trúc Chính quyền điện tử tỉnh Hưng Yên: Đảm bảo phù hợp với phiên bản 2.0 và các định hướng cập nhật mới nhất của tỉnh.
* Tính liên thông: Hệ thống đảm bảo khả năng chia sẻ dữ liệu theo định dạng chuẩn (JSON/XML) thông qua nền tảng tích hợp, chia sẻ dữ liệu cấp tỉnh (LGSP). Sẵn sàng kết nối với CSDL quốc gia về dân cư để tự động hóa thông tin doanh nghiệp, giúp giảm thiểu thao tác nhập liệu thủ công.
