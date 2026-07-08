# Danh sách các chức năng của dự án JobGenZZ

JobGenZZ là một nền tảng tìm kiếm việc làm dành riêng cho cộng đồng sinh viên, kết nối sinh viên với các nhà tuyển dụng (doanh nghiệp/cửa hàng). Dưới đây là danh sách tổng hợp các chức năng đã được triển khai trong hệ thống, chia theo từng phân hệ và vai trò người dùng.

## 1. Phân hệ Khách (Public / Khách vãng lai)
Những người dùng chưa đăng nhập có thể truy cập các chức năng cơ bản sau:
- **Trang chủ (Home):**
  - Hiển thị thống kê tổng quan (số lượng việc làm, sinh viên, doanh nghiệp, ứng tuyển thành công).
  - Biểu đồ thống kê tuyển dụng theo thời gian thực (theo ngày, tuần, tháng).
  - Thanh tìm kiếm việc làm nhanh chóng.
- **Tìm kiếm và Lọc việc làm:**
  - Lọc theo ngành nghề.
  - Lọc theo vị trí địa lý (Tỉnh/Thành, Phường/Xã).
  - Lọc theo hình thức làm việc (Part-time, Full-time, Freelance).
  - Lọc theo mức lương.
  - Sắp xếp công việc (mới nhất, lương cao nhất).
- **Xem chi tiết việc làm:** Xem thông tin chi tiết về mô tả công việc, yêu cầu, mức lương, địa điểm, và thông tin công ty tuyển dụng.

## 2. Phân hệ Xác thực và Định danh (Authentication)
- **Đăng nhập:** Đăng nhập vào hệ thống dành cho mọi vai trò (Sinh viên, Nhà tuyển dụng, Admin).
- **Đăng ký tài khoản:** Hỗ trợ tạo tài khoản mới với sự phân biệt rõ ràng giữa tài khoản **Sinh viên** và **Nhà tuyển dụng**.
- **Đăng xuất:** Thoát phiên làm việc một cách an toàn.
- **Phân quyền truy cập:** Hệ thống bảo mật các trang theo vai trò (Access Denied khi truy cập trái phép).

## 3. Phân hệ Sinh viên (Student)
Sau khi đăng nhập với vai trò sinh viên, người dùng có các chức năng:
- **Quản lý Hồ sơ cá nhân (Profile):** Cập nhật thông tin cá nhân, kỹ năng, kinh nghiệm và học vấn.
- **Ứng tuyển việc làm:** Nộp hồ sơ vào các công việc mong muốn.
- **Quản lý việc làm đã ứng tuyển (Applications):** Theo dõi trạng thái của các đơn ứng tuyển (Đang chờ duyệt, Được chấp nhận, Bị từ chối).
- **Việc làm đã lưu (Saved Jobs):** Lưu lại các công việc quan tâm để xem lại và ứng tuyển sau.
- **Đánh giá nhà tuyển dụng (Review Recruiter):** Viết đánh giá chất lượng về môi trường làm việc hoặc quá trình phỏng vấn của nhà tuyển dụng.
- **Báo cáo nhà tuyển dụng (Report Recruiter):** Gửi báo cáo ẩn danh hoặc công khai lên Admin nếu phát hiện nhà tuyển dụng lừa đảo, hoặc có hành vi không chuẩn mực.

## 4. Phân hệ Nhà tuyển dụng (Recruiter)
Sau khi đăng nhập với vai trò nhà tuyển dụng (cá nhân/doanh nghiệp), người dùng có các quyền hạn:
- **Quản lý Hồ sơ doanh nghiệp (Profile):** Cập nhật thông tin công ty, logo, địa chỉ, mô tả về doanh nghiệp.
- **Quản lý Tin tuyển dụng (Manage Jobs):** 
  - Xem danh sách các bài đăng tuyển dụng của mình.
  - Đóng/Mở trạng thái tuyển dụng.
- **Đăng tin tuyển dụng mới (Save/Add Job):** Tạo và đăng tải một cơ hội việc làm mới lên nền tảng.
- **Quản lý Ứng viên (Candidates):**
  - Xem danh sách sinh viên đã ứng tuyển vào các công việc của mình.
  - Duyệt (Accept) hoặc Từ chối (Reject) hồ sơ của ứng viên.

## 5. Phân hệ Quản trị viên (Admin)
- **Dashboard Tổng quan:** Theo dõi các chỉ số quan trọng, biểu đồ, lượng người dùng hoạt động và báo cáo hệ thống.
- *(Dự kiến/Tích hợp)* Quản lý tài khoản người dùng, quản lý ngành nghề, kiểm duyệt bài đăng, và xử lý các báo cáo từ sinh viên đối với các nhà tuyển dụng vi phạm.

---
