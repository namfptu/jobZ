# Hướng dẫn Kiểm thử (Test) Tính năng Premium

Tài liệu này hướng dẫn chi tiết cách kiểm thử (test) các quyền lợi thực tế của 3 gói Premium dành cho tài khoản Sinh viên và Quản trị viên (Admin).

> [!NOTE]
> **Quy định các Gói Premium trong hệ thống:**
> - `PackageId = 0`: Miễn phí
> - `PackageId = 1`: Gói 1 tháng (Premium 1 tháng)
> - `PackageId = 2`: Gói 3 tháng (Premium 3 tháng)
> - `PackageId = 3`: Gói 6 tháng (Premium 6 tháng)

---

## 1. Test Luồng Mua và Duyệt Đơn Hàng

### Bước 1.1: Tạo yêu cầu mua gói (Tài khoản Sinh viên)
1. Đăng nhập bằng tài khoản Sinh viên (Ví dụ Sinh viên A).
2. Chọn menu **Premium** (có hình ngôi sao) ở thanh điều hướng.
3. Bấm **Chọn gói** (Ví dụ chọn Gói 3 tháng).
4. Xác nhận đơn hàng và bấm **Tiến hành Thanh toán**.
5. Giao diện quét mã QR hiện ra. Để ý phần Nội dung chuyển khoản (Ví dụ: `JOBZ12345`). Bấm **Tôi đã thanh toán**.
6. Hệ thống chuyển sang trang **Chờ duyệt**, đơn hàng của Sinh viên A hiện đang ở trạng thái `Pending`.

> [!IMPORTANT]
> **Anti-spam Test:** Ngay tại trang Chờ duyệt, hãy thử F5 (tải lại trang) nhiều lần. Hệ thống sẽ không tạo thêm đơn hàng rác nào mới, mà chỉ cập nhật lại đơn cũ. Sinh viên A chỉ có duy nhất 1 đơn Pending.

### Bước 1.2: Duyệt yêu cầu (Tài khoản Admin)
1. Đăng xuất khỏi Sinh viên A, đăng nhập bằng tài khoản **Admin**.
2. Trên thanh menu, chọn **Duyệt Premium**.
3. Bạn sẽ thấy danh sách giao dịch. Đơn hàng của Sinh viên A sẽ hiện ở đầu bảng với trạng thái `Chờ duyệt` và mã `JOBZ12345`.
4. Bấm nút **Duyệt**. (Đồng nghĩa với việc Admin đã check tài khoản ngân hàng và thấy tiền vào).
5. Lúc này, Sinh viên A chính thức được nâng cấp Premium.

---

## 2. Test Quyền Lợi "Ứng tuyển không giới hạn"

> [!TIP]
> **Logic:** Tài khoản Miễn phí chỉ được ứng tuyển tối đa 3 công việc/tháng. Tài khoản Premium được ứng tuyển thoải mái.

1. **Test Miễn phí:** Đăng nhập 1 tài khoản Sinh viên B (chưa mua Premium). Tìm 3 công việc bất kỳ và ứng tuyển. Đến công việc thứ 4, khi bấm Ứng tuyển, hệ thống sẽ báo lỗi màu đỏ bắt nâng cấp Premium.
2. **Test Premium:** Đăng nhập Sinh viên A (vừa được duyệt Premium). Ứng tuyển vào 4, 5, hoặc 10 công việc bất kỳ. Hệ thống báo ứng tuyển thành công, không bị chặn.

---

## 3. Test Quyền Lợi "Ưu tiên hiển thị & Huy hiệu 💎"

> [!TIP]
> **Logic:** Nhà tuyển dụng xem danh sách ứng viên thì những ai có Premium sẽ được đẩy lên trên cùng, kèm theo huy hiệu màu vàng.

1. **Chuẩn bị:** Dùng tài khoản Sinh viên A (Premium) ứng tuyển vào Công việc X. Tiếp theo, dùng tài khoản Sinh viên B (Miễn phí) ứng tuyển vào **cùng Công việc X** đó.
2. **Kiểm tra:** Đăng nhập bằng tài khoản Nhà tuyển dụng (người đã tạo ra Công việc X).
3. Truy cập **Quản Lý Tin -> Ứng Viên** của Công việc X.
4. **Kết quả:** Hồ sơ của Sinh viên A sẽ nằm bên trên Sinh viên B. Ngay cạnh tên Sinh viên A sẽ có huy hiệu **"💎 Premium"**.

---

## 4. Test Quyền Lợi "Mở khóa Việc làm Premium"

> [!TIP]
> **Logic:** Các việc làm dành riêng cho Premium (Được Admin set cờ `IsPremiumJob = true`) sẽ chặn người dùng miễn phí.

1. **Chuẩn bị:** Vào SQL Server / Database, tìm bảng `JobPosts` và đổi tay cột `IsPremiumJob` của một tin bất kỳ thành `True` (hoặc `1`).
2. **Test Miễn phí:** Dùng Sinh viên B bấm vào xem tin đó. Hệ thống sẽ chặn lại và đẩy sang trang giới thiệu Nâng cấp Premium.
3. **Test Premium:** Dùng Sinh viên A bấm vào xem tin đó. Hệ thống cho phép xem chi tiết và ứng tuyển bình thường.

---

## 5. Test Quyền Lợi "Thống kê lượt xem hồ sơ"

> [!WARNING]
> **Logic:** Quyền lợi này chỉ mở khóa cho **Gói 3 tháng** (PackageId = 2) và **Gói 6 tháng** (PackageId = 3). Gói 1 tháng và Miễn phí không có.

1. Dùng tài khoản Sinh viên A (đã mua gói 3 tháng hoặc 6 tháng) đăng nhập.
2. Bấm vào **Hồ Sơ Cá Nhân** trên góc phải.
3. **Kết quả:** Ngay dưới Tên sinh viên, cạnh mác Sinh viên, sẽ có một huy hiệu màu xanh dương: **"👁️ 0 lượt xem hồ sơ"**. 
4. Nếu Sinh viên A đang xài Gói 1 tháng, huy hiệu này sẽ bị ẩn đi.
