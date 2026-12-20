using System.Collections.Generic;

namespace Croocial
{
    public static class AppCatalog
    {
        public static List<AppItem> GetAll()
        {
            List<AppItem> list = new List<AppItem>();

            // =========================================================
            // BASIC (Essential Basics — 15 apps)
            // =========================================================
            list.Add(new AppItem(
                "chrome",
                "Google Chrome",
                "Cr",
                "#4285F4",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Free",
                "Miễn phí",
                "https://www.google.com/chrome/",
                "google.com/chrome",
                "Fast, widely used web browser with seamless Google account sync and rich extensions.",
                "Trình duyệt web nhanh, phổ biến với đồng bộ tài khoản Google và kho tiện ích phong phú."
            ));

            list.Add(new AppItem(
                "firefox",
                "Mozilla Firefox",
                "Fx",
                "#FF7139",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.mozilla.org/firefox/new/",
                "mozilla.org/firefox",
                "Independent, privacy-first browser with strong tracker blocking and low clutter.",
                "Trình duyệt độc lập chú trọng quyền riêng tư, chặn theo dõi mạnh mẽ và nhẹ nhàng."
            ));

            list.Add(new AppItem(
                "brave",
                "Brave Browser",
                "Br",
                "#FB542B",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Free",
                "Miễn phí",
                "https://brave.com/download/",
                "brave.com",
                "Chromium-based browser featuring built-in ad and tracker blocking for faster browsing.",
                "Trình duyệt nhân Chromium tích hợp sẵn chặn quảng cáo và theo dõi, lướt web nhanh hơn."
            ));

            list.Add(new AppItem(
                "evkey",
                "EVKey",
                "EV",
                "#0EA5E9",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Free",
                "Miễn phí",
                "https://evkeyvn.com/",
                "evkeyvn.com",
                "Lightweight, modern Vietnamese typing tool with smart error fixes on Windows 10 & 11.",
                "Bộ gõ tiếng Việt hiện đại, nhẹ mượt, ít lỗi gõ và tương thích tốt với Windows 10 & 11."
            ));

            list.Add(new AppItem(
                "unikey",
                "UniKey",
                "UK",
                "#2563EB",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Free",
                "Miễn phí",
                "https://www.unikey.org/",
                "unikey.org",
                "Classic, compact Vietnamese input method supporting Telex and VNI typing standards.",
                "Bộ gõ tiếng Việt kinh điển, gọn nhẹ và ổn định, hỗ trợ đầy đủ kiểu gõ Telex và VNI."
            ));

            list.Add(new AppItem(
                "7zip",
                "7-Zip",
                "7z",
                "#16A34A",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Open Source",
                "Mã nguồn mở",
                "https://www.7-zip.org/",
                "7-zip.org",
                "Fast, ad-free file archiver that extracts ZIP, RAR, 7z, TAR, and ISO files effortlessly.",
                "Phần mềm nén và giải nén miễn phí, không quảng cáo, mở tốt ZIP, RAR, 7z, TAR, ISO."
            ));

            list.Add(new AppItem(
                "winrar",
                "WinRAR",
                "WR",
                "#7C3AED",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Trial / Paid",
                "Dùng thử / Trả phí",
                "https://www.win-rar.com/",
                "win-rar.com",
                "Familiar archive manager with full native RAR compression, repair, and splitting tools.",
                "Công cụ nén và giải nén quen thuộc, hỗ trợ đầy đủ tạo/sửa file RAR và chia nhỏ tệp."
            ));

            list.Add(new AppItem(
                "vlc",
                "VLC Media Player",
                "VL",
                "#F97316",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Open Source",
                "Mã nguồn mở",
                "https://www.videolan.org/vlc/",
                "videolan.org",
                "Versatile media player that plays nearly every video and audio format with subtitles.",
                "Trình phát đa năng, đọc mượt hầu hết mọi định dạng video, âm thanh và phụ đề."
            ));

            list.Add(new AppItem(
                "acrobat",
                "Adobe Acrobat Reader",
                "Ac",
                "#DC2626",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Free",
                "Miễn phí",
                "https://get.adobe.com/reader/",
                "get.adobe.com/reader",
                "Industry-standard PDF viewer for reading, printing, commenting, and signing documents.",
                "Trình đọc PDF tiêu chuẩn để xem, in ấn, ghi chú và ký điện tử tài liệu an toàn."
            ));

            list.Add(new AppItem(
                "sharex",
                "ShareX",
                "SX",
                "#0D9488",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Open Source",
                "Mã nguồn mở",
                "https://getsharex.com/",
                "getsharex.com",
                "Powerful free screenshot, screen recording, annotation, and quick sharing utility.",
                "Công cụ chụp ảnh màn hình, quay video, chú thích và chia sẻ nhanh hoàn toàn miễn phí."
            ));

            list.Add(new AppItem(
                "gdrive",
                "Google Drive",
                "GD",
                "#10B981",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.google.com/drive/download/",
                "google.com/drive",
                "Sync and back up important files safely between your PC, phone, and the cloud.",
                "Đồng bộ và sao lưu tệp tin quan trọng an toàn giữa máy tính, điện thoại và đám mây."
            ));

            list.Add(new AppItem(
                "bitwarden",
                "Bitwarden",
                "BW",
                "#1D4ED8",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://bitwarden.com/download/",
                "bitwarden.com",
                "Encrypted cross-platform password manager to store logins and generate strong keys.",
                "Trình quản lý mật khẩu mã hóa đa nền tảng, lưu trữ và tạo mật khẩu mạnh an toàn."
            ));

            list.Add(new AppItem(
                "zalo",
                "Zalo PC",
                "Zl",
                "#0068FF",
                AppCategory.Basic,
                RoleFilter.Starter,
                true,
                "Free",
                "Miễn phí",
                "https://zalo.me/pc",
                "zalo.me/pc",
                "Essential messaging and file-sharing app widely used for daily work and study in Vietnam.",
                "Ứng dụng nhắn tin, gọi điện và gửi tài liệu thiết yếu cho công việc và học tập tại Việt Nam."
            ));

            list.Add(new AppItem(
                "telegram",
                "Telegram Desktop",
                "Tg",
                "#26A5E4",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Free",
                "Miễn phí",
                "https://desktop.telegram.org/",
                "desktop.telegram.org",
                "Fast cloud-synced messenger ideal for large file transfers, groups, and news channels.",
                "Ứng dụng nhắn tin nhanh, đồng bộ đám mây tốt, thuận tiện gửi tệp lớn và theo dõi nhóm."
            ));

            list.Add(new AppItem(
                "discord",
                "Discord",
                "Ds",
                "#5865F2",
                AppCategory.Basic,
                RoleFilter.Starter,
                false,
                "Free",
                "Miễn phí",
                "https://discord.com/download",
                "discord.com",
                "Voice, video, and community chat app popular for study groups, gaming, and teams.",
                "Nền tảng trò chuyện thoại, video và cộng đồng lý tưởng cho nhóm học tập, đội ngũ và giải trí."
            ));

            // =========================================================
            // ADVANCED (Advanced & Power Tools — 12 apps)
            // =========================================================
            list.Add(new AppItem(
                "powertoys",
                "Microsoft PowerToys",
                "PT",
                "#0284C7",
                AppCategory.Advanced,
                RoleFilter.DevIT,
                true,
                "Open Source",
                "Mã nguồn mở",
                "https://learn.microsoft.com/windows/powertoys/",
                "learn.microsoft.com",
                "Official Microsoft utilities adding FancyZones window layouts, color picker, and OCR.",
                "Bộ tiện ích chính thức của Microsoft: chia cửa sổ thông minh, lấy màu và trích chữ ảnh."
            ));

            list.Add(new AppItem(
                "everything",
                "Everything Search",
                "Ev",
                "#EA580C",
                AppCategory.Advanced,
                RoleFilter.Starter,
                true,
                "Free",
                "Miễn phí",
                "https://www.voidtools.com/",
                "voidtools.com",
                "Locate any file or folder across your entire PC instantaneously as you type.",
                "Tìm kiếm tức thì mọi tệp tin và thư mục trên toàn bộ máy tính ngay khi đang gõ."
            ));

            list.Add(new AppItem(
                "notepadpp",
                "Notepad++",
                "N+",
                "#65A30D",
                AppCategory.Advanced,
                RoleFilter.DevIT,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://notepad-plus-plus.org/",
                "notepad-plus-plus.org",
                "Lightweight, fast text and code editor with tabs, regex search, and syntax highlighting.",
                "Trình soạn thảo văn bản và mã nguồn siêu nhẹ, hỗ trợ mở nhiều thẻ và tô màu cú pháp."
            ));

            list.Add(new AppItem(
                "cpuz",
                "CPU-Z",
                "CZ",
                "#7C3AED",
                AppCategory.Advanced,
                RoleFilter.Engineering,
                false,
                "Free",
                "Miễn phí",
                "https://www.cpuid.com/softwares/cpu-z.html",
                "cpuid.com",
                "Inspect detailed processor, motherboard, memory speed, and graphics specs on new PCs.",
                "Kiểm tra nhanh thông số CPU, bo mạch chủ, tốc độ RAM và card đồ họa trên máy mới."
            ));

            list.Add(new AppItem(
                "hwinfo",
                "HWiNFO",
                "HW",
                "#0F766E",
                AppCategory.Advanced,
                RoleFilter.Engineering,
                false,
                "Free",
                "Miễn phí",
                "https://www.hwinfo.com/",
                "hwinfo.com",
                "Real-time hardware diagnostics, temperature sensors, power draw, and fan monitoring.",
                "Giám sát chuyên sâu nhiệt độ, điện năng, xung nhịp và tình trạng phần cứng theo thời gian thực."
            ));

            list.Add(new AppItem(
                "crystaldiskinfo",
                "CrystalDiskInfo",
                "CD",
                "#059669",
                AppCategory.Advanced,
                RoleFilter.Starter,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://crystalmark.info/en/software/crystaldiskinfo/",
                "crystalmark.info",
                "Check SSD and HDD health status, power-on hours, and SMART drive warnings early.",
                "Kiểm tra sức khỏe ổ cứng SSD/HDD, số giờ đã chạy và cảnh báo sớm lỗi phần cứng."
            ));

            list.Add(new AppItem(
                "bcuninstaller",
                "BCUninstaller",
                "BC",
                "#2563EB",
                AppCategory.Advanced,
                RoleFilter.Starter,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.bcuninstaller.com/",
                "bcuninstaller.com",
                "Bulk program uninstaller that cleanly removes leftover files and registry entries.",
                "Gỡ cài đặt hàng loạt phần mềm và dọn sạch tệp tin rác, registry còn sót lại."
            ));

            list.Add(new AppItem(
                "obs",
                "OBS Studio",
                "OB",
                "#334155",
                AppCategory.Advanced,
                RoleFilter.Creative,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://obsproject.com/",
                "obsproject.com",
                "Professional free software for HD screen recording, tutorials, and live streaming.",
                "Phần mềm miễn phí chuyên nghiệp để quay màn hình sắc nét, làm video hướng dẫn và livestream."
            ));

            list.Add(new AppItem(
                "rufus",
                "Rufus",
                "Rf",
                "#4F46E5",
                AppCategory.Advanced,
                RoleFilter.DevIT,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://rufus.ie/",
                "rufus.ie",
                "Tiny, reliable utility to create bootable USB drives for Windows or Linux installs.",
                "Công cụ nhỏ gọn giúp tạo USB cài đặt Windows hoặc Linux nhanh chóng và tin cậy."
            ));

            list.Add(new AppItem(
                "anydesk",
                "AnyDesk",
                "AD",
                "#EF4444",
                AppCategory.Advanced,
                RoleFilter.Office,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://anydesk.com/en/downloads/windows",
                "anydesk.com",
                "Low-latency remote desktop access for IT troubleshooting and supporting family PCs.",
                "Điều khiển máy tính từ xa mượt mà, tiện lợi cho hỗ trợ kỹ thuật và làm việc từ xa."
            ));

            list.Add(new AppItem(
                "ultraviewer",
                "UltraViewer",
                "UV",
                "#0EA5E9",
                AppCategory.Advanced,
                RoleFilter.Office,
                false,
                "Free",
                "Miễn phí",
                "https://www.ultraviewer.net/",
                "ultraviewer.net",
                "Popular Vietnamese-friendly remote support tool with built-in chat and file transfer.",
                "Phần mềm điều khiển từ xa phổ biến tại Việt Nam, dễ dùng, có chat và gửi tệp nhanh."
            ));

            list.Add(new AppItem(
                "virtualbox",
                "Oracle VirtualBox",
                "VB",
                "#0369A1",
                AppCategory.Advanced,
                RoleFilter.DevIT,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.virtualbox.org/",
                "virtualbox.org",
                "Run Linux or test virtual machines safely inside Windows without modifying your PC.",
                "Chạy thử máy ảo Linux hoặc môi trường thử nghiệm an toàn ngay bên trong Windows."
            ));

            // =========================================================
            // STUDENT (Students & Academics — 10 apps)
            // =========================================================
            list.Add(new AppItem(
                "notion",
                "Notion",
                "Nt",
                "#1E293B",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.notion.so/desktop",
                "notion.so",
                "All-in-one workspace for class notes, study schedules, wikis, and group projects.",
                "Không gian làm việc tất cả trong một cho ghi chú bài học, lịch học và đồ án nhóm."
            ));

            list.Add(new AppItem(
                "obsidian",
                "Obsidian",
                "Ob",
                "#7C3AED",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Free Personal",
                "Miễn phí cá nhân",
                "https://obsidian.md/",
                "obsidian.md",
                "Private Markdown knowledge base with linked notes and interactive mind-map graphs.",
                "Ứng dụng ghi chú Markdown cục bộ với liên kết kiến thức và sơ đồ tư duy trực quan."
            ));

            list.Add(new AppItem(
                "anki",
                "Anki",
                "Ak",
                "#2563EB",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://apps.ankiweb.net/",
                "apps.ankiweb.net",
                "Smart spaced-repetition flashcards built for languages, exams, and medical study.",
                "Thẻ ghi nhớ lặp lại ngắt quãng thông minh, cực hiệu quả để học ngoại ngữ và ôn thi."
            ));

            list.Add(new AppItem(
                "zotero",
                "Zotero",
                "Zo",
                "#B91C1C",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.zotero.org/",
                "zotero.org",
                "Free research assistant to collect PDFs, organize sources, and auto-format citations.",
                "Trợ lý nghiên cứu giúp lưu bài báo, quản lý tài liệu và trích dẫn tự động cho luận văn."
            ));

            list.Add(new AppItem(
                "geogebra",
                "GeoGebra",
                "GG",
                "#4338CA",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Free",
                "Miễn phí",
                "https://www.geogebra.org/download",
                "geogebra.org",
                "Interactive math suite for graphing functions, 2D/3D geometry, and calculus practice.",
                "Bộ công cụ toán học tương tác hỗ trợ vẽ đồ thị, hình học 2D/3D và giải tích trực quan."
            ));

            list.Add(new AppItem(
                "canva",
                "Canva",
                "Cv",
                "#06B6D4",
                AppCategory.Student,
                RoleFilter.Creative,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.canva.com/download/windows/",
                "canva.com",
                "Drag-and-drop design platform for polished slides, posters, resumes, and social graphics.",
                "Công cụ thiết kế kéo thả dễ dùng cho bài thuyết trình, poster, CV và ấn phẩm truyền thông."
            ));

            list.Add(new AppItem(
                "zoom",
                "Zoom Workplace",
                "Zm",
                "#2D8CFF",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://zoom.us/download",
                "zoom.us",
                "Reliable HD video meetings and screen sharing for online classes and team calls.",
                "Ứng dụng học trực tuyến và họp video HD ổn định, hỗ trợ chia sẻ màn hình mượt mà."
            ));

            list.Add(new AppItem(
                "teams",
                "Microsoft Teams",
                "Tm",
                "#6264A7",
                AppCategory.Student,
                RoleFilter.Office,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.microsoft.com/microsoft-teams/download-app",
                "microsoft.com/teams",
                "Unified chat, assignments, classes, and meetings built right into Microsoft 365.",
                "Nền tảng lớp học, bài tập, trò chuyện và họp trực tuyến tích hợp chặt với Microsoft 365."
            ));

            list.Add(new AppItem(
                "foxit",
                "Foxit PDF Reader",
                "Fx",
                "#F97316",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Free",
                "Miễn phí",
                "https://www.foxit.com/pdf-reader/",
                "foxit.com",
                "Lightweight, fast PDF reader featuring easy highlighting, annotations, and form filling.",
                "Trình đọc PDF nhẹ và nhanh, thuận tiện tô sáng, ghi chú bài giảng và điền biểu mẫu."
            ));

            list.Add(new AppItem(
                "grammarly",
                "Grammarly Desktop",
                "Gr",
                "#15803D",
                AppCategory.Student,
                RoleFilter.Academic,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.grammarly.com/desktop",
                "grammarly.com",
                "Real-time English grammar, spelling, and tone suggestions across apps and documents.",
                "Trợ lý kiểm tra ngữ pháp, chính tả và cải thiện văn phong tiếng Anh trực tiếp khi gõ."
            ));

            // =========================================================
            // WORK (Work & All Professions — 18 apps)
            // =========================================================
            list.Add(new AppItem(
                "m365",
                "Microsoft 365",
                "M3",
                "#2563EB",
                AppCategory.Work,
                RoleFilter.Office,
                true,
                "Paid / Web Free",
                "Bản quyền / Web Free",
                "https://www.microsoft.com/microsoft-365",
                "microsoft.com/365",
                "Essential suite featuring Word, Excel, PowerPoint, and Outlook for every office role.",
                "Bộ ứng dụng văn phòng thiết yếu gồm Word, Excel, PowerPoint và Outlook cho mọi ngành nghề."
            ));

            list.Add(new AppItem(
                "libreoffice",
                "LibreOffice",
                "LO",
                "#16A34A",
                AppCategory.Work,
                RoleFilter.Office,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.libreoffice.org/download/download-libreoffice/",
                "libreoffice.org",
                "Completely free offline office suite compatible with Word, Excel, and PowerPoint files.",
                "Bộ ứng dụng văn phòng miễn phí hoàn toàn, mở và chỉnh sửa tốt tệp Word, Excel, PowerPoint."
            ));

            list.Add(new AppItem(
                "slack",
                "Slack",
                "Sk",
                "#4A154B",
                AppCategory.Work,
                RoleFilter.Office,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://slack.com/downloads/windows",
                "slack.com",
                "Organized channel-based team messaging with searchable history and work integrations.",
                "Ứng dụng giao tiếp doanh nghiệp theo kênh, dễ tra cứu tin nhắn và tích hợp công cụ việc."
            ));

            list.Add(new AppItem(
                "trello",
                "Trello",
                "Tr",
                "#0079BF",
                AppCategory.Work,
                RoleFilter.Office,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://trello.com/platforms",
                "trello.com",
                "Visual Kanban boards to track daily tasks, marketing plans, HR hiring, and team sprints.",
                "Bảng Kanban trực quan giúp quản lý công việc hằng ngày, kế hoạch dự án và tiến độ nhóm."
            ));

            list.Add(new AppItem(
                "powerbi",
                "Microsoft Power BI",
                "BI",
                "#D97706",
                AppCategory.Work,
                RoleFilter.Finance,
                false,
                "Free Desktop",
                "Miễn phí Desktop",
                "https://powerbi.microsoft.com/desktop/",
                "powerbi.microsoft.com",
                "Interactive dashboards and business analytics for finance, accounting, sales, and HR.",
                "Phân tích dữ liệu và dựng báo cáo trực quan cho tài chính, kế toán, kinh doanh và nhân sự."
            ));

            list.Add(new AppItem(
                "dbeaver",
                "DBeaver Community",
                "DB",
                "#92400E",
                AppCategory.Work,
                RoleFilter.Finance,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://dbeaver.io/download/",
                "dbeaver.io",
                "Universal database workbench supporting SQL Server, PostgreSQL, MySQL, and Excel exports.",
                "Công cụ quản trị cơ sở dữ liệu đa năng hỗ trợ SQL Server, MySQL, PostgreSQL và xuất dữ liệu."
            ));

            list.Add(new AppItem(
                "vscode",
                "Visual Studio Code",
                "VS",
                "#007ACC",
                AppCategory.Work,
                RoleFilter.DevIT,
                false,
                "Free",
                "Miễn phí",
                "https://code.visualstudio.com/",
                "code.visualstudio.com",
                "Fast, extensible code editor with built-in Git, debugging, and massive language support.",
                "Trình lập trình nhanh, đa năng với tích hợp Git, gỡ lỗi và kho tiện ích mở rộng khổng lồ."
            ));

            list.Add(new AppItem(
                "git",
                "Git for Windows",
                "Gt",
                "#F05032",
                AppCategory.Work,
                RoleFilter.DevIT,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://gitforwindows.org/",
                "gitforwindows.org",
                "Essential distributed version control system plus Git Bash command-line tools.",
                "Hệ thống quản lý phiên bản mã nguồn thiết yếu đi kèm giao diện dòng lệnh Git Bash."
            ));

            list.Add(new AppItem(
                "docker",
                "Docker Desktop",
                "Dk",
                "#2496ED",
                AppCategory.Work,
                RoleFilter.DevIT,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.docker.com/products/docker-desktop/",
                "docker.com",
                "Build, package, and run isolated application containers consistently on Windows.",
                "Xây dựng, đóng gói và chạy các ứng dụng container nhất quán ngay trên máy Windows."
            ));

            list.Add(new AppItem(
                "postman",
                "Postman",
                "Pm",
                "#FF6C37",
                AppCategory.Work,
                RoleFilter.DevIT,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.postman.com/downloads/",
                "postman.com",
                "Clean workspace for testing, documenting, and automating REST and GraphQL APIs.",
                "Công cụ kiểm thử, viết tài liệu và tự động hóa API REST/GraphQL trực quan cho lập trình viên."
            ));

            list.Add(new AppItem(
                "figma",
                "Figma",
                "Fg",
                "#A259FF",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.figma.com/downloads/",
                "figma.com",
                "Collaborative UI/UX design and interactive prototyping tool for product and web teams.",
                "Công cụ thiết kế giao diện UI/UX và tạo bản mẫu tương tác cộng tác thời gian thực."
            ));

            list.Add(new AppItem(
                "adobecc",
                "Adobe Creative Cloud",
                "CC",
                "#E11D48",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Paid / Trial",
                "Bản quyền / Dùng thử",
                "https://creativecloud.adobe.com/",
                "creativecloud.adobe.com",
                "Central hub for Photoshop, Illustrator, Premiere Pro, After Effects, and InDesign.",
                "Nền tảng cài đặt Photoshop, Illustrator, Premiere Pro, After Effects và InDesign chính hãng."
            ));

            list.Add(new AppItem(
                "davinci",
                "DaVinci Resolve",
                "DR",
                "#1D4ED8",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.blackmagicdesign.com/products/davinciresolve",
                "blackmagicdesign.com",
                "Hollywood-grade video editing, color grading, VFX, and audio post-production suite.",
                "Phần mềm dựng phim, chỉnh màu điện ảnh, kỹ xảo và xử lý âm thanh đẳng cấp chuyên nghiệp."
            ));

            list.Add(new AppItem(
                "blender",
                "Blender",
                "Bl",
                "#EA580C",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.blender.org/download/",
                "blender.org",
                "Full open-source 3D creation suite for modeling, animation, simulation, and rendering.",
                "Bộ phần mềm đồ họa 3D mã nguồn mở cho dựng hình, hoạt hình, mô phỏng và kết xuất."
            ));

            list.Add(new AppItem(
                "gimp",
                "GIMP",
                "GP",
                "#475569",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.gimp.org/downloads/",
                "gimp.org",
                "Free, capable photo retouching and raster image editor alternative for graphic work.",
                "Trình chỉnh sửa ảnh và thiết kế đồ họa miễn phí mạnh mẽ thay thế phần mềm trả phí."
            ));

            list.Add(new AppItem(
                "audacity",
                "Audacity",
                "Au",
                "#1E40AF",
                AppCategory.Work,
                RoleFilter.Creative,
                false,
                "Open Source",
                "Mã nguồn mở",
                "https://www.audacityteam.org/download/windows/",
                "audacityteam.org",
                "Easy-to-use multi-track audio recorder and editor for podcasts, voiceovers, and music.",
                "Phần mềm thu âm và chỉnh sửa âm thanh đa kênh gọn nhẹ cho podcast, thuyết minh và nhạc."
            ));

            list.Add(new AppItem(
                "autocad",
                "Autodesk AutoCAD",
                "CA",
                "#DC2626",
                AppCategory.Work,
                RoleFilter.Engineering,
                false,
                "Paid / Trial",
                "Bản quyền / Dùng thử",
                "https://www.autodesk.com/products/autocad/overview",
                "autodesk.com",
                "Precision 2D/3D drafting and CAD design standard for architects and engineers.",
                "Phần mềm vẽ kỹ thuật CAD 2D/3D tiêu chuẩn cho kiến trúc sư và kỹ sư mọi chuyên ngành."
            ));

            list.Add(new AppItem(
                "sketchup",
                "SketchUp",
                "SU",
                "#0284C7",
                AppCategory.Work,
                RoleFilter.Engineering,
                false,
                "Freemium",
                "Miễn phí & Trả phí",
                "https://www.sketchup.com/",
                "sketchup.com",
                "Intuitive 3D modeling software tailored for architecture, interiors, and construction.",
                "Phần mềm dựng hình 3D trực quan dành cho kiến trúc, thiết kế nội thất và xây dựng."
            ));

            return list;
        }
    }
}
