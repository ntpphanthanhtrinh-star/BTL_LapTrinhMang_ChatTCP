# Ứng dụng Chat Client – Server (TCP/IP) 💬

Đồ án môn học **Lập trình mạng**, xây dựng một ứng dụng trò chuyện trực tuyến qua mạng nội bộ (LAN) sử dụng mô hình Client - Server với giao thức TCP/IP.

## 🚀 Các tính năng chính

### Phía Server
* Khởi động và lắng nghe kết nối trên Port chỉ định (Port 5000).
* Quản lý danh sách các Client đang Online theo thời gian thực.
* Chuyển tiếp (Broadcast) tin nhắn đến tất cả các Client trong phòng chat.
* Cơ chế xử lý đa luồng (Multi-threading) giúp phục vụ nhiều Client cùng lúc mà không bị treo giao diện.

### Phía Client
* Kết nối đến Server thông qua địa chỉ IP (hỗ trợ môi trường LAN).
* Giao thức định danh người dùng tuỳ biến (`USER:tên_người_dùng`).
* Gửi và nhận tin nhắn theo thời gian thực nhờ sử dụng luồng (Thread) chạy ngầm độc lập.
* Cập nhật giao diện an toàn luồng (Thread-safe UI) với hàm `Invoke`.

## 🛠️ Công nghệ sử dụng
* **Ngôn ngữ:** C# 
* **Giao diện:** Windows Forms (WinForms)
* **Thư viện cốt lõi:** `System.Net.Sockets`, `System.Threading`
* **Giao thức mạng:** TCP (Transmission Control Protocol)

## ⚙️ Hướng dẫn cài đặt và chạy thử
1. Clone hoặc tải Repository này về máy.
2. Mở file `BTL_LapTrinhMang_ChatTCP.sln` bằng Visual Studio.
3. Bấm chuột phải vào project **ChatServer** -> Chọn `Set as Startup Project`.
4. Bấm **Start** (F5) để chạy Server trước, sau đó bấm nút **Khởi động Server**.
5. Bấm chuột phải vào project **ChatClient** -> Chọn `Debug` -> `Start new instance`. (Có thể mở nhiều Client cùng lúc để test chức năng chat nhóm).
6. Nhập tên và bấm **Kết nối** ở từng cửa sổ Client để bắt đầu chat.

## 📝 Định hướng phát triển tương lai
* Bổ sung tính năng gửi và nhận file chia nhỏ (Chunked File Transfer) qua NetworkStream.
* Lưu trữ lịch sử tin nhắn bằng Database (SQL Server / SQLite).
* Thêm chức năng chat riêng tư (Private Message) giữa 2 Client.
