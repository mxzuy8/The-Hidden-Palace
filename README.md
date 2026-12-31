hông tin dự án
- Tên đề tài: Xây dựng trò chơi 2D phiêu lưu khám phá và giải đố The Hidden Palace sử dụng Unity Engine.
- Engine: Unity 6.6 (6000.6.9f1)
- Ngôn ngữ: C#
- Input: Unity Input System
- Nền tảng mục tiêu: Windows PC
- Đồ họa: 2D Pixel Art
Mở dự án
1. Cài Unity Hub và Unity Editor phiên bản 6.6 (6000.6.9f1).
2. Clone repository về máy.
3. Trong Unity Hub, chọn Add / Open project và trỏ đến thư mục dự án.
4. Mở Scene Testsence để chạy luồng bản đồ/khởi đầu.
5. Mở File > Build Profiles và xác nhận hai Scene Testsence và Puzzle01Scene có trong danh sách Scenes.
6. Nhấn Play trong Unity Editor để kiểm tra bản mẫu.
Điều khiển
Phím	Chức năng
W / A / S / D	Di chuyển nhân vật
E	Tương tác với NPC, mở rương, vào Puzzle01Scene khi đứng trong vùng tương tác
C	Nhặt vật phẩm khi đứng trong vùng Trigger
O	Mở/đóng Inventory (hiện đã cấu hình trong Testsence; giao diện Inventory sau khi chuyển sang Puzzle01Scene còn là hạng mục cần hoàn thiện)
B	Quay từ Puzzle01Scene về Testsence
Các luồng đã triển khai trong bản mẫu
- Player movement, animation và va chạm 2D.
- NPC interaction, danh sách nhiệm vụ và Quest Tracker.
- Thu thập ghi chép và item bằng phím C.
- Rương mật mã dùng mã 3142.
- Chuyển từ Testsence sang Puzzle01Scene và quay lại, khôi phục vị trí Player.
- Puzzle đẩy bốn khối đá vào bốn vị trí đích; rương cuối xuất hiện khi đủ 4/4.
- Mở FinalChest bằng E; cổ vật Tâm Quang xuất hiện với hiệu ứng bay lên/đáp xuống và được nhặt bằng C.
