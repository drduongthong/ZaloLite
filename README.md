# Bộ Zalo Lite (Tiết kiệm RAM cho Windows)

Thư mục này chứa 2 ứng dụng độc lập (~190 KB/file, tự biên dịch từ mã nguồn C# mở trong `src\`, không can thiệp hay chỉnh sửa file gốc của Zalo):

## 1. `ZaloLite.exe` — Bản siêu nhẹ dùng hằng ngày (WebView2)
- Bọc trực tiếp `https://chat.zalo.me` bằng engine **Microsoft Edge WebView2** đã có sẵn trên Windows 11 (không nhân đôi 715 MB Electron của Zalo PC).
- Loại bỏ toàn bộ các tiến trình nặng của Zalo PC (`utility-process-sqlite`, `utility-process-media`, `shared-worker.html`, `znotification.html`, `ZaloAttest`, `Qt5`, `OCR`).
- **Các tối ưu tích hợp**:
  - Truyền cờ tiết kiệm RAM cho Chromium: `--enable-low-end-device-mode`, giới hạn V8 heap `--js-flags=--max-old-space-size=256`, giới hạn disk/media cache (32 MB / 16 MB), tắt tính năng nền thừa và mặc định tắt GPU (`--disable-gpu`).
  - Bấm `X` sẽ **ẩn xuống khay hệ thống (System Tray)** thay vì tắt app — vẫn nhận tin nhắn và thông báo.
  - Khi ẩn xuống khay hoặc thu nhỏ, tự động bật **Windows Efficiency Mode (EcoQoS)** và giải phóng RAM (`EmptyWorkingSet`), giữ kết nối nhắn tin ổn định nhưng hạ mạnh RAM vật lý đang chiếm.
  - Chuột phải biểu tượng ở khay hệ thống để: **Giải phóng RAM ngay**, bật/tắt **Chế độ siêu nhẹ (Tắt GPU)**, bật **Khởi động cùng Windows**, hoặc **Xóa Cache (giữ đăng nhập)**.
- **Lưu ý khác biệt với Zalo PC gốc**: dùng nền tảng Zalo Web nên không có gọi video native `ZaloCall.exe`, không có phím chụp màn hình riêng (dùng `Win + Shift + S`), và không lưu CSDL SQLite cục bộ.

## 2. `ZaloPCLite.exe` — Trình chạy tối ưu RAM cho chính bản Zalo PC `26.12.10` gốc
- Dùng khi bạn cần **100% tính năng Zalo PC gốc** (gọi điện/video, chụp màn hình `ZaloCap`, lịch sử SQLite offline, gửi file dung lượng lớn).
- Tự động tìm phiên bản mới nhất trong `%LocalAppData%\Programs\Zalo\Zalo-*\Zalo.exe` (không sửa đổi `Zalo.exe` hay `app.asar`, an toàn tuyệt đối với ASAR integrity & `ZaloAttest`).
- **Các tối ưu tích hợp**:
  - Khởi chạy `Zalo.exe` với các cờ Chromium hợp lệ (không bị `debug-guard.js` chặn): `--enable-low-end-device-mode`, `--disable-gpu`, `--disable-gpu-compositing`, `--renderer-process-limit=2`, giới hạn disk/media cache 32 MB/16 MB, tắt background networking & features thừa.
  - Chạy bộ giám sát nhẹ ở khay hệ thống: khi cửa sổ Zalo PC ở nền hoặc ẩn xuống khay, tự động bật **Windows Efficiency Mode (EcoQoS)** và dọn **Working Set** định kỳ cho toàn bộ tiến trình `Zalo.exe` / `ZaloAttest.exe` (không bóp băng thông `ZaloCall.exe` để giữ ổn định khi gọi). Khi mở lại cửa sổ Zalo, tự khôi phục độ ưu tiên `Normal` để thao tác mượt.
  - Khi bạn thoát hẳn Zalo PC, `ZaloPCLite.exe` tự thoát theo.

## 3. Các tệp tiện ích đi kèm
- `CleanZaloCache.ps1`: Dọn bộ nhớ đệm an toàn (`Cache`, `Code Cache`, `GPUCache`, `DawnCache`, `Crashpad`) của Zalo PC và Zalo Lite — **không xóa tin nhắn hay đăng nhập**. Chạy thử xem dung lượng trước bằng:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\CleanZaloCache.ps1 -WhatIf
  ```
- `CreateDesktopShortcuts.ps1`: Tạo nhanh shortcut **Zalo Lite** và **Zalo PC Lite** ra Desktop.
- `build.ps1`: Biên dịch lại cả 2 file `.exe` từ `src\ZaloLite.cs` và `src\ZaloPCLite.cs` bất kỳ lúc nào.

## Lưu ý cấu hình nâng cao
- File cấu hình được tự tạo tại:
  - `%LocalAppData%\ZaloLite\ZaloLite.ini` (chỉnh `DisableGpu`, `MaxOldSpaceMB`, kích thước cửa sổ)
  - `%LocalAppData%\ZaloPCLite\ZaloPCLite.ini` (chỉnh `DisableGpu`, `AutoOptimize`, `TrimIntervalSeconds`, `ZaloExePath`)
- Nếu muốn gỡ bỏ: chỉ cần xóa thư mục `ZaloLite` này (và xóa `%LocalAppData%\ZaloLite` nếu không dùng dữ liệu đăng nhập WebView2 nữa).
