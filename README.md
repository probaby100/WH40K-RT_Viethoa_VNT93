# Việt Hóa Warhammer 40,000: Rogue Trader (Bản 50% & Bản 100% — Gói Mod UMM)

> **Dịch bởi AI - Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.**

---

## 1. Giới thiệu tổng quan
Đây là bộ Việt hóa hoàn chỉnh (**77.691 / 77.691** chuỗi văn bản — đạt **100%** toàn bộ cốt truyện chính, 3 bản mở rộng **DLC1 *Void Shadows***, **DLC2 *Lex Imperialis***, **DLC3 *The Infinite Museion***, giao diện, kỹ năng, vật phẩm và bách khoa toàn thư) dành cho tựa game nhập vai chiến thuật ***Warhammer 40,000: Rogue Trader***.

### Điểm nổi bật của kiến trúc nạp trực tiếp (Không dùng file `.exe`):
- **An toàn tuyệt đối — Không chứa bất kỳ tệp `.exe` hay tệp nén lồng nhau nào:** Sử dụng cơ chế nạp đường dẫn tương đối (*Relative Path*) của **UnityDoorstop** (`winhttp.dll` + `doorstop_config.ini`) kết hợp thư viện **Unity Mod Manager** bản giao diện tiếng Việt ngoại tuyến (100% Offline, tự động nhường quyền sạch sẽ với trình Mod tích hợp của Owlcat).
- **Tương thích bền vững các bản cập nhật game (`1.6.x+` trên Steam, GOG, Epic Games):** Nạp trực tiếp vào RAM qua Harmony, **không chỉnh sửa hay ghi đè bất kỳ tệp gốc nào của game** (`Code.dll`, `sharedassets0.assets`, `Bundles`, `StreamingAssets/Localization/enGB.json` đều giữ nguyên bản gốc 100%).
- **Tách bạch 2 thư mục Mod độc lập trong `Mods/` (tự động chống xung đột):**
  - **`Mods/VietHoa_100/` (Bản Dịch 100% — Mặc định kích hoạt):** Việt hóa trọn vẹn cốt truyện, hội thoại, kỹ năng, Học thuyết (*Archetype*), trang bị và địa danh khắp Vùng Koronus sang văn phong tự nhiên, dễ hiểu.
  - **`Mods/VietHoa_50/` (Bản Dịch 50%):** Việt hóa tự nhiên cốt truyện & hội thoại, giữ nguyên tên *Archetype*, *Origin*, *Skill*, *Talent*, trang bị và địa danh tiếng Anh để tiện đối chiếu Wiki / hướng dẫn xây dựng nhân vật (*build*).
  - **Cơ chế tự động loại trừ thông minh:** Mặc định khi chép cả 2 thư mục, game tự bật `VietHoa_100` (không nạp chồng `VietHoa_50`). Nếu bạn tích bật `VietHoa_50` trong bảng `Ctrl + F10`, `VietHoa_100` sẽ tự động tắt ngay lập tức; hoặc nếu bạn xóa hẳn thư mục `Mods/VietHoa_100/`, game sẽ tự động kích hoạt `VietHoa_50` ngay từ lúc khởi động!
- **Tự động hoạt động ngay trên ngôn ngữ mặc định (English):** Không cần vào *Settings* chuyển đổi sang ngôn ngữ khác, giữ nguyên trọn vẹn lồng tiếng Anh gốc.
- **Trọn vẹn hình ảnh & phông chữ Unity 6:** Tự động đồng bộ **53 bộ phông chữ SDFAA tiếng Việt** độ phân giải cao (đã tinh chỉnh thẩm mỹ dấu tiếng Việt, chữ `đ` và mũ `â/ê/ô`), bộ đôi Logo khởi động + hiệu ứng nhiễu sóng CRT phong cách *Rogue Trader* và thông báo chào mừng trên bảng *Cogitator* ở Menu chính.

---

## 2. Cấu trúc thư mục dự án
- 📄 **`README.md`**: Tài liệu hướng dẫn cài đặt, sử dụng & thông tin bản quyền bạn đang đọc.
- 📁 **`Viet_Hoa_UMM/`**: Thư mục chứa trọn bộ tệp cài đặt Việt hóa sẵn sàng chép thẳng vào thư mục gốc của game (gồm `winhttp.dll`, `doorstop_config.ini`, `WH40KRT_Data/Managed/UnityModManager/...`, `Mods/VietHoa_100/`, `Mods/VietHoa_50/`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`).
- 📁 **`Tai_Lieu_Tra_Cuu/`**: Chứa bảng Excel tra cứu đối chiếu thuật ngữ Anh - Việt (`TRA_CUU_THUAT_NGU_ROGUE_TRADER.xlsx`), từ điển JSON (`THU_VIEN_THUAT_NGU.json`), quy chuẩn dịch thuật (`HUONG_DAN_DICH_THUAT.md`) và trọn bộ mã nguồn mở C# (`Ma_Nguon_CSharp/`).

---

## 3. Hướng dẫn cài đặt (Chép đè thẳng — Không cần chạy `.exe`)

### Cách 1: Dành cho mọi người chơi (Chưa cài sẵn UMM)
1. Mở thư mục gốc cài đặt game ***Warhammer 40,000: Rogue Trader*** (thư mục có chứa tệp **`WH40KRT.exe`** và thư mục **`WH40KRT_Data`**).
2. Mở thư mục **`Viet_Hoa_UMM/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `WH40KRT_Data`, `Mods`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`) rồi chép đè thẳng vào cạnh tệp **`WH40KRT.exe`**.
3. Khởi động **`WH40KRT.exe`** (hoặc bấm *Play* trên Steam / GOG / Epic) và thưởng thức ngay!
   - *(Mẹo tùy chọn)*: Nếu bạn chỉ muốn dùng cố định **Bản 50%** ngay từ đầu, chỉ cần xóa thư mục `Mods/VietHoa_100/` đi (hoặc chuyển đổi trực tiếp trong game bằng phím **`Ctrl + F10`**).

### Cách 2: Dành cho người chơi đã cài sẵn Unity Mod Manager (Doorstop) từ trước
- Chỉ cần chép thư mục **`Mods/VietHoa_100`** và/hoặc **`Mods/VietHoa_50`** (bên trong `Viet_Hoa_UMM/Mods/`) vào thư mục `<Thư mục game>/Mods/` (hoặc `%AppData%\..\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\` nếu bạn dùng trình UMM nội bộ của Owlcat).

### Cách gỡ bỏ (trở về nguyên bản 100%)
- Chỉ cần xóa `winhttp.dll`, `doorstop_config.ini`, thư mục `WH40KRT_Data/Managed/UnityModManager` cùng `Mods/VietHoa_100`, `Mods/VietHoa_50` — game trở về nguyên gốc ngay lập tức vì không có bất kỳ tệp gốc nào của game bị sửa đổi.

---

## 4. Phím tắt tùy chỉnh trong Game (`Ctrl + F10`)
Khi đang ở trong game (tại Menu chính hoặc bất kỳ lúc nào đang chơi):
- Nhấn tổ hợp phím **`Ctrl + F10`** để mở bảng điều khiển **Unity Mod Manager** (giao diện tiếng Việt).
- Bạn sẽ thấy 2 mục rõ ràng trên danh sách Mod:
  - **`Việt Hóa Warhammer 40K: Rogue Trader - Bản 100% (Thuần Việt trọn vẹn - VNT93)`**
  - **`Việt Hóa Warhammer 40K: Rogue Trader - Bản 50% (Giữ thuật ngữ tiếng Anh - VNT93)`**
- Tích bật bản nào thì bản còn lại sẽ **tự động tắt** để tránh xung đột, đồng thời bạn có thể bật/tắt tùy ý **Logo khởi động Việt hóa** hoặc **Thông báo chào mừng trên bảng Cogitator ở Menu chính**, rồi bấm **`Lưu cấu hình`** để ghi nhớ cho những lần mở sau.
- *(Lưu ý khi chuyển đổi nóng trong game)*: Khung thông báo Menu chính và các chuỗi tra cứu mới sẽ đổi ngay lập tức; các cửa sổ giao diện đang mở sẵn (như Hành trang, Bảng Nhân vật, Nhật ký Nhiệm vụ...) sẽ cập nhật đầy đủ sang bản dịch mới ngay khi bạn đóng/mở lại cửa sổ đó hoặc chuyển cảnh.

---

## 5. Thông tin Bản quyền Mã nguồn mở & Ghi công (Credits / Attribution)
- **Bản dịch tiếng Việt & Tùy biến kỹ thuật:** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (Mã nguồn C# của Mod và hướng dẫn biên dịch đính kèm công khai tại `Tai_Lieu_Tra_Cuu/Ma_Nguon_CSharp/`).
- **Unity Mod Manager (MIT License):** Bao gồm thư viện runtime **Unity Mod Manager** (`Copyright (c) 2018 newman55`, nguồn gốc: `https://github.com/newman55/unity-mod-manager`) đã được tùy biến giao diện tiếng Việt, tương thích `Code.dll` của *Rogue Trader* và tắt hoàn toàn kết nối mạng ngoại tuyến, phân phối hợp lệ theo **Giấy phép MIT** (kèm nguyên vẹn tệp `LICENSE` của `newman55` và `THIRD_PARTY_NOTICES.txt`).
- **UnityDoorstop (CC0 / Public Domain):** Bao gồm thư viện nạp `winhttp.dll` từ dự án mã nguồn mở **UnityDoorstop** của **NeighTools** (`https://github.com/NeighTools/UnityDoorstop`).
- **Harmony (MIT License) & dnlib (MIT License):** Bởi Andreas Pardeike (`pardeike/Harmony`) và `0xd4d/dnlib`.

### Mẫu thông tin Credit để dán lên trang mô tả NexusMods (Description / Credits):
> **Credits & Open-Source License Notice:**
> - **Vietnamese Localization:** Translated with AI assistance, edited and curated by **VNT93** (100% Free Localization). C# mod source code and build instructions are included in `Tai_Lieu_Tra_Cuu/Ma_Nguon_CSharp/`.
> - **Drop-in Runtime Loader (No `.exe` Executables / 100% Offline):** Includes **UnityDoorstop** (`winhttp.dll` by NeighTools, Public Domain / CC0) and a Vietnamese-localized runtime library of **Unity Mod Manager** by **newman55** (`https://github.com/newman55/unity-mod-manager`), distributed under the **MIT License** (original `LICENSE` and `THIRD_PARTY_NOTICES.txt` included). Contains zero `.exe` executables, zero nested archives, and zero external network/auto-update connections.
