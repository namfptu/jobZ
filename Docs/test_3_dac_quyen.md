# Hướng dẫn Test Đặc quyền Premium

Dưới đây là kịch bản (test case) chi tiết để nghiệm thu 3 đặc quyền (tính năng) cốt lõi của các gói Premium đã được triển khai trên hệ thống JobZ.

---

## 1. Đặc quyền: Ứng tuyển không giới hạn
> **Quy tắc:** Tài khoản miễn phí (Free) bị giới hạn tối đa 3 lần ứng tuyển mỗi tháng. Tài khoản Premium (bất kỳ gói nào) được phép ứng tuyển vô hạn.

**Cách test:**
1. Đăng nhập vào một tài khoản **Sinh viên Miễn phí**.
2. Tìm 3 công việc bất kỳ trên trang chủ và bấm "Ứng tuyển ngay". Hệ thống sẽ cho phép thành công.
3. Đến **công việc thứ 4**, bấm "Ứng tuyển ngay".
4. **Kết quả:** Hệ thống sẽ chặn lại, báo lỗi màu đỏ và yêu cầu nâng cấp Premium.
5. Đăng nhập vào một tài khoản **Sinh viên Premium** (Gói 1, 2, hoặc 3).
6. Ứng tuyển liên tục vào 4, 5 công việc.
7. **Kết quả:** Tất cả đều thành công, không bị giới hạn.

---

## 2. Đặc quyền: Việc làm dành riêng cho Premium
> **Quy tắc:** Các tin tuyển dụng "chất lượng cao" (được Admin hoặc Nhà tuyển dụng gắn cờ `IsPremiumJob = true` trong Database) sẽ cấm người dùng miễn phí xem chi tiết.

**Cách test:**
1. Mở Database (SSMS), vào bảng `JobPosts`. Chọn một công việc bất kỳ và sửa cột `IsPremiumJob` thành `True` (hoặc `1`).
2. Đăng nhập tài khoản **Sinh viên Miễn phí**.
3. Ra trang chủ, tìm đến công việc vừa sửa, bấm vào xem chi tiết.
4. **Kết quả:** Trình duyệt lập tức đá văng về trang Giới thiệu Premium kèm thông báo chặn.
5. Đăng nhập tài khoản **Sinh viên Premium**.
6. Bấm xem chi tiết lại công việc đó.
7. **Kết quả:** Vào xem được nội dung chi tiết và ứng tuyển bình thường.

---

## 3. Đặc quyền: Ưu tiên hiển thị & Huy hiệu Kim Cương (💎)
> **Quy tắc:** Khi Nhà tuyển dụng xem danh sách ứng viên nộp CV, hệ thống tự động đẩy các ứng viên có Premium lên Top đầu, kèm theo Huy hiệu nổi bật.

**Cách test:**
1. Dùng tài khoản **Sinh viên Premium** ứng tuyển vào Công việc A.
2. Sau đó, dùng tài khoản **Sinh viên Miễn phí** ứng tuyển vào **cùng Công việc A** đó (Miễn phí nộp sau Premium).
3. Đăng xuất. Đăng nhập bằng tài khoản **Nhà tuyển dụng** (chủ nhân của Công việc A).
4. Vào Menu: `Quản Lý Tin` -> `Ứng Viên` (hoặc trang chi tiết công việc để xem người nộp).
5. **Kết quả:**
   - Dù nộp sau, **Sinh viên Premium** vẫn nằm trên cùng danh sách.
   - Ngay cạnh tên Sinh viên Premium có một **Huy hiệu "💎 Premium"** màu vàng. Sinh viên miễn phí thì không có.

---

*(Ngoài ra, đối với các Gói cao hơn như Gói 3 Tháng và Gói 6 Tháng, người dùng còn được mở khóa thêm một huy hiệu phụ ở trang Hồ Sơ Cá Nhân: **"👁️ Thống kê số lượt xem hồ sơ"**).*
