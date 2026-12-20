<div align="center">

<img src="assets/croocial-logo.png" width="96" alt="croocial logo" />

# croocial

**Curated official software hub for new Windows 10 & 11 PCs.**  
**Cẩm nang phần mềm chính hãng dành cho máy tính Windows 10 & 11 mới.**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?style=flat-square&logo=windows)
![Framework](https://img.shields.io/badge/Framework-.NET%20Framework%204.x%20WPF-512BD4?style=flat-square)
![Dependencies](https://img.shields.io/badge/Dependencies-Zero-10B981?style=flat-square)
![Language](https://img.shields.io/badge/Language-EN%20%7C%20VI-2563EB?style=flat-square)

[English](#english) · [Tiếng Việt](#tiếng-việt)

</div>

---

## Preview

| Default English — Light Mode | Tiếng Việt — Dark Mode |
| :---: | :---: |
| ![croocial English Light Mode](assets/screenshots/en-light.png) | ![croocial Vietnamese Dark Mode](assets/screenshots/vi-dark.png) |

---

## English

### What is `croocial`?

`croocial` is a lightweight, standalone Windows desktop utility (`.exe`) designed for anyone setting up a brand-new **Windows 10 or Windows 11** PC. Instead of searching randomly and risking bundled malware or fake download sites, `croocial` organizes **55 essential, advanced, student, and professional apps** with concise captions and links **100% directly to each vendor's official HTTPS website**.

### Key Features

- **55 Verified Official Apps** across daily essentials, power tools, study tools, and every major profession.
- **100% Direct Official Links** — every card validates and opens the vendor's official `https://` website in your default browser.
- **4 Main Categories & 7 Role Filters** — filter by *Essential Basics*, *Advanced & Power*, *Students & Study*, or *Work & Professions*, then narrow down by *New PC Must-Have*, *Office & Business*, *Finance & Data*, *IT & Developers*, *Design & Media*, *Engineering & CAD*, or *Academic & Research*.
- **⚡ New PC Starter Pack** — select the must-have starter apps in one click, or toggle individual `+` / `✓` badges to open multiple official websites together.
- **Instant Live Search** — search by app name, purpose, profession, pricing tag, or domain (in English or Vietnamese).
- **Bilingual UI (EN Default | VI)** — launches in **English** by default with an instant **Vietnamese** toggle in the top header.
- **Light & Dark Modes** — clean, modern Fluent-inspired Light theme and crisp Dark theme.
- **Single-File Portable `.exe` (~200 KB)** — built on Windows built-in .NET Framework 4.x WPF with Per-Monitor V2 High-DPI awareness, embedded multi-resolution icon, and **zero external runtime installs** (no admin rights required).

### Categories Overview

| Category | Count | Highlights |
| :--- | :---: | :--- |
| **Essential Basics** | 15 | Google Chrome, Firefox, Brave, EVKey, UniKey, 7-Zip, WinRAR, VLC, Adobe Reader, ShareX, Google Drive, Bitwarden, Zalo PC, Telegram, Discord |
| **Advanced & Power** | 12 | PowerToys, Everything Search, Notepad++, CPU-Z, HWiNFO, CrystalDiskInfo, BCUninstaller, OBS Studio, Rufus, AnyDesk, UltraViewer, VirtualBox |
| **Students & Study** | 10 | Notion, Obsidian, Anki, Zotero, GeoGebra, Canva, Zoom Workplace, Microsoft Teams, Foxit PDF Reader, Grammarly Desktop |
| **Work & Professions** | 18 | Microsoft 365, LibreOffice, Slack, Trello, Power BI, DBeaver, VS Code, Git, Docker Desktop, Postman, Figma, Adobe CC, DaVinci Resolve, Blender, GIMP, Audacity, AutoCAD, SketchUp |

### Download & Run

1. Go to the **Releases** section on the right side of this GitHub repository.
2. Download the latest **`croocial.exe`**.
3. Double-click `croocial.exe` to launch immediately — **no installation needed**.

> **Note:** Because `croocial.exe` is an unsigned indie executable, Windows SmartScreen may show a prompt on first launch. Click **More info → Run anyway** to open it, or verify the SHA-256 hash listed in the Release notes — or compile it yourself from source below.

### Build from Source

No Visual Studio, .NET SDK, Python, or Node.js required. `build.ps1` uses the built-in Windows .NET Framework 4.x C# compiler (`csc.exe`).

```powershell
# Compile icon generator, assets, and standalone croocial.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1

# Optional: run automated catalog validation & render UI screenshots
.\croocial.exe --self-test .\self-test-output
```

### Project Structure

```text
croocial/
├── assets/
│   ├── croocial.ico          # Multi-resolution embedded app icon (16–256 px)
│   ├── croocial-logo.png     # 256×256 PNG brand logo
│   └── screenshots/          # README preview screenshots
├── src/
│   ├── app.manifest          # Windows 10/11 compatibility & Per-Monitor V2 DPI manifest
│   ├── Models.cs             # App item, category, and role filter data models
│   ├── AppCatalog.cs         # Curated catalog of 55 verified official apps
│   ├── ThemeAndLocale.cs     # Light/Dark palettes & English/Vietnamese strings
│   ├── MainWindow.cs         # Responsive Fluent-inspired WPF user interface
│   └── Program.cs            # Entry point & --self-test verifier
├── tools/
│   └── IconGenerator.cs      # Generates the custom "C" logo (.ico & .png)
├── build.ps1                 # One-command PowerShell build script
├── .gitignore
└── README.md
```

---

## Tiếng Việt

### Giới thiệu `croocial`

`croocial` là ứng dụng Windows gọn nhẹ (chỉ một file `.exe` duy nhất) dành cho **người mới mua máy tính chạy Windows 10 & 11**. Thay vì phải tự tìm kiếm từng phần mềm và đối mặt với nguy cơ tải nhầm link giả hoặc phần mềm rác, `croocial` tổng hợp **55 ứng dụng phổ biến, nâng cao, học tập và chuyên ngành** kèm chú thích ngắn gọn, dẫn **100% trực tiếp tới trang web `https://` chính thức** của nhà phát hành.

### Tính năng nổi bật

- **55 phần mềm chính hãng** được chọn lọc kỹ cho mọi nhu cầu từ cơ bản đến chuyên sâu.
- **Dẫn link chính thức 100%** — kiểm tra và mở trực tiếp địa chỉ `https://` của hãng bằng trình duyệt mặc định.
- **4 danh mục chính & 7 bộ lọc vai trò/ngành nghề**: *Cơ bản cần thiết*, *Nâng cao & Tối ưu*, *Học sinh & Sinh viên*, *Mọi ngành nghề*; lọc nhanh theo *Máy mới cần ngay*, *Văn phòng & Kinh doanh*, *Tài chính, Kế toán & Dữ liệu*, *Lập trình & CNTT*, *Thiết kế, Đồ họa & Media*, *Kỹ thuật & Kiến trúc*, *Học tập & Nghiên cứu*.
- **⚡ Gói cơ bản máy mới** — chọn nhanh bộ ứng dụng thiết yếu chỉ với 1 cú nhấp, hoặc bấm nút `+ / ✓` trên từng thẻ để mở hàng loạt trang chính thức cùng lúc.
- **Tìm kiếm tức thì** theo tên app, công dụng, ngành nghề, nhãn chi phí hoặc tên miền (hỗ trợ cả tiếng Anh và tiếng Việt).
- **Song ngữ (mặc định Tiếng Anh | tùy chọn Tiếng Việt)** — chuyển đổi tức thì trên thanh công cụ.
- **Giao diện Sáng & Tối** hiện đại, sắc nét trên mọi độ phân giải màn hình (High-DPI PerMonitorV2).
- **Chạy ngay không cần cài đặt (~200 KB)** — dùng .NET Framework 4.x WPF có sẵn trong Windows 10/11, không cần quyền Administrator.

### Danh mục phần mềm

| Danh mục | Số lượng | Ứng dụng tiêu biểu |
| :--- | :---: | :--- |
| **Cơ bản cần thiết** | 15 | Google Chrome, Firefox, Brave, EVKey, UniKey, 7-Zip, WinRAR, VLC, Adobe Reader, ShareX, Google Drive, Bitwarden, Zalo PC, Telegram, Discord |
| **Nâng cao & Tối ưu** | 12 | PowerToys, Everything Search, Notepad++, CPU-Z, HWiNFO, CrystalDiskInfo, BCUninstaller, OBS Studio, Rufus, AnyDesk, UltraViewer, VirtualBox |
| **Học sinh & Sinh viên** | 10 | Notion, Obsidian, Anki, Zotero, GeoGebra, Canva, Zoom Workplace, Microsoft Teams, Foxit PDF Reader, Grammarly Desktop |
| **Mọi ngành nghề** | 18 | Microsoft 365, LibreOffice, Slack, Trello, Power BI, DBeaver, VS Code, Git, Docker Desktop, Postman, Figma, Adobe CC, DaVinci Resolve, Blender, GIMP, Audacity, AutoCAD, SketchUp |

### Tải về & Sử dụng

1. Vào mục **Releases** ở cột bên phải trang GitHub này.
2. Tải file **`croocial.exe`** phiên bản mới nhất.
3. Nhấn đúp `croocial.exe` để mở và sử dụng ngay — **không cần cài đặt**.

> **Lưu ý:** Vì đây là file `.exe` độc lập chưa có chữ ký số thương mại (code-signing certificate), Windows SmartScreen có thể cảnh báo ở lần mở đầu tiên. Bạn có thể bấm **More info → Run anyway**, kiểm tra mã **SHA-256** trong mục Release, hoặc tự biên dịch từ mã nguồn bên dưới.

### Tự biên dịch từ mã nguồn

Không cần cài Visual Studio hay SDK ngoài — script sử dụng trình biên dịch `csc.exe` có sẵn trong Windows 10 & 11:

```powershell
# Biên dịch logo và file croocial.exe
powershell -ExecutionPolicy Bypass -File .\build.ps1

# Tùy chọn: chạy tự kiểm tra và xuất ảnh giao diện
.\croocial.exe --self-test .\self-test-output
```
