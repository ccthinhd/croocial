using System;
using System.Windows.Media;

namespace Croocial
{
    public sealed class ThemePalette
    {
        public bool IsDark { get; private set; }
        public SolidColorBrush AppBg { get; private set; }
        public SolidColorBrush HeaderFooterBg { get; private set; }
        public SolidColorBrush CardBg { get; private set; }
        public SolidColorBrush CardHoverBg { get; private set; }
        public SolidColorBrush CardSelectedBg { get; private set; }
        public SolidColorBrush Border { get; private set; }
        public SolidColorBrush BorderStrong { get; private set; }
        public SolidColorBrush HoverBorder { get; private set; }
        public SolidColorBrush TextPrimary { get; private set; }
        public SolidColorBrush TextSecondary { get; private set; }
        public SolidColorBrush TextMuted { get; private set; }
        public SolidColorBrush Accent { get; private set; }
        public SolidColorBrush AccentHover { get; private set; }
        public SolidColorBrush AccentSoftBg { get; private set; }
        public SolidColorBrush AccentText { get; private set; }
        public SolidColorBrush InputBg { get; private set; }
        public SolidColorBrush PillNeutralBg { get; private set; }
        public SolidColorBrush PillNeutralText { get; private set; }
        public SolidColorBrush SuccessBg { get; private set; }
        public SolidColorBrush SuccessText { get; private set; }
        public SolidColorBrush ToggleBg { get; private set; }
        public SolidColorBrush WhiteText { get; private set; }
        public SolidColorBrush ScrollThumb { get; private set; }

        public static SolidColorBrush BrushFromHex(string hex)
        {
            Color c = (Color)ColorConverter.ConvertFromString(hex);
            SolidColorBrush b = new SolidColorBrush(c);
            b.Freeze();
            return b;
        }

        public static SolidColorBrush AlphaBrushFromHex(string hex, byte alpha)
        {
            Color c = (Color)ColorConverter.ConvertFromString(hex);
            SolidColorBrush b = new SolidColorBrush(Color.FromArgb(alpha, c.R, c.G, c.B));
            b.Freeze();
            return b;
        }

        public static ThemePalette CreateLight()
        {
            ThemePalette p = new ThemePalette();
            p.IsDark = false;
            p.AppBg = BrushFromHex("#F4F6FB");
            p.HeaderFooterBg = BrushFromHex("#FFFFFF");
            p.CardBg = BrushFromHex("#FFFFFF");
            p.CardHoverBg = BrushFromHex("#F8FAFF");
            p.CardSelectedBg = BrushFromHex("#EFF6FF");
            p.Border = BrushFromHex("#E2E8F0");
            p.BorderStrong = BrushFromHex("#CBD5E1");
            p.HoverBorder = BrushFromHex("#3B82F6");
            p.TextPrimary = BrushFromHex("#0F172A");
            p.TextSecondary = BrushFromHex("#475569");
            p.TextMuted = BrushFromHex("#64748B");
            p.Accent = BrushFromHex("#2563EB");
            p.AccentHover = BrushFromHex("#1D4ED8");
            p.AccentSoftBg = BrushFromHex("#EFF6FF");
            p.AccentText = BrushFromHex("#1D4ED8");
            p.InputBg = BrushFromHex("#F1F5F9");
            p.PillNeutralBg = BrushFromHex("#F1F5F9");
            p.PillNeutralText = BrushFromHex("#334155");
            p.SuccessBg = BrushFromHex("#ECFDF5");
            p.SuccessText = BrushFromHex("#047857");
            p.ToggleBg = BrushFromHex("#E2E8F0");
            p.WhiteText = BrushFromHex("#FFFFFF");
            p.ScrollThumb = BrushFromHex("#CBD5E1");
            return p;
        }

        public static ThemePalette CreateDark()
        {
            ThemePalette p = new ThemePalette();
            p.IsDark = true;
            p.AppBg = BrushFromHex("#0B1120");
            p.HeaderFooterBg = BrushFromHex("#111827");
            p.CardBg = BrushFromHex("#162033");
            p.CardHoverBg = BrushFromHex("#1E2B45");
            p.CardSelectedBg = BrushFromHex("#172C4D");
            p.Border = BrushFromHex("#26334D");
            p.BorderStrong = BrushFromHex("#334155");
            p.HoverBorder = BrushFromHex("#38BDF8");
            p.TextPrimary = BrushFromHex("#F8FAFC");
            p.TextSecondary = BrushFromHex("#94A3B8");
            p.TextMuted = BrushFromHex("#7C8DA6");
            p.Accent = BrushFromHex("#3B82F6");
            p.AccentHover = BrushFromHex("#60A5FA");
            p.AccentSoftBg = BrushFromHex("#1E3A5F");
            p.AccentText = BrushFromHex("#93C5FD");
            p.InputBg = BrushFromHex("#1E293B");
            p.PillNeutralBg = BrushFromHex("#1F2937");
            p.PillNeutralText = BrushFromHex("#CBD5E1");
            p.SuccessBg = BrushFromHex("#064E3B");
            p.SuccessText = BrushFromHex("#6EE7B7");
            p.ToggleBg = BrushFromHex("#1E293B");
            p.WhiteText = BrushFromHex("#FFFFFF");
            p.ScrollThumb = BrushFromHex("#334155");
            return p;
        }
    }

    public static class Locale
    {
        public static string AppTitle(bool vi)
        {
            return vi
                ? "croocial — Kho phần mềm chính thức cho Windows 10 & 11"
                : "croocial — Windows 10 & 11 Software Hub";
        }

        public static string HeaderSubtitle(bool vi)
        {
            return vi
                ? "Cẩm nang phần mềm chính hãng dành cho máy tính Windows 10 & 11 mới"
                : "Curated official software guide for new Windows 10 & 11 PCs";
        }

        public static string SearchPlaceholder(bool vi)
        {
            return vi
                ? "Tìm ứng dụng, ngành nghề, tên miền..."
                : "Search apps, category, or domain...";
        }

        public static string StarterButton(bool vi, bool allStarterSelected)
        {
            if (vi)
            {
                return allStarterSelected ? "✓ Đã chọn gói máy mới" : "⚡ Gói cơ bản máy mới";
            }
            return allStarterSelected ? "✓ Starter Pack Selected" : "⚡ New PC Starter";
        }

        public static string OpenSelected(bool vi, int count)
        {
            return vi
                ? string.Format("Mở đã chọn ({0}) ↗", count)
                : string.Format("Open Selected ({0}) ↗", count);
        }

        public static string ClearButton(bool vi)
        {
            return vi ? "Bỏ chọn" : "Clear";
        }

        public static string ThemeToggleLabel(bool vi, bool isDark)
        {
            if (vi)
            {
                return isDark ? "☀ Sáng" : "🌙 Tối";
            }
            return isDark ? "☀ Light" : "🌙 Dark";
        }

        public static string ThemeTooltip(bool vi, bool isDark)
        {
            if (vi)
            {
                return isDark ? "Chuyển sang giao diện Sáng" : "Chuyển sang giao diện Tối";
            }
            return isDark ? "Switch to Light Mode" : "Switch to Dark Mode";
        }

        public static string CategoryLabel(AppCategory cat, bool vi)
        {
            switch (cat)
            {
                case AppCategory.All:
                    return vi ? "Tất cả" : "All Apps";
                case AppCategory.Basic:
                    return vi ? "Cơ bản cần thiết" : "Essential Basics";
                case AppCategory.Advanced:
                    return vi ? "Nâng cao & Tối ưu" : "Advanced & Power";
                case AppCategory.Student:
                    return vi ? "Học sinh & Sinh viên" : "Students & Study";
                case AppCategory.Work:
                    return vi ? "Mọi ngành nghề" : "Work & Professions";
                default:
                    return cat.ToString();
            }
        }

        public static string RoleLabel(RoleFilter role, bool vi)
        {
            switch (role)
            {
                case RoleFilter.All:
                    return vi ? "Mọi đối tượng" : "All Roles";
                case RoleFilter.Starter:
                    return vi ? "Máy mới cần ngay" : "New PC Must-Have";
                case RoleFilter.Office:
                    return vi ? "Văn phòng & Kinh doanh" : "Office & Business";
                case RoleFilter.Finance:
                    return vi ? "Tài chính, Kế toán & Dữ liệu" : "Finance & Data";
                case RoleFilter.DevIT:
                    return vi ? "Lập trình & CNTT" : "IT & Developers";
                case RoleFilter.Creative:
                    return vi ? "Thiết kế, Đồ họa & Media" : "Design & Media";
                case RoleFilter.Engineering:
                    return vi ? "Kỹ thuật & Kiến trúc" : "Engineering & CAD";
                case RoleFilter.Academic:
                    return vi ? "Học tập & Nghiên cứu" : "Academic & Research";
                default:
                    return role.ToString();
            }
        }

        public static string RoleBadgeShort(RoleFilter role, bool vi)
        {
            switch (role)
            {
                case RoleFilter.Starter:
                    return vi ? "Máy mới" : "Starter";
                case RoleFilter.Office:
                    return vi ? "Văn phòng" : "Office";
                case RoleFilter.Finance:
                    return vi ? "Dữ liệu" : "Finance/Data";
                case RoleFilter.DevIT:
                    return vi ? "IT / Dev" : "IT / Dev";
                case RoleFilter.Creative:
                    return vi ? "Thiết kế" : "Creative";
                case RoleFilter.Engineering:
                    return vi ? "Kỹ thuật" : "Engineering";
                case RoleFilter.Academic:
                    return vi ? "Học tập" : "Academic";
                default:
                    return vi ? "Chung" : "General";
            }
        }

        public static string OfficialWebsiteButton(bool vi)
        {
            return vi ? "Trang chính thức ↗" : "Official Website ↗";
        }

        public static string SelectTooltip(bool vi, bool selected)
        {
            if (vi)
            {
                return selected ? "Bỏ chọn khỏi danh sách mở nhanh" : "Chọn để mở nhiều trang chính thức cùng lúc";
            }
            return selected ? "Remove from batch open selection" : "Select to open multiple official sites together";
        }

        public static string EmptyTitle(bool vi)
        {
            return vi ? "Không tìm thấy ứng dụng phù hợp" : "No matching apps found";
        }

        public static string EmptySubtitle(bool vi)
        {
            return vi
                ? "Hãy thử từ khóa khác hoặc chọn lại bộ lọc 'Tất cả' / 'Mọi đối tượng'."
                : "Try a different keyword or reset the category and role filters.";
        }

        public static string FooterCaption(bool vi)
        {
            return vi
                ? "croocial — Cẩm nang phần mềm thiết yếu cho máy tính Windows 10 & 11 mới. Mọi ứng dụng đều dẫn trực tiếp tới trang web chính thức."
                : "croocial — Curated software hub for new Windows 10 & 11 PCs. Every app links 100% directly to its official website.";
        }

        public static string ShowingCount(bool vi, int shown, int total)
        {
            if (vi)
            {
                return shown == total
                    ? string.Format("Hiển thị {0} ứng dụng chính thức", shown)
                    : string.Format("Hiển thị {0} / {1} ứng dụng", shown, total);
            }
            return shown == total
                ? string.Format("Showing {0} official apps", shown)
                : string.Format("Showing {0} of {1} apps", shown, total);
        }

        public static string OpenedStatus(bool vi, string url)
        {
            return vi
                ? "Đã mở trang chính thức: " + url
                : "Opened official site: " + url;
        }

        public static string ConfirmBatchMessage(bool vi, int count)
        {
            return vi
                ? string.Format("Bạn có muốn mở {0} trang web chính thức trong trình duyệt mặc định không?", count)
                : string.Format("Open {0} official websites in your default browser?", count);
        }

        public static string ConfirmBatchTitle(bool vi)
        {
            return vi ? "Xác nhận mở nhiều trang" : "Confirm Batch Open";
        }

        public static string ErrorOpenMessage(bool vi, string url, string detail)
        {
            return vi
                ? string.Format("Không thể mở đường dẫn:\n{0}\n\nChi tiết: {1}", url, detail)
                : string.Format("Could not open official link:\n{0}\n\nDetails: {1}", url, detail);
        }

        public static string ErrorTitle(bool vi)
        {
            return vi ? "Lỗi mở trình duyệt" : "Browser Launch Error";
        }

        public static string ResetFilters(bool vi)
        {
            return vi ? "Đặt lại bộ lọc" : "Reset Filters";
        }
    }
}
