\# ASP-CORE – Movie Store



\## 1. Giới thiệu

ASP-CORE là dự án xây dựng website cửa hàng phim trực tuyến bằng ASP.NET Core MVC. Website cho phép người dùng xem danh sách phim, tìm hiểu thông tin sản phẩm, quản lý giỏ hàng và thực hiện đặt hàng.



\## 2. Công nghệ sử dụng

\- ASP.NET Core MVC (.NET 10)

\- C#

\- Entity Framework Core

\- Microsoft SQL Server

\- ASP.NET Core Identity

\- Bootstrap

\- HTML, CSS, JavaScript

\- Newtonsoft.Json

\- Gmail SMTP



\## 3. Chức năng chính



\### Quản lý sản phẩm phim

\- Hiển thị danh sách phim.

\- Thêm, xem, chỉnh sửa và xóa phim.

\- Tải ảnh minh họa cho phim.

\- Quản lý tên phim, mô tả, ngày phát hành, thể loại, giá và đánh giá.



\### Quản lý thể loại

\- Thêm, xem, chỉnh sửa và xóa thể loại phim.

\- Liên kết phim với thể loại tương ứng.



\### Giỏ hàng

\- Thêm phim vào giỏ hàng.

\- Cập nhật và xóa sản phẩm khỏi giỏ.

\- Lưu thông tin giỏ hàng bằng Session.



\### Đặt hàng

\- Nhập thông tin người nhận.

\- Lưu hóa đơn và chi tiết hóa đơn vào cơ sở dữ liệu.

\- Lưu thông tin giao hàng.

\- Gửi email thông báo đơn hàng qua Gmail SMTP.



\### Tài khoản

\- Đăng ký, đăng nhập và quản lý tài khoản bằng ASP.NET Core Identity.



\## 4. Cấu trúc thư mục



ASP-CORE/

\- README.md

\- SourceCode/

&#x20; - 31241027960\_LeBaoNgoc/

\- Report/

\- images/



\## 5. Cấu hình và chạy dự án



\### Yêu cầu

\- Cài đặt .NET 10 SDK.

\- Có SQL Server và cơ sở dữ liệu phù hợp.

\- Có Gmail App Password nếu muốn sử dụng chức năng gửi email.



\### Các bước thực hiện

1\. Mở thư mục `SourceCode/31241027960\_LeBaoNgoc`.

2\. Sao chép `appsettings.example.json` thành `appsettings.json`.

3\. Cập nhật chuỗi kết nối SQL Server và thông tin Gmail trong file cấu hình cá nhân.

4\. Mở Terminal tại thư mục dự án và chạy:



```bash

dotnet restore

dotnet ef database update

dotnet run

```



5\. Truy cập địa chỉ localhost được hiển thị trong Terminal.



\*\*Lưu ý bảo mật:\*\* Không đưa mật khẩu SQL Server, Gmail App Password hoặc thông tin đăng nhập cá nhân lên GitHub. File `appsettings.json` thực tế không được chia sẻ trong repository.



\## 6. Thư mục tài liệu

\- `Report/`: Báo cáo bài tập cá nhân.

\- `images/`: Hình ảnh minh chứng quá trình thực hiện và giao diện website.

