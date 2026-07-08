# Lịch sử cập nhật code (Changelog)
*Bao gồm các thay đổi từ đầu yêu cầu đến hiện tại liên quan đến tính năng Premium.*

## 1. Khởi tạo Giao diện Premium (Demo)
Tạo thư mục `Pages/Premium` và các file giao diện phục vụ luồng mua gói Premium.
- **[NEW]** `Pages/Premium/Index.cshtml` & `.cshtml.cs`: Giao diện chọn gói dịch vụ (Gói 1 tháng, 3 tháng). Sau đó bổ sung thêm Gói 3 (6 tháng). 
- **[NEW]** `Pages/Premium/Confirm.cshtml` & `.cshtml.cs`: Giao diện xác nhận thông tin đơn hàng và giá tiền theo gói được chọn.
- **[NEW]** `Pages/Premium/Payment.cshtml` & `.cshtml.cs`: Giao diện hiển thị QR Code tĩnh. Ở bản cập nhật sau, đã thêm logic sinh mã `OrderCode` duy nhất dựa theo ID của User (`JOBZ{UserId}{Random}`).
- **[NEW]** `Pages/Premium/Success.cshtml` & `.cshtml.cs`: Giao diện thông báo thành công. Đã sửa lại thành thông báo "Chờ duyệt" và hiển thị mã chuyển khoản thay vì kích hoạt gói ngay lập tức.

## 2. Cập nhật Layout & CSS (UI Tweaks)
- **[MODIFY]** `Pages/Shared/_Layout.cshtml`: 
  - Thêm một nút điều hướng "Premium" (có icon ngôi sao) cho Sinh viên/Người dùng.
  - Thêm một nút điều hướng "Duyệt Premium" vào menu dành riêng cho tài khoản Admin.
- **[MODIFY]** `Pages/Premium/Index.cshtml`: Thay đổi nút thành kiểu outline và thêm UI cho Gói 3 (💎 Tiết kiệm nhất). Đã cập nhật nút thành màu gradient đồng bộ.
- **[MODIFY]** `Pages/Premium/Confirm.cshtml`: Thay đổi nút "Tiến hành Thanh toán" thành màu gradient.
- **[MODIFY]** `Pages/Premium/Payment.cshtml`: Cập nhật QR thật, thông tin TPBank và nút sang màu gradient.

## 3. Cập nhật Database Models
- **[MODIFY]** `Models/User.cs`: Thêm `PremiumPackageId` (int) và `PremiumExpiryDate` (DateTime?).
- **[MODIFY]** `Models/StudentProfile.cs`: Thêm `ProfileViews` (int).
- **[MODIFY]** `Models/JobPost.cs`: Thêm `IsPremiumJob` (bool).
- **[NEW]** `Models/PremiumOrder.cs`: Bảng mới lưu trữ lịch sử giao dịch nạp tiền mua Premium của user với các trường thông tin (OrderCode, Amount, PackageId, Status...).
- **[MODIFY]** `Models/StudentJobZoneContext.cs`: Đã add `DbSet<PremiumOrder>`.

## 4. Triển khai Logic Backend cho các Gói (User)
- **[MODIFY]** `Pages/Jobs/Details.cshtml.cs`: 
  - Ứng tuyển không giới hạn: Thêm code đếm số lượt ứng tuyển trong tháng (giới hạn 3 lần đối với tài khoản Miễn phí). Nếu là Premium thì không giới hạn.
  - Việc làm Premium: Chặn xem thông tin việc làm nếu `IsPremiumJob == true` mà người dùng không có gói Premium.
- **[MODIFY]** `Pages/Recruiter/Candidates.cshtml.cs` & `Candidates.cshtml`: 
  - Ưu tiên hiển thị: Sắp xếp (Order By Descending) đưa các ứng viên có `PremiumPackageId > 0` lên đầu danh sách Nhà tuyển dụng xem.
  - Hiển thị thêm huy hiệu "💎 Premium" bên cạnh tên sinh viên.
- **[MODIFY]** `Pages/Student/Profile.cshtml.cs` & `Profile.cshtml`: 
  - Hiển thị badge 💎 Premium tại Profile cá nhân.
  - Hiển thị số lượt xem hồ sơ (Profile Views) dành riêng cho user có Gói 2 hoặc Gói 3 (`PremiumPackageId >= 2`).

## 5. Triển khai Logic Backend cho Quản trị viên (Admin)
- **[NEW]** `Pages/Admin/PremiumOrders.cshtml` & `.cshtml.cs`: Tạo trang Dashboard dành riêng cho Quản trị viên để quản lý các Yêu cầu nạp Premium.
- Hỗ trợ xem danh sách mã giao dịch (OrderCode), giá tiền, thông tin người nạp.
- Admin có thể bấm nút **Duyệt (Approve)** hoặc **Từ chối (Reject)**. Khi duyệt thành công, hệ thống mới cập nhật `PremiumPackageId` cho User. Mặc định chỉ có 1 giao dịch Pending cho mỗi người dùng để tránh Spam.
