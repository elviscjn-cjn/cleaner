<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <strong>Tiếng Việt</strong> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Trình quản lý tác vụ Windows có thể dọn sạch ứng dụng rồi gọi lại các phần mềm chạy nền quen dùng chỉ với một cú nhấp.**

cleaner là trình quản lý tác vụ Windows gọn nhẹ được viết bằng C# và WPF. Bên cạnh việc xem và kết thúc tiến trình, công cụ này còn có thể đóng hàng loạt phần mềm không cần thiết theo danh sách trắng (whitelist) chỉ bằng một cú nhấp, dọn sạch phiên làm việc trước khi tắt máy, và sau khi dọn dẹp sẽ khởi chạy lại đồng loạt các tiện ích thường trực trên khay hệ thống (bộ gõ, chụp màn hình, dịch thuật, điều khiển âm lượng, v.v.), giúp bạn không phải mất công mở thủ công từng cái một.

## Xem trước giao diện

| Giao diện chính (Tối) | Giao diện chính (Sáng) |
| :---: | :---: |
| ![Giao diện chính tối](images/main-dark.png) | ![Giao diện chính sáng](images/main-light.png) |

| Giao diện tiếng Anh | Hộp thoại nguồn & dọn dẹp | Menu nhanh khay hệ thống |
| :---: | :---: | :---: |
| ![Giao diện tiếng Anh](images/main-en.png) | ![Hộp thoại nguồn](images/power-dialog.png) | ![Menu khay hệ thống](images/tray-menu.png) |

## Tính năng nổi bật

- **Giám sát tiến trình đang chạy**: Hiển thị các tiến trình trong phiên hiện tại được gộp theo tên phần mềm (có thể mở rộng), kèm tiêu đề cửa sổ, PID, tỷ lệ CPU, mức sử dụng bộ nhớ vật lý và trạng thái bảo vệ; nhấp vào tiêu đề cột để sắp xếp theo bộ nhớ, CPU, PID hoặc trạng thái. Hỗ trợ tìm kiếm theo thời gian thực (`Ctrl+F`), lọc theo trạng thái, kéo chuột trái để chọn nhiều mục, nhấp đúp để thêm hoặc gỡ nhanh khỏi danh sách trắng, menu chuột phải (kết thúc tiến trình, thêm/gỡ khỏi danh sách trắng / danh sách giữ lại khi dọn sâu / bảo vệ hệ thống, sao chép thông tin tiến trình, mở vị trí tệp), nhấn `Delete` để kết thúc mục đã chọn (hỗ trợ hoàn tác nhanh bằng cách khởi chạy lại qua thanh thông báo sau khi dọn) và `F5` để làm mới.
- **Dọn dẹp một nhấp**: Đóng toàn bộ phần mềm không nằm trong danh sách trắng và danh sách bảo vệ hệ thống chỉ với một cú nhấp. Có thể chuyển đổi giữa chế độ "Ưu tiên đóng nhẹ nhàng → buộc dừng khi quá thời gian chờ" (giới hạn chờ tùy chỉnh 500–4000 ms) và "Buộc dừng ngay lập tức", đồng thời hỗ trợ đóng kèm tất cả cửa sổ thư mục File Explorer (không khởi động lại thanh tác vụ) và hiện hộp thoại xem trước xác nhận trước khi dọn, sau khi dọn xong sẽ hiển thị tổng dung lượng bộ nhớ được giải phóng.
- **Dọn dẹp sâu**: Chỉ giữ lại các ứng dụng trong "Danh sách giữ lại khi dọn sâu" và các tiến trình lõi được hệ thống bảo vệ (cũng có thể chuyển sang dùng danh sách trắng thông thường), phù hợp để giải phóng bộ nhớ hoặc dọn sạch trước khi tắt máy.
- **Khôi phục phần mềm thường trực**: Lần lượt khởi chạy âm thầm các phần mềm thường trực đã bật nhưng hiện chưa chạy theo "Danh sách khôi phục phần mềm thường trực", hỗ trợ di chuyển lên/xuống để điều chỉnh thứ tự khôi phục, thiết lập độ trễ khởi chạy lệch nhịp (0 / 300 / 800 / 1500 ms), và thông báo rõ phần mềm cùng nguyên nhân nếu khởi chạy thất bại; hỗ trợ cả tệp `.exe` thông thường (có thể kèm tham số khởi chạy) lẫn ứng dụng UWP (`shell:AppsFolder\...`).
- **Hộp thoại dọn dẹp & nguồn**: Hỗ trợ tắt máy hoặc khởi động lại sau khi dọn dẹp theo chính sách đã đặt, đồng thời có lối vào tắt máy/khởi động lại trực tiếp không cần dọn. Cho phép tùy chỉnh chế độ dọn trước khi tắt máy (Dọn sâu / Dọn một nhấp / Chỉ đóng thư mục / Không dọn), thời gian đếm ngược đệm (0 / 3 / 5 / 10 giây, có thể hủy hoặc thực thi ngay bất kỳ lúc nào), thời gian chờ ghi dữ liệu xuống ổ đĩa sau khi dọn (0 / 450 / 1000 / 2000 ms) và tùy chọn kèm tham số buộc dừng `/f`.
- **Danh sách trắng & chống đóng nhầm**:
  - Danh sách trắng, danh sách giữ lại khi dọn sâu và danh sách bảo vệ lõi hệ thống đều hỗ trợ ký tự đại diện `*` và `?`, cho phép bật/tắt từng quy tắc, duyệt chọn để nhập `.exe`, nhấp đúp để chỉnh sửa, xóa hàng loạt và khôi phục mặc định; mọi thay đổi được đồng bộ tức thì vào các tệp `.txt` cùng thư mục.
  - 11 tiến trình lõi chống màn hình xanh (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` và chính `cleaner`) được khóa bảo vệ cố định ở mức nhân và sẽ không bao giờ bị kết thúc ở bất kỳ chế độ nào.
- **Khay hệ thống, phím tắt toàn cục & menu chuột phải màn hình nền**: Hỗ trợ thu nhỏ xuống khay hệ thống khi đóng cửa sổ, khởi động âm thầm cùng Windows vào khay hệ thống, 5 tổ hợp phím tắt toàn cục tùy chọn cho dọn dẹp một nhấp, và thêm lối tắt "Dọn dẹp sâu" vào menu chuột phải trên vùng trống của màn hình nền Windows.
- **Gọn nhẹ & hiệu ứng chuyển động**: Tự động tạm dừng làm mới, tạm ngưng hoạt ảnh và thu hồi bộ nhớ nhàn rỗi khi cửa sổ thu nhỏ hoặc ẩn xuống khay hệ thống; tích hợp sẵn chủ đề tối và sáng (chuyển mượt với `Ctrl+T`, mặc định theo hệ thống) cùng giao diện song ngữ tiếng Trung giản thể/tiếng Anh (mặc định theo ngôn ngữ hệ thống, có thể chuyển trong cài đặt và lưu vào `cleaner.ini`).

### Tham số dòng lệnh

| Tham số | Chức năng |
| --- | --- |
| `--clean` / `-s` | Chạy dọn dẹp một nhấp không giao diện, hoàn tất sẽ hiện thông báo ở khay hệ thống |
| `--deepclean` / `--deep` | Chạy dọn dẹp sâu không giao diện |
| `--autostart` / `--tray` | Khởi chạy và ẩn ngay xuống khay hệ thống |
| `--theme Light\|Dark` | Chỉ định tạm thời chủ đề sáng hoặc tối |
| `--lang zh\|en` | Chỉ định tạm thời giao diện tiếng Trung hoặc tiếng Anh |

## Cách biên dịch

Môi trường chạy và biên dịch: Windows 10 / 11, chỉ cần .NET Framework 4.x có sẵn trong hệ thống, không cần cài đặt Visual Studio.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Tệp lệnh sẽ gọi `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` để tạo ra `cleaner.exe` tại thư mục gốc của kho mã nguồn. Nếu thiếu tệp biểu tượng `src\app.ico`, tập lệnh sẽ tự động chạy `src\generate_logo.ps1` để tạo trước.

## Tệp dữ liệu

cleaner sẽ đọc và ghi các tệp cấu hình cá nhân sau trong cùng thư mục với tệp thực thi (đã được thêm vào `.gitignore`, không bị commit lên kho mã nguồn):

| Tệp | Mục đích |
| --- | --- |
| `cleaner.ini` | Cài đặt phần mềm (chủ đề, ngôn ngữ, phím tắt, chính sách dọn dẹp & tắt máy, v.v.) |
| `白名单.txt` | Quy tắc phần mềm được giữ lại khi dọn dẹp một nhấp |
| `深度保留名单.txt` | Quy tắc phần mềm được giữ lại khi dọn dẹp sâu |
| `系统保护名单.txt` | Quy tắc bảo vệ hệ thống có thể tùy chỉnh |
| `常驻恢复清单.txt` | Danh sách phần mềm thường trực cần khôi phục; xem mẫu định dạng tại [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Nhật ký lỗi ghi lại khi khởi chạy thất bại |

Trong lần chạy đầu tiên, các tệp danh sách sẽ tự động được tạo theo mẫu mặc định tích hợp sẵn.

> Nâng cấp từ phiên bản cũ "进程与软件清理管家": Trong lần chạy đầu tiên, tệp cũ `清理管家配置.ini` sẽ tự động được sao chép thành `cleaner.ini` (giữ nguyên tệp cũ), các tệp danh sách vẫn dùng tên gốc nên không cần di chuyển; khi bật/tắt "Tự khởi động cùng hệ thống" hoặc "Menu chuột phải màn hình nền" trong phiên bản mới, các mục Registry còn sót lại từ phiên bản cũ cũng sẽ được dọn sạch kèm theo.

## Giấy phép

Copyright (C) 2026 Elvis

Dự án này được phát hành mã nguồn mở theo giấy phép [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): bạn có thể tự do sử dụng, chỉnh sửa và phân phối lại, nhưng khi phát hành phiên bản đã chỉnh sửa, bạn bắt buộc phải công khai toàn bộ mã nguồn theo cùng giấy phép GPL-3.0.
