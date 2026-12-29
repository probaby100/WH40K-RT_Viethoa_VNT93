# Việt Hóa Warhammer 40,000: Rogue Trader

<p align="center">
  <img src="Hướng%20dẫn/Media/WH40K_RT_VietHoa_Banner.png" alt="Việt Hóa Warhammer 40,000: Rogue Trader (VNT93)" width="100%">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Phi%C3%AAn%20b%E1%BA%A3n-v1.7.0.2260.3-2ea44f?style=flat-square" alt="Phiên bản: v1.7.0.2260.3">
  <img src="https://img.shields.io/badge/T%C6%B0%C6%A1ng%20th%C3%ADch-v1.6.x%E2%80%931.7.0.2260%20%2B%204%20DLC-0969da?style=flat-square" alt="Tương thích: v1.6.x–1.7.0.2260 + 4 DLC">
  <img src="https://img.shields.io/badge/%C4%90%E1%BB%99%20ph%E1%BB%A7-100%25%20%2886.110%20chu%E1%BB%97i%29-8250df?style=flat-square" alt="Độ phủ: 100% (86.110 chuỗi)">
  <img src="https://img.shields.io/badge/An%20to%C3%A0n-0%20.exe%20%E2%80%A2%20Kh%C3%B4ng%20s%E1%BB%ADa%20t%E1%BB%87p%20g%E1%BB%91c-1f883d?style=flat-square" alt="An toàn: 0 .exe • Không sửa tệp gốc">
  <img src="https://img.shields.io/badge/Ph%C3%A1t%20h%C3%A0nh-Mi%E1%BB%85n%20ph%C3%AD%20%E2%80%A2%20VNT93-d97706?style=flat-square" alt="Phát hành: Miễn phí • VNT93">
</p>

> [!IMPORTANT]
> **Dịch bởi AI — Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này hoàn toàn miễn phí. Nếu bạn phải trả tiền để mua bản dịch này, bạn đã bị lừa.**

---

## 📊 Tổng quan nhanh

| Hạng mục | Thông tin |
| :--- | :--- |
| **Tựa game & DLC hỗ trợ** | ***Warhammer 40,000: Rogue Trader*** `1.6.x–1.7.x+` *(đồng bộ `v1.7.0.2260`)* — Base + **4 DLC**: *Void Shadows*, *Lex Imperialis*, *The Infinite Museion*, *Processional of the Damned* |
| **Nền tảng tương thích** | **Steam • GOG • Epic Games • Xbox Game Pass PC • Steam Deck (Proton)** |
| **Độ phủ bản dịch** | **`86.110 / 86.110` chuỗi (`100%`)** — cốt truyện chính, 4 DLC, giao diện, kỹ năng, vật phẩm & bách khoa toàn thư |
| **Chế độ ngôn ngữ** | **`Bản Dịch 100%`** (`Mods/VietHoa_100`, mặc định) • **`Bản Dịch 50%`** (`Mods/VietHoa_50`) • **`English`** *(đổi trong `Ctrl + F10`)* |
| **Phông chữ & Đồ họa** | **54 bộ phông SDFAA Tiếng Việt** Unity 6 (`2048×2048`, gồm `PaperFont_Glow` của DLC 4), Logo khởi động + hiệu ứng nhiễu sóng CRT & bảng *Cogitator* Menu chính |
| **Cơ chế cài đặt** | UnityDoorstop + UMM ngoại tuyến (tự nhường quyền sạch sẽ với Owlcat UMM) • **0 tệp `.exe`** • Không sửa tệp game gốc |

---

## ✨ Tính năng nổi bật

- **Tách bạch 2 thư mục Mod độc lập, tự động chống xung đột:**
  - **`Mods/VietHoa_100/` (Bản Dịch 100% — Mặc định):** Việt hóa trọn vẹn cốt truyện, hội thoại, Học thuyết (*Archetype*), kỹ năng, trang bị và địa danh khắp Vùng Koronus (bao gồm trọn vẹn DLC4 *Processional of the Damned*) sang tiếng Việt hiện đại tự nhiên.
  - **`Mods/VietHoa_50/` (Bản Dịch 50%):** Việt hóa tự nhiên cốt truyện & hội thoại; giữ nguyên tên *Archetype*, *Origin*, *Skill*, *Talent*, trang bị và địa danh tiếng Anh để tiện tra Wiki / build nhân vật.
  - **Cơ chế tự loại trừ thông minh:** Bật bản nào trong `Ctrl + F10` thì bản còn lại tự tắt ngay; hoặc xóa thư mục `Mods/VietHoa_100/` để chạy cố định `VietHoa_50`.
- **Giữ nguyên lồng tiếng Anh & tệp gốc 100%:** Hoạt động tự động trên ngôn ngữ mặc định **English**, không sửa `Code.dll`, `sharedassets0.assets`, `Bundles` hay `enGB.json`.
- **Đầy đủ 54 phông chữ Unity 6 sắc nét:** Đã tinh chỉnh thẩm mỹ dấu tiếng Việt, chữ `đ` và mũ `â/ê/ô` đồng bộ toàn bộ giao diện kể cả phông phát sáng mới của DLC 4.

---

## 📥 Hướng dẫn cài đặt

### Cách 1: PC Windows — Steam / GOG / Epic (Chưa cài sẵn UMM)
1. Mở thư mục cài đặt gốc của ***Warhammer 40,000: Rogue Trader*** (nơi chứa tệp **`WH40KRT.exe`** và thư mục **`WH40KRT_Data/`**).
2. Mở **`Thư mục Việt Hóa/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `WH40KRT_Data/`, `Mods/`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`) rồi chép đè thẳng vào cạnh tệp **`WH40KRT.exe`**.
3. Khởi động **`WH40KRT.exe`** (hoặc bấm *Play* trên Steam / GOG / Epic) và thưởng thức ngay!

### Cách 2: PC Windows đã cài sẵn Unity Mod Manager hoặc Owlcat UMM
- Chỉ cần chép **`Mods/VietHoa_100`** và/hoặc **`Mods/VietHoa_50`** (bên trong `Thư mục Việt Hóa/Mods/`) vào `<Thư mục game>/Mods/` *(nếu dùng Doorstop UMM)* hoặc vào `%LocalAppData%\..\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\` *(nếu dùng Owlcat UMM nội bộ)*.

### Cách 3: Xbox Game Pass PC (Microsoft Store)
> [!NOTE]
> Bản Game Pass cài trong `WindowsApps` và đã tích hợp sẵn `OwlcatUnityModManager` chạy tự động, nên **KHÔNG** chép `winhttp.dll` hay `WH40KRT_Data/` vào thư mục cài game.
1. Nhấn **`Win + R`**, dán đường dẫn sau rồi nhấn **`Enter`**:
   ```text
   %LocalAppData%\..\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader
   ```
2. Mở thư mục **`UnityModManager`** bên trong *(nếu chưa có thì tạo mới đúng tên **`UnityModManager`**)*.
3. Chép 2 thư mục **`VietHoa_100`** và **`VietHoa_50`** từ `Thư mục Việt Hóa/Mods/` vào bên trong `UnityModManager/` *(đúng cấu trúc `.../UnityModManager/VietHoa_100/Info.json`)*.
4. Mở game từ ứng dụng Xbox như bình thường là có ngay tiếng Việt!

### Cách 4: Steam Deck (SteamOS / Linux qua Proton)
1. Chuyển sang **Desktop Mode**, chép toàn bộ nội dung trong **`Thư mục Việt Hóa/`** vào cạnh tệp **`WH40KRT.exe`**.
2. **Bước bắt buộc:** Vào **Steam → Properties của game → General → Launch Options** và dán chính xác dòng:
   ```text
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```
3. Quay lại **Gaming Mode** và vào game. *(Mẹo: Dùng cảm ứng hoặc trackpad phải + R2 để đóng bảng UMM; có thể gán nút lưng `L4`/`R4` thành `Ctrl + F10`, hoặc xóa `Mods/VietHoa_100/` để chạy cố định Bản 50%).*

---

## ⌨️ Phím tắt & Tùy chỉnh trong game

| Phím tắt | Chức năng |
| :--- | :--- |
| **`Ctrl + F10`** | Mở / Đóng bảng **Unity Mod Manager** tiếng Việt để chuyển đổi `VietHoa_100` ↔ `VietHoa_50`, bật/tắt **Logo khởi động** hoặc **Thông báo Cogitator ở Menu chính**, sau đó bấm **`Lưu cấu hình`**. |

- Khung thông báo Menu chính và các chuỗi tra cứu mới sẽ đổi ngay; các cửa sổ đang mở sẵn sẽ cập nhật khi đóng/mở lại hoặc chuyển cảnh.

---

## 📁 Cấu trúc thư mục

```text
6 Warhammer 40,000 Rogue Trader/
├── README.md                                          # Tài liệu hướng dẫn cài đặt & sử dụng
├── .gitignore                                         # Cấu hình loại trừ nhật ký & tệp tạm
├── Thư mục Việt Hóa/                                  # Chép toàn bộ nội dung vào thư mục chứa WH40KRT.exe
│   ├── winhttp.dll & doorstop_config.ini              # Trình nạp UnityDoorstop (x64, 0 .exe)
│   ├── Mods/
│   │   ├── VietHoa_100/                               # Bản Dịch 100% (DLL + 54 phông SDFAA + vi_strings.bin + Logo)
│   │   └── VietHoa_50/                                # Bản Dịch 50% (DLL + 54 phông SDFAA + vi_strings.bin + Logo)
│   ├── WH40KRT_Data/Managed/UnityModManager/          # Thư viện UMM tiếng Việt ngoại tuyến (MIT)
│   └── LICENSE & THIRD_PARTY_NOTICES.txt              # Giấy phép mã nguồn mở đầy đủ
└── Hướng dẫn/
    ├── TRA_CUU_THUAT_NGU_ROGUE_TRADER.xlsx            # Bảng Excel tra cứu đối chiếu thuật ngữ Anh – Việt
    ├── THU_VIEN_THUAT_NGU.json                        # Từ điển thuật ngữ chuẩn hóa dạng JSON
    ├── HUONG_DAN_DICH_THUAT.md                        # Quy chuẩn văn phong & dịch thuật Warhammer 40K
    ├── Ma_Nguon_CSharp/                               # Mã nguồn mở C# kèm hướng dẫn biên dịch (BUILD.md)
    └── Media/
        └── WH40K_RT_VietHoa_Banner.png                # Ảnh giới thiệu tối giản (1300×372) cho GitHub
```

---

## 🗑️ Gỡ cài đặt (Trở về nguyên bản 100%)

- **Steam / GOG / Epic / Steam Deck:** Xóa `winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, thư mục `WH40KRT_Data/Managed/UnityModManager/` và `Mods/VietHoa_100/`, `Mods/VietHoa_50/` *(và xóa dòng `WINEDLLOVERRIDES` nếu dùng Steam Deck)*.
- **Xbox Game Pass PC:** Xóa 2 thư mục `VietHoa_100/` và `VietHoa_50/` trong `%LocalAppData%\..\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\`.

---

## ⚖️ Bản quyền Mã nguồn mở & Ghi công

- **Bản dịch Tiếng Việt & Mã nguồn Mod (`MIT License`):** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (100% miễn phí; mã nguồn C# công khai tại `Hướng dẫn/Ma_Nguon_CSharp/`).
- **Unity Mod Manager (`MIT License`):** Thư viện runtime bởi `newman55` (`https://github.com/newman55/unity-mod-manager`), đã tùy biến giao diện tiếng Việt ngoại tuyến (kèm nguyên vẹn `LICENSE` & `THIRD_PARTY_NOTICES.txt`).
- **UnityDoorstop (`CC0 / Public Domain`):** Tệp `winhttp.dll` từ **NeighTools/UnityDoorstop** (`https://github.com/NeighTools/UnityDoorstop`).
- **Harmony (`MIT License`) & dnlib (`MIT License`):** Bởi Andreas Pardeike (`pardeike/Harmony`) và `0xd4d/dnlib`.

---

<details open>
<summary><b>📝 Nhật ký cập nhật (Changelog)</b></summary>

- **`v1.7.0.2260.3 / v1.3.2` (29/12/2026):**
  - Tổng rà soát chuyên sâu **16 lăng kính xưng hô, giới tính, số nhiều & quan hệ gia tộc** (`/VNT93-sua-loi-xung-ho`) nối trực tiếp `83.248` tệp hệ thống `.jbp` (`20.270` ghi chú ngữ cảnh Owlcat) và 5 gói ngôn ngữ gốc (`EN/DE/RU/JP/ZH`) trên toàn bộ `86.110` chuỗi.
  - Chuẩn hóa **`510` chuỗi hội thoại & thoại dạo** trên cả `Bản Dịch 100%` và `Bản Dịch 50%` (xóa bỏ triệt để xung đột đại từ nội dòng `tôi/chúng tôi + ngươi`, tách bạch sắc thái Rogue Trader `ta – ngươi` áp chế vs `tôi – anh/cô/ông/bà` xã giao, sửa lỗi gọi nhầm giới tính trong Party Banter và đồng bộ `100%` đại từ giữa hai phiên bản).
- **`v1.7.0.2260.2 / v1.3.1` (25/12/2026):**
  - Dịch lại toàn bộ **`25.822` chuỗi** của `32` tác nhân từng chạm/cận trần ngữ cảnh theo kiến trúc `O(1)` 3 làn không tích lũy (`1.579` micro-batch độc lập trên *Gemini 4 Neon Extra High*), áp dụng trọn vẹn chuẩn văn phong & chống dịch máy Layer 1 + hồ sơ *Warhammer 40,000* Layer 2.
  - Quét sạch `667` chuỗi tồn đọng văn phong dịch máy/Hán-Việt cổ/dẫn truyện trên phần còn lại của game — đạt **`0` lỗi** trên toàn bộ `86.110 × 2` chuỗi (`VI100` `1.090×`, `VI50` `1.074×`).
  - Hậu kiểm đồng âm UI (`EN + ZH + JP + RU`) sửa lỗi đồng âm (`Key` → `Chìa khóa`, `Antigrav/Piercing Charge` → `Điện tích`), giữ nguyên nhãn ngôn ngữ gốc `Español` trong Settings, và rà soát xưng hô/số nhiều toàn bộ `86.110` câu bằng gói tiếng Nhật `jaJP.json` qua tường lửa `0-CJK` (`164` câu thoại được nâng cấp xưng hô tự nhiên, khóa cứng `canon_lock` dàn nhân vật chính).
- **`v1.3.0` (13/12/2026):** Cập nhật đầy đủ bản game `v1.7.0.2260` + DLC 4 *Processional of the Damned* (`86.110` chuỗi), bổ sung phông thứ 54 `PaperFont_Glow`, tương thích nguyên bản Xbox Game Pass PC & Steam Deck.

</details>
