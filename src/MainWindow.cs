using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Croocial
{
    public sealed class MainWindow : Window
    {
        private readonly List<AppItem> _allApps;
        private readonly HashSet<string> _selectedIds;
        private AppCategory _activeCategory;
        private RoleFilter _activeRole;
        private string _searchQuery;
        private bool _isVietnamese;
        private bool _isDark;
        private ThemePalette _palette;
        private string _statusOverride;
        private DispatcherTimer _statusTimer;
        private bool _updatingSearchBox;

        // UI references
        public Border RootContainer { get; private set; }
        private Border _headerBorder;
        private TextBlock _brandSubtitle;
        private Border _winBadge;
        private TextBlock _winBadgeText;
        private TextBlock _brandTitle;

        private Button _starterBtn;
        private Button _openSelectedBtn;
        private Button _clearSelectedBtn;
        private Border _langContainer;
        private Button _langEnBtn;
        private Button _langViBtn;
        private Button _themeBtn;

        private Border _filterBarBorder;
        private Border _searchBorder;
        private TextBlock _searchIconText;
        private TextBox _searchBox;
        private TextBlock _searchPlaceholder;
        private Button _searchClearBtn;

        private StackPanel _categoryPanel;
        private WrapPanel _rolePanel;

        private ScrollViewer _scrollViewer;
        private UniformGrid _cardsGrid;
        private StackPanel _emptyStatePanel;
        private TextBlock _emptyTitle;
        private TextBlock _emptySubtitle;
        private Button _emptyResetBtn;

        private Border _footerBorder;
        private TextBlock _footerCaption;
        private Border _footerCountPill;
        private TextBlock _footerCountText;

        public bool IsVietnamese { get { return _isVietnamese; } }
        public bool IsDarkTheme { get { return _isDark; } }
        public List<AppItem> AllApps { get { return _allApps; } }

        public MainWindow()
        {
            _allApps = AppCatalog.GetAll();
            _selectedIds = new HashSet<string>();
            _activeCategory = AppCategory.All;
            _activeRole = RoleFilter.All;
            _searchQuery = "";
            _isVietnamese = false; // Default strictly to English as requested
            _isDark = false;       // Default to clean Light Mode
            _palette = ThemePalette.CreateLight();
            _statusOverride = null;

            Title = Locale.AppTitle(_isVietnamese);
            Width = 1240;
            Height = 820;
            MinWidth = 900;
            MinHeight = 620;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;

            LoadEmbeddedIcon();
            BuildLayout();
            ApplyThemeAndLocale();
            RenderCards();
        }

        private void LoadEmbeddedIcon()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("croocial.ico"))
                {
                    if (stream != null)
                    {
                        BitmapFrame frame = BitmapFrame.Create(
                            stream,
                            BitmapCreateOptions.PreservePixelFormat,
                            BitmapCacheOption.OnLoad);
                        Icon = frame;
                        return;
                    }
                }
            }
            catch
            {
                // Fallback safely if running in an unusual host
            }
        }

        private void BuildLayout()
        {
            RootContainer = new Border();
            RootContainer.UseLayoutRounding = true;
            RootContainer.SnapsToDevicePixels = true;

            Grid rootGrid = new Grid();
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Search & Filters
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Grid
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

            // 1. Header
            _headerBorder = BuildHeader();
            Grid.SetRow(_headerBorder, 0);
            rootGrid.Children.Add(_headerBorder);

            // 2. Search & Filter bar
            _filterBarBorder = BuildFilterBar();
            Grid.SetRow(_filterBarBorder, 1);
            rootGrid.Children.Add(_filterBarBorder);

            // 3. Scrollable app grid
            Grid contentHost = new Grid();
            _scrollViewer = new ScrollViewer();
            _scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            _scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            _scrollViewer.Padding = new Thickness(20, 14, 20, 18);
            _scrollViewer.SizeChanged += OnScrollViewerSizeChanged;

            _cardsGrid = new UniformGrid();
            _cardsGrid.Columns = 3;
            _cardsGrid.VerticalAlignment = VerticalAlignment.Top;
            _scrollViewer.Content = _cardsGrid;

            contentHost.Children.Add(_scrollViewer);

            _emptyStatePanel = BuildEmptyState();
            _emptyStatePanel.Visibility = Visibility.Collapsed;
            contentHost.Children.Add(_emptyStatePanel);

            Grid.SetRow(contentHost, 2);
            rootGrid.Children.Add(contentHost);

            // 4. Footer caption bar
            _footerBorder = BuildFooter();
            Grid.SetRow(_footerBorder, 3);
            rootGrid.Children.Add(_footerBorder);

            RootContainer.Child = rootGrid;
            Content = RootContainer;
        }

        private UIElement BuildBrandLogo(double size)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("croocial.ico"))
                {
                    if (stream != null)
                    {
                        BitmapDecoder decoder = BitmapDecoder.Create(
                            stream,
                            BitmapCreateOptions.PreservePixelFormat,
                            BitmapCacheOption.OnLoad);
                        BitmapFrame best = decoder.Frames[0];
                        for (int i = 1; i < decoder.Frames.Count; i++)
                        {
                            if (decoder.Frames[i].PixelWidth > best.PixelWidth)
                            {
                                best = decoder.Frames[i];
                            }
                        }
                        Image img = new Image();
                        img.Source = best;
                        img.Width = size;
                        img.Height = size;
                        RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                        return img;
                    }
                }
            }
            catch
            {
                // Fallback to vector below if stream unavailable
            }

            Canvas canvas = new Canvas();
            canvas.Width = size;
            canvas.Height = size;

            Rectangle bg = new Rectangle();
            bg.Width = size;
            bg.Height = size;
            bg.RadiusX = size * 0.24;
            bg.RadiusY = size * 0.24;

            LinearGradientBrush grad = new LinearGradientBrush();
            grad.StartPoint = new Point(0, 0);
            grad.EndPoint = new Point(1, 1);
            grad.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#1E40AF"), 0.0));
            grad.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#2563EB"), 0.52));
            grad.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#06B6D4"), 1.0));
            grad.Freeze();
            bg.Fill = grad;
            canvas.Children.Add(bg);

            return canvas;
        }

        private Border BuildHeader()
        {
            Border border = new Border();
            border.BorderThickness = new Thickness(0, 0, 0, 1);
            border.Padding = new Thickness(24, 14, 24, 14);

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Left: Brand logo + wordmark + subtitle
            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            left.VerticalAlignment = VerticalAlignment.Center;

            UIElement logo = BuildBrandLogo(42);
            left.Children.Add(logo);

            StackPanel titleStack = new StackPanel();
            titleStack.Margin = new Thickness(12, 0, 0, 0);
            titleStack.VerticalAlignment = VerticalAlignment.Center;

            StackPanel nameRow = new StackPanel();
            nameRow.Orientation = Orientation.Horizontal;
            nameRow.VerticalAlignment = VerticalAlignment.Center;

            _brandTitle = new TextBlock();
            _brandTitle.Text = "croocial";
            _brandTitle.FontSize = 23;
            _brandTitle.FontWeight = FontWeights.Bold;
            _brandTitle.VerticalAlignment = VerticalAlignment.Center;
            nameRow.Children.Add(_brandTitle);

            _winBadge = new Border();
            _winBadge.CornerRadius = new CornerRadius(6);
            _winBadge.Padding = new Thickness(7, 2, 7, 2);
            _winBadge.Margin = new Thickness(9, 2, 0, 0);
            _winBadge.VerticalAlignment = VerticalAlignment.Center;

            _winBadgeText = new TextBlock();
            _winBadgeText.Text = "Win 10 / 11";
            _winBadgeText.FontSize = 10.5;
            _winBadgeText.FontWeight = FontWeights.SemiBold;
            _winBadge.Child = _winBadgeText;
            nameRow.Children.Add(_winBadge);

            titleStack.Children.Add(nameRow);

            _brandSubtitle = new TextBlock();
            _brandSubtitle.FontSize = 12;
            _brandSubtitle.Margin = new Thickness(0, 1, 0, 0);
            titleStack.Children.Add(_brandSubtitle);

            left.Children.Add(titleStack);
            Grid.SetColumn(left, 0);
            grid.Children.Add(left);

            // Right: Action buttons + EN|VI + Theme toggle
            StackPanel right = new StackPanel();
            right.Orientation = Orientation.Horizontal;
            right.VerticalAlignment = VerticalAlignment.Center;

            _openSelectedBtn = CreateFlatButton(10, 7, 8, FontWeights.SemiBold, 12.5);
            _openSelectedBtn.Margin = new Thickness(0, 0, 8, 0);
            _openSelectedBtn.Visibility = Visibility.Collapsed;
            _openSelectedBtn.Click += OnOpenSelectedClick;
            right.Children.Add(_openSelectedBtn);

            _clearSelectedBtn = CreateFlatButton(10, 7, 8, FontWeights.Medium, 12.5);
            _clearSelectedBtn.Margin = new Thickness(0, 0, 8, 0);
            _clearSelectedBtn.Visibility = Visibility.Collapsed;
            _clearSelectedBtn.Click += OnClearSelectedClick;
            right.Children.Add(_clearSelectedBtn);

            _starterBtn = CreateFlatButton(13, 7, 8, FontWeights.SemiBold, 12.5);
            _starterBtn.Margin = new Thickness(0, 0, 12, 0);
            _starterBtn.Click += OnStarterPackClick;
            right.Children.Add(_starterBtn);

            // EN | VI segmented control
            _langContainer = new Border();
            _langContainer.CornerRadius = new CornerRadius(8);
            _langContainer.Padding = new Thickness(3);
            _langContainer.Margin = new Thickness(0, 0, 10, 0);
            _langContainer.VerticalAlignment = VerticalAlignment.Center;

            StackPanel langRow = new StackPanel();
            langRow.Orientation = Orientation.Horizontal;

            _langEnBtn = CreateFlatButton(11, 5, 6, FontWeights.Bold, 11.5);
            _langEnBtn.Content = "EN";
            _langEnBtn.Click += OnLangEnClick;
            langRow.Children.Add(_langEnBtn);

            _langViBtn = CreateFlatButton(11, 5, 6, FontWeights.Bold, 11.5);
            _langViBtn.Content = "VI";
            _langViBtn.Margin = new Thickness(2, 0, 0, 0);
            _langViBtn.Click += OnLangViClick;
            langRow.Children.Add(_langViBtn);

            _langContainer.Child = langRow;
            right.Children.Add(_langContainer);

            // Theme toggle button
            _themeBtn = CreateFlatButton(13, 7, 8, FontWeights.SemiBold, 12.5);
            _themeBtn.Click += OnThemeToggleClick;
            right.Children.Add(_themeBtn);

            Grid.SetColumn(right, 1);
            grid.Children.Add(right);

            border.Child = grid;
            return border;
        }

        private Border BuildFilterBar()
        {
            Border border = new Border();
            border.BorderThickness = new Thickness(0, 0, 0, 1);
            border.Padding = new Thickness(24, 12, 24, 12);

            StackPanel stack = new StackPanel();

            // Row 1: Search box + Category tabs
            Grid topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(320) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _searchBorder = new Border();
            _searchBorder.CornerRadius = new CornerRadius(9);
            _searchBorder.BorderThickness = new Thickness(1);
            _searchBorder.Height = 38;
            _searchBorder.Padding = new Thickness(10, 0, 6, 0);

            Grid searchGrid = new Grid();
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _searchIconText = new TextBlock();
            _searchIconText.Text = "🔍";
            _searchIconText.FontSize = 13;
            _searchIconText.VerticalAlignment = VerticalAlignment.Center;
            _searchIconText.Margin = new Thickness(0, 0, 8, 0);
            Grid.SetColumn(_searchIconText, 0);
            searchGrid.Children.Add(_searchIconText);

            Grid inputHost = new Grid();
            _searchPlaceholder = new TextBlock();
            _searchPlaceholder.FontSize = 12.5;
            _searchPlaceholder.VerticalAlignment = VerticalAlignment.Center;
            _searchPlaceholder.Margin = new Thickness(0, 0, 6, 0);
            _searchPlaceholder.TextTrimming = TextTrimming.CharacterEllipsis;
            _searchPlaceholder.IsHitTestVisible = false;
            inputHost.Children.Add(_searchPlaceholder);

            _searchBox = new TextBox();
            _searchBox.FontSize = 13;
            _searchBox.BorderThickness = new Thickness(0);
            _searchBox.Background = Brushes.Transparent;
            _searchBox.VerticalContentAlignment = VerticalAlignment.Center;
            _searchBox.TextChanged += OnSearchTextChanged;
            inputHost.Children.Add(_searchBox);

            Grid.SetColumn(inputHost, 1);
            searchGrid.Children.Add(inputHost);

            _searchClearBtn = CreateFlatButton(6, 2, 6, FontWeights.Bold, 11);
            _searchClearBtn.Content = "✕";
            _searchClearBtn.Visibility = Visibility.Collapsed;
            _searchClearBtn.VerticalAlignment = VerticalAlignment.Center;
            _searchClearBtn.Click += OnSearchClearClick;
            Grid.SetColumn(_searchClearBtn, 2);
            searchGrid.Children.Add(_searchClearBtn);

            _searchBorder.Child = searchGrid;
            Grid.SetColumn(_searchBorder, 0);
            topRow.Children.Add(_searchBorder);

            ScrollViewer catScroll = new ScrollViewer();
            catScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            catScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
            _categoryPanel = new StackPanel();
            _categoryPanel.Orientation = Orientation.Horizontal;
            _categoryPanel.VerticalAlignment = VerticalAlignment.Center;
            catScroll.Content = _categoryPanel;
            Grid.SetColumn(catScroll, 2);
            topRow.Children.Add(catScroll);

            stack.Children.Add(topRow);

            // Row 2: Role / Profession filter chips
            _rolePanel = new WrapPanel();
            _rolePanel.Margin = new Thickness(0, 10, 0, 0);
            stack.Children.Add(_rolePanel);

            border.Child = stack;
            return border;
        }

        private StackPanel BuildEmptyState()
        {
            StackPanel sp = new StackPanel();
            sp.HorizontalAlignment = HorizontalAlignment.Center;
            sp.VerticalAlignment = VerticalAlignment.Center;
            sp.Margin = new Thickness(24);

            TextBlock icon = new TextBlock();
            icon.Text = "🔎";
            icon.FontSize = 40;
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            icon.Margin = new Thickness(0, 0, 0, 10);
            sp.Children.Add(icon);

            _emptyTitle = new TextBlock();
            _emptyTitle.FontSize = 18;
            _emptyTitle.FontWeight = FontWeights.SemiBold;
            _emptyTitle.HorizontalAlignment = HorizontalAlignment.Center;
            sp.Children.Add(_emptyTitle);

            _emptySubtitle = new TextBlock();
            _emptySubtitle.FontSize = 13;
            _emptySubtitle.Margin = new Thickness(0, 6, 0, 16);
            _emptySubtitle.HorizontalAlignment = HorizontalAlignment.Center;
            sp.Children.Add(_emptySubtitle);

            _emptyResetBtn = CreateFlatButton(16, 8, 8, FontWeights.SemiBold, 13);
            _emptyResetBtn.HorizontalAlignment = HorizontalAlignment.Center;
            _emptyResetBtn.Click += OnResetFiltersClick;
            sp.Children.Add(_emptyResetBtn);

            return sp;
        }

        private Border BuildFooter()
        {
            Border border = new Border();
            border.BorderThickness = new Thickness(0, 1, 0, 0);
            border.Padding = new Thickness(24, 10, 24, 10);

            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _footerCaption = new TextBlock();
            _footerCaption.FontSize = 12;
            _footerCaption.VerticalAlignment = VerticalAlignment.Center;
            _footerCaption.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(_footerCaption, 0);
            grid.Children.Add(_footerCaption);

            _footerCountPill = new Border();
            _footerCountPill.CornerRadius = new CornerRadius(11);
            _footerCountPill.Padding = new Thickness(11, 4, 11, 4);
            _footerCountPill.Margin = new Thickness(12, 0, 0, 0);
            _footerCountPill.VerticalAlignment = VerticalAlignment.Center;

            _footerCountText = new TextBlock();
            _footerCountText.FontSize = 11.5;
            _footerCountText.FontWeight = FontWeights.SemiBold;
            _footerCountPill.Child = _footerCountText;

            Grid.SetColumn(_footerCountPill, 1);
            grid.Children.Add(_footerCountPill);

            border.Child = grid;
            return border;
        }

        private Button CreateFlatButton(double padH, double padV, double radius, FontWeight weight, double fontSize)
        {
            Button btn = new Button();
            btn.Cursor = Cursors.Hand;
            btn.FontWeight = weight;
            btn.FontSize = fontSize;
            btn.Padding = new Thickness(padH, padV, padH, padV);
            btn.BorderThickness = new Thickness(1);
            btn.Focusable = true;

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetBinding(Border.BackgroundProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            borderFactory.SetBinding(Border.BorderBrushProperty, new System.Windows.Data.Binding("BorderBrush") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            borderFactory.SetBinding(Border.BorderThicknessProperty, new System.Windows.Data.Binding("BorderThickness") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            borderFactory.SetBinding(Border.PaddingProperty, new System.Windows.Data.Binding("Padding") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));

            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(cp);

            tpl.VisualTree = borderFactory;

            Trigger hoverTrigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.90));
            tpl.Triggers.Add(hoverTrigger);

            Trigger pressedTrigger = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressedTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.78));
            tpl.Triggers.Add(pressedTrigger);

            btn.Template = tpl;
            return btn;
        }

        private Style CreateScrollBarStyle()
        {
            Color c = _palette.ScrollThumb.Color;
            string hex = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ScrollBar'>" +
                "<Setter Property='Width' Value='8'/>" +
                "<Setter Property='MinWidth' Value='8'/>" +
                "<Setter Property='Background' Value='Transparent'/>" +
                "<Setter Property='Template'>" +
                "<Setter.Value>" +
                "<ControlTemplate TargetType='ScrollBar'>" +
                "<Track x:Name='PART_Track' IsDirectionReversed='True'>" +
                "<Track.Thumb>" +
                "<Thumb>" +
                "<Thumb.Template>" +
                "<ControlTemplate TargetType='Thumb'>" +
                "<Border Background='" + hex + "' CornerRadius='4' Margin='1,2,1,2'/>" +
                "</ControlTemplate>" +
                "</Thumb.Template>" +
                "</Thumb>" +
                "</Track.Thumb>" +
                "</Track>" +
                "</ControlTemplate>" +
                "</Setter.Value>" +
                "</Setter>" +
                "<Style.Triggers>" +
                "<Trigger Property='Orientation' Value='Horizontal'>" +
                "<Setter Property='Height' Value='6'/>" +
                "<Setter Property='MinHeight' Value='6'/>" +
                "<Setter Property='Width' Value='Auto'/>" +
                "<Setter Property='Template'>" +
                "<Setter.Value>" +
                "<ControlTemplate TargetType='ScrollBar'>" +
                "<Track x:Name='PART_Track' IsDirectionReversed='False'>" +
                "<Track.Thumb>" +
                "<Thumb>" +
                "<Thumb.Template>" +
                "<ControlTemplate TargetType='Thumb'>" +
                "<Border Background='" + hex + "' CornerRadius='3' Margin='2,1,2,1'/>" +
                "</ControlTemplate>" +
                "</Thumb.Template>" +
                "</Thumb>" +
                "</Track.Thumb>" +
                "</Track>" +
                "</ControlTemplate>" +
                "</Setter.Value>" +
                "</Setter>" +
                "</Trigger>" +
                "</Style.Triggers>" +
                "</Style>";

            return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
        }

        public void SetLanguage(bool vietnamese)
        {
            _isVietnamese = vietnamese;
            ApplyThemeAndLocale();
            RenderCards();
        }

        public void SetTheme(bool dark)
        {
            _isDark = dark;
            _palette = _isDark ? ThemePalette.CreateDark() : ThemePalette.CreateLight();
            ApplyThemeAndLocale();
            RenderCards();
        }

        public void SetCategory(AppCategory category)
        {
            _activeCategory = category;
            RebuildFilterChips();
            RenderCards();
        }

        public void SetRoleFilter(RoleFilter role)
        {
            _activeRole = role;
            RebuildFilterChips();
            RenderCards();
        }

        private void ApplyThemeAndLocale()
        {
            Title = Locale.AppTitle(_isVietnamese);
            RootContainer.Background = _palette.AppBg;
            RootContainer.Resources[typeof(ScrollBar)] = CreateScrollBarStyle();

            // Header
            _headerBorder.Background = _palette.HeaderFooterBg;
            _headerBorder.BorderBrush = _palette.Border;
            _brandTitle.Foreground = _palette.TextPrimary;
            _brandSubtitle.Text = Locale.HeaderSubtitle(_isVietnamese);
            _brandSubtitle.Foreground = _palette.TextSecondary;

            _winBadge.Background = _palette.AccentSoftBg;
            _winBadgeText.Foreground = _palette.AccentText;

            UpdateActionButtons();

            // Language segmented switch
            _langContainer.Background = _palette.ToggleBg;
            StyleLangButton(_langEnBtn, !_isVietnamese);
            StyleLangButton(_langViBtn, _isVietnamese);

            // Theme button
            _themeBtn.Content = Locale.ThemeToggleLabel(_isVietnamese, _isDark);
            _themeBtn.ToolTip = Locale.ThemeTooltip(_isVietnamese, _isDark);
            _themeBtn.Background = _palette.PillNeutralBg;
            _themeBtn.BorderBrush = _palette.BorderStrong;
            _themeBtn.Foreground = _palette.TextPrimary;

            // Search bar & filter bar
            _filterBarBorder.Background = _palette.HeaderFooterBg;
            _filterBarBorder.BorderBrush = _palette.Border;

            _searchBorder.Background = _palette.InputBg;
            _searchBorder.BorderBrush = _palette.Border;
            _searchPlaceholder.Text = Locale.SearchPlaceholder(_isVietnamese);
            _searchPlaceholder.Foreground = _palette.TextMuted;
            _searchBox.Foreground = _palette.TextPrimary;
            _searchBox.CaretBrush = _palette.Accent;
            _searchClearBtn.Background = Brushes.Transparent;
            _searchClearBtn.BorderBrush = Brushes.Transparent;
            _searchClearBtn.Foreground = _palette.TextMuted;

            // Empty state
            _emptyTitle.Text = Locale.EmptyTitle(_isVietnamese);
            _emptyTitle.Foreground = _palette.TextPrimary;
            _emptySubtitle.Text = Locale.EmptySubtitle(_isVietnamese);
            _emptySubtitle.Foreground = _palette.TextSecondary;
            _emptyResetBtn.Content = Locale.ResetFilters(_isVietnamese);
            _emptyResetBtn.Background = _palette.Accent;
            _emptyResetBtn.BorderBrush = _palette.Accent;
            _emptyResetBtn.Foreground = _palette.WhiteText;

            // Footer
            _footerBorder.Background = _palette.HeaderFooterBg;
            _footerBorder.BorderBrush = _palette.Border;
            _footerCaption.Text = string.IsNullOrEmpty(_statusOverride)
                ? Locale.FooterCaption(_isVietnamese)
                : _statusOverride;
            _footerCaption.Foreground = string.IsNullOrEmpty(_statusOverride)
                ? _palette.TextSecondary
                : _palette.AccentText;

            _footerCountPill.Background = _palette.AccentSoftBg;
            _footerCountText.Foreground = _palette.AccentText;

            RebuildFilterChips();
        }

        private void StyleLangButton(Button btn, bool active)
        {
            if (active)
            {
                btn.Background = _palette.Accent;
                btn.BorderBrush = _palette.Accent;
                btn.Foreground = _palette.WhiteText;
            }
            else
            {
                btn.Background = Brushes.Transparent;
                btn.BorderBrush = Brushes.Transparent;
                btn.Foreground = _palette.TextSecondary;
            }
        }

        private bool AreAllStarterSelected()
        {
            List<AppItem> starters = _allApps.Where(a => a.IsStarterPack).ToList();
            if (starters.Count == 0) return false;
            return starters.All(a => _selectedIds.Contains(a.Id));
        }

        private void UpdateActionButtons()
        {
            bool allStarter = AreAllStarterSelected();
            _starterBtn.Content = Locale.StarterButton(_isVietnamese, allStarter);
            if (allStarter)
            {
                _starterBtn.Background = _palette.SuccessBg;
                _starterBtn.BorderBrush = _palette.SuccessText;
                _starterBtn.Foreground = _palette.SuccessText;
            }
            else
            {
                _starterBtn.Background = _palette.AccentSoftBg;
                _starterBtn.BorderBrush = _palette.Accent;
                _starterBtn.Foreground = _palette.AccentText;
            }

            if (_selectedIds.Count > 0)
            {
                _openSelectedBtn.Visibility = Visibility.Visible;
                _clearSelectedBtn.Visibility = Visibility.Visible;

                _openSelectedBtn.Content = Locale.OpenSelected(_isVietnamese, _selectedIds.Count);
                _openSelectedBtn.Background = _palette.Accent;
                _openSelectedBtn.BorderBrush = _palette.Accent;
                _openSelectedBtn.Foreground = _palette.WhiteText;

                _clearSelectedBtn.Content = Locale.ClearButton(_isVietnamese);
                _clearSelectedBtn.Background = _palette.PillNeutralBg;
                _clearSelectedBtn.BorderBrush = _palette.BorderStrong;
                _clearSelectedBtn.Foreground = _palette.TextSecondary;
            }
            else
            {
                _openSelectedBtn.Visibility = Visibility.Collapsed;
                _clearSelectedBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void RebuildFilterChips()
        {
            // Category tabs
            _categoryPanel.Children.Clear();
            AppCategory[] categories = new AppCategory[]
            {
                AppCategory.All,
                AppCategory.Basic,
                AppCategory.Advanced,
                AppCategory.Student,
                AppCategory.Work
            };

            for (int i = 0; i < categories.Length; i++)
            {
                AppCategory cat = categories[i];
                int count = cat == AppCategory.All
                    ? _allApps.Count
                    : _allApps.Count(a => a.Category == cat);

                bool isActive = (_activeCategory == cat);
                Button tab = CreateFlatButton(12, 7, 8, isActive ? FontWeights.SemiBold : FontWeights.Medium, 12.5);
                tab.Margin = new Thickness(0, 0, 8, 0);
                tab.Content = string.Format("{0} ({1})", Locale.CategoryLabel(cat, _isVietnamese), count);

                if (isActive)
                {
                    tab.Background = _palette.Accent;
                    tab.BorderBrush = _palette.Accent;
                    tab.Foreground = _palette.WhiteText;
                }
                else
                {
                    tab.Background = _palette.PillNeutralBg;
                    tab.BorderBrush = _palette.Border;
                    tab.Foreground = _palette.PillNeutralText;
                }

                AppCategory capturedCat = cat;
                tab.Click += delegate
                {
                    _activeCategory = capturedCat;
                    RebuildFilterChips();
                    RenderCards();
                };
                _categoryPanel.Children.Add(tab);
            }

            // Role chips
            _rolePanel.Children.Clear();
            RoleFilter[] roles = new RoleFilter[]
            {
                RoleFilter.All,
                RoleFilter.Starter,
                RoleFilter.Office,
                RoleFilter.Finance,
                RoleFilter.DevIT,
                RoleFilter.Creative,
                RoleFilter.Engineering,
                RoleFilter.Academic
            };

            for (int i = 0; i < roles.Length; i++)
            {
                RoleFilter role = roles[i];
                bool isActive = (_activeRole == role);
                Button chip = CreateFlatButton(12, 5, 13, isActive ? FontWeights.SemiBold : FontWeights.Medium, 11.5);
                chip.Margin = new Thickness(0, 0, 7, 4);
                chip.Content = Locale.RoleLabel(role, _isVietnamese);

                if (isActive)
                {
                    chip.Background = _palette.AccentSoftBg;
                    chip.BorderBrush = _palette.Accent;
                    chip.Foreground = _palette.AccentText;
                }
                else
                {
                    chip.Background = Brushes.Transparent;
                    chip.BorderBrush = _palette.Border;
                    chip.Foreground = _palette.TextSecondary;
                }

                RoleFilter capturedRole = role;
                chip.Click += delegate
                {
                    _activeRole = capturedRole;
                    RebuildFilterChips();
                    RenderCards();
                };
                _rolePanel.Children.Add(chip);
            }
        }

        private List<AppItem> GetFilteredApps()
        {
            string q = (_searchQuery ?? "").Trim().ToLowerInvariant();
            List<AppItem> filtered = new List<AppItem>();

            for (int i = 0; i < _allApps.Count; i++)
            {
                AppItem app = _allApps[i];

                if (_activeCategory != AppCategory.All && app.Category != _activeCategory)
                {
                    continue;
                }

                if (_activeRole == RoleFilter.Starter)
                {
                    if (!app.IsStarterPack && app.Role != RoleFilter.Starter) continue;
                }
                else if (_activeRole != RoleFilter.All && app.Role != _activeRole)
                {
                    continue;
                }

                if (q.Length > 0)
                {
                    string roleEn = Locale.RoleLabel(app.Role, false).ToLowerInvariant();
                    string roleVi = Locale.RoleLabel(app.Role, true).ToLowerInvariant();
                    bool match =
                        app.Name.ToLowerInvariant().Contains(q) ||
                        app.CaptionEn.ToLowerInvariant().Contains(q) ||
                        app.CaptionVi.ToLowerInvariant().Contains(q) ||
                        app.DisplayDomain.ToLowerInvariant().Contains(q) ||
                        app.PricingTagEn.ToLowerInvariant().Contains(q) ||
                        app.PricingTagVi.ToLowerInvariant().Contains(q) ||
                        roleEn.Contains(q) ||
                        roleVi.Contains(q);

                    if (!match) continue;
                }

                filtered.Add(app);
            }
            return filtered;
        }

        private void RenderCards()
        {
            List<AppItem> filtered = GetFilteredApps();
            _cardsGrid.Children.Clear();

            UpdateGridColumns(_scrollViewer.ActualWidth > 0 ? _scrollViewer.ActualWidth : Width);

            if (filtered.Count == 0)
            {
                _scrollViewer.Visibility = Visibility.Collapsed;
                _emptyStatePanel.Visibility = Visibility.Visible;
            }
            else
            {
                _scrollViewer.Visibility = Visibility.Visible;
                _emptyStatePanel.Visibility = Visibility.Collapsed;

                for (int i = 0; i < filtered.Count; i++)
                {
                    _cardsGrid.Children.Add(BuildAppCard(filtered[i]));
                }
            }

            _footerCountText.Text = Locale.ShowingCount(_isVietnamese, filtered.Count, _allApps.Count);
        }

        private Border BuildAppCard(AppItem item)
        {
            bool isSelected = _selectedIds.Contains(item.Id);

            Border card = new Border();
            card.CornerRadius = new CornerRadius(12);
            card.BorderThickness = new Thickness(1);
            card.Padding = new Thickness(15);
            card.Margin = new Thickness(6);
            card.Cursor = Cursors.Hand;
            card.Background = isSelected ? _palette.CardSelectedBg : _palette.CardBg;
            card.BorderBrush = isSelected ? _palette.Accent : _palette.Border;

            Grid cardGrid = new Grid();
            cardGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Top row
            cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Caption
            cardGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Bottom bar

            // TOP ROW: Brand Monogram + Title/Badges + Select Toggle
            Grid topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border iconBadge = new Border();
            iconBadge.Width = 42;
            iconBadge.Height = 42;
            iconBadge.CornerRadius = new CornerRadius(10);
            iconBadge.Background = ThemePalette.AlphaBrushFromHex(item.AccentHex, _isDark ? (byte)52 : (byte)28);
            iconBadge.BorderBrush = ThemePalette.AlphaBrushFromHex(item.AccentHex, _isDark ? (byte)110 : (byte)65);
            iconBadge.BorderThickness = new Thickness(1);
            iconBadge.VerticalAlignment = VerticalAlignment.Top;

            TextBlock monoText = new TextBlock();
            monoText.Text = item.Monogram;
            monoText.FontSize = 14.5;
            monoText.FontWeight = FontWeights.Bold;
            monoText.Foreground = _isDark
                ? LightenBrush(item.AccentHex, 0.30)
                : ThemePalette.BrushFromHex(item.AccentHex);
            monoText.HorizontalAlignment = HorizontalAlignment.Center;
            monoText.VerticalAlignment = VerticalAlignment.Center;
            iconBadge.Child = monoText;
            Grid.SetColumn(iconBadge, 0);
            topRow.Children.Add(iconBadge);

            StackPanel titleMeta = new StackPanel();
            titleMeta.Margin = new Thickness(12, 0, 8, 0);
            titleMeta.VerticalAlignment = VerticalAlignment.Center;

            TextBlock nameText = new TextBlock();
            nameText.Text = item.Name;
            nameText.FontSize = 15;
            nameText.FontWeight = FontWeights.SemiBold;
            nameText.Foreground = _palette.TextPrimary;
            nameText.TextTrimming = TextTrimming.CharacterEllipsis;
            titleMeta.Children.Add(nameText);

            StackPanel pillsRow = new StackPanel();
            pillsRow.Orientation = Orientation.Horizontal;
            pillsRow.Margin = new Thickness(0, 4, 0, 0);

            // Pricing tag pill
            Border pricePill = new Border();
            pricePill.CornerRadius = new CornerRadius(5);
            pricePill.Padding = new Thickness(6, 1.5, 6, 1.5);
            pricePill.Background = _palette.PillNeutralBg;

            TextBlock priceText = new TextBlock();
            priceText.Text = _isVietnamese ? item.PricingTagVi : item.PricingTagEn;
            priceText.FontSize = 10.5;
            priceText.FontWeight = FontWeights.Medium;
            priceText.Foreground = _palette.PillNeutralText;
            pricePill.Child = priceText;
            pillsRow.Children.Add(pricePill);

            // Role badge pill
            Border rolePill = new Border();
            rolePill.CornerRadius = new CornerRadius(5);
            rolePill.Padding = new Thickness(6, 1.5, 6, 1.5);
            rolePill.Margin = new Thickness(5, 0, 0, 0);
            rolePill.Background = _palette.AccentSoftBg;

            TextBlock roleText = new TextBlock();
            roleText.Text = Locale.RoleBadgeShort(item.Role, _isVietnamese);
            roleText.FontSize = 10.5;
            roleText.FontWeight = FontWeights.SemiBold;
            roleText.Foreground = _palette.AccentText;
            rolePill.Child = roleText;
            pillsRow.Children.Add(rolePill);

            titleMeta.Children.Add(pillsRow);
            Grid.SetColumn(titleMeta, 1);
            topRow.Children.Add(titleMeta);

            // Multi-select toggle button (+ / ✓)
            Button selectBtn = CreateFlatButton(0, 0, 7, FontWeights.Bold, 12.5);
            selectBtn.Width = 26;
            selectBtn.Height = 26;
            selectBtn.VerticalAlignment = VerticalAlignment.Top;
            selectBtn.Content = isSelected ? "✓" : "+";
            selectBtn.ToolTip = Locale.SelectTooltip(_isVietnamese, isSelected);
            if (isSelected)
            {
                selectBtn.Background = _palette.Accent;
                selectBtn.BorderBrush = _palette.Accent;
                selectBtn.Foreground = _palette.WhiteText;
            }
            else
            {
                selectBtn.Background = _palette.InputBg;
                selectBtn.BorderBrush = _palette.BorderStrong;
                selectBtn.Foreground = _palette.TextSecondary;
            }

            AppItem capturedItem = item;
            selectBtn.Click += delegate (object s, RoutedEventArgs e)
            {
                e.Handled = true;
                if (_selectedIds.Contains(capturedItem.Id))
                {
                    _selectedIds.Remove(capturedItem.Id);
                }
                else
                {
                    _selectedIds.Add(capturedItem.Id);
                }
                UpdateActionButtons();
                RenderCards();
            };

            Grid.SetColumn(selectBtn, 2);
            topRow.Children.Add(selectBtn);

            Grid.SetRow(topRow, 0);
            cardGrid.Children.Add(topRow);

            // MIDDLE ROW: Small caption underneath each app
            TextBlock captionText = new TextBlock();
            captionText.Text = _isVietnamese ? item.CaptionVi : item.CaptionEn;
            captionText.FontSize = 12.2;
            captionText.LineHeight = 17.5;
            captionText.TextWrapping = TextWrapping.Wrap;
            captionText.Foreground = _palette.TextSecondary;
            captionText.Margin = new Thickness(0, 12, 0, 12);
            captionText.MinHeight = 36;
            Grid.SetRow(captionText, 1);
            cardGrid.Children.Add(captionText);

            // BOTTOM ROW: Official domain + Official Website CTA
            Border divider = new Border();
            divider.BorderThickness = new Thickness(0, 1, 0, 0);
            divider.BorderBrush = _palette.Border;
            divider.Padding = new Thickness(0, 10, 0, 0);

            Grid bottomRow = new Grid();
            bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel domainStack = new StackPanel();
            domainStack.Orientation = Orientation.Horizontal;
            domainStack.VerticalAlignment = VerticalAlignment.Center;
            domainStack.ToolTip = item.OfficialUrl;

            Ellipse dot = new Ellipse();
            dot.Width = 6.5;
            dot.Height = 6.5;
            dot.Fill = _palette.SuccessText;
            dot.Margin = new Thickness(0, 1, 6, 0);
            dot.VerticalAlignment = VerticalAlignment.Center;
            domainStack.Children.Add(dot);

            TextBlock domainText = new TextBlock();
            domainText.Text = item.DisplayDomain;
            domainText.FontSize = 11.2;
            domainText.Foreground = _palette.TextMuted;
            domainText.TextTrimming = TextTrimming.CharacterEllipsis;
            domainText.VerticalAlignment = VerticalAlignment.Center;
            domainStack.Children.Add(domainText);

            Grid.SetColumn(domainStack, 0);
            bottomRow.Children.Add(domainStack);

            Button openBtn = CreateFlatButton(10, 5, 7, FontWeights.SemiBold, 11.5);
            openBtn.Content = Locale.OfficialWebsiteButton(_isVietnamese);
            openBtn.Margin = new Thickness(8, 0, 0, 0);
            openBtn.ToolTip = item.OfficialUrl;
            openBtn.Background = _palette.AccentSoftBg;
            openBtn.BorderBrush = ThemePalette.AlphaBrushFromHex(_isDark ? "#60A5FA" : "#BFDBFE", _isDark ? (byte)110 : (byte)200);
            openBtn.Foreground = _palette.AccentText;

            openBtn.Click += delegate (object s, RoutedEventArgs e)
            {
                e.Handled = true;
                OpenOfficialUrl(capturedItem.OfficialUrl);
            };

            Grid.SetColumn(openBtn, 1);
            bottomRow.Children.Add(openBtn);

            divider.Child = bottomRow;
            Grid.SetRow(divider, 2);
            cardGrid.Children.Add(divider);

            card.Child = cardGrid;

            // Hover highlight & card click
            card.MouseEnter += delegate
            {
                card.BorderBrush = _palette.HoverBorder;
                card.Background = _selectedIds.Contains(capturedItem.Id)
                    ? _palette.CardSelectedBg
                    : _palette.CardHoverBg;
            };
            card.MouseLeave += delegate
            {
                bool sel = _selectedIds.Contains(capturedItem.Id);
                card.BorderBrush = sel ? _palette.Accent : _palette.Border;
                card.Background = sel ? _palette.CardSelectedBg : _palette.CardBg;
            };
            card.MouseLeftButtonUp += delegate (object s, MouseButtonEventArgs e)
            {
                OpenOfficialUrl(capturedItem.OfficialUrl);
            };

            return card;
        }

        private static SolidColorBrush LightenBrush(string hex, double amount)
        {
            Color c = (Color)ColorConverter.ConvertFromString(hex);
            byte r = (byte)Math.Min(255, (int)(c.R + (255 - c.R) * amount));
            byte g = (byte)Math.Min(255, (int)(c.G + (255 - c.G) * amount));
            byte b = (byte)Math.Min(255, (int)(c.B + (255 - c.B) * amount));
            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        private void UpdateGridColumns(double availableWidth)
        {
            int cols;
            if (availableWidth >= 1340) cols = 4;
            else if (availableWidth >= 920) cols = 3;
            else cols = 2;

            if (_cardsGrid.Columns != cols)
            {
                _cardsGrid.Columns = cols;
            }
        }

        private void OpenOfficialUrl(string url)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
            {
                MessageBox.Show(
                    this,
                    Locale.ErrorOpenMessage(_isVietnamese, url, "Invalid HTTPS URL."),
                    Locale.ErrorTitle(_isVietnamese),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(uri.AbsoluteUri);
                psi.UseShellExecute = true;
                Process.Start(psi);
                ShowTransientStatus(Locale.OpenedStatus(_isVietnamese, uri.AbsoluteUri));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    Locale.ErrorOpenMessage(_isVietnamese, uri.AbsoluteUri, ex.Message),
                    Locale.ErrorTitle(_isVietnamese),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ShowTransientStatus(string message)
        {
            _statusOverride = message;
            _footerCaption.Text = message;
            _footerCaption.Foreground = _palette.AccentText;

            if (_statusTimer == null)
            {
                _statusTimer = new DispatcherTimer();
                _statusTimer.Interval = TimeSpan.FromSeconds(5);
                _statusTimer.Tick += delegate
                {
                    _statusTimer.Stop();
                    _statusOverride = null;
                    _footerCaption.Text = Locale.FooterCaption(_isVietnamese);
                    _footerCaption.Foreground = _palette.TextSecondary;
                };
            }
            else
            {
                _statusTimer.Stop();
            }
            _statusTimer.Start();
        }

        // Event handlers
        private void OnScrollViewerSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateGridColumns(e.NewSize.Width);
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_updatingSearchBox) return;
            _searchQuery = _searchBox.Text ?? "";
            bool hasText = _searchQuery.Length > 0;
            _searchPlaceholder.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
            _searchClearBtn.Visibility = hasText ? Visibility.Visible : Visibility.Collapsed;
            RenderCards();
        }

        private void OnSearchClearClick(object sender, RoutedEventArgs e)
        {
            _updatingSearchBox = true;
            _searchBox.Text = "";
            _updatingSearchBox = false;
            _searchQuery = "";
            _searchPlaceholder.Visibility = Visibility.Visible;
            _searchClearBtn.Visibility = Visibility.Collapsed;
            RenderCards();
        }

        private void OnResetFiltersClick(object sender, RoutedEventArgs e)
        {
            _updatingSearchBox = true;
            _searchBox.Text = "";
            _updatingSearchBox = false;
            _searchQuery = "";
            _searchPlaceholder.Visibility = Visibility.Visible;
            _searchClearBtn.Visibility = Visibility.Collapsed;
            _activeCategory = AppCategory.All;
            _activeRole = RoleFilter.All;
            RebuildFilterChips();
            RenderCards();
        }

        private void OnLangEnClick(object sender, RoutedEventArgs e)
        {
            if (_isVietnamese)
            {
                SetLanguage(false);
            }
        }

        private void OnLangViClick(object sender, RoutedEventArgs e)
        {
            if (!_isVietnamese)
            {
                SetLanguage(true);
            }
        }

        private void OnThemeToggleClick(object sender, RoutedEventArgs e)
        {
            SetTheme(!_isDark);
        }

        private void OnStarterPackClick(object sender, RoutedEventArgs e)
        {
            List<AppItem> starters = _allApps.Where(a => a.IsStarterPack).ToList();
            if (AreAllStarterSelected())
            {
                for (int i = 0; i < starters.Count; i++)
                {
                    _selectedIds.Remove(starters[i].Id);
                }
            }
            else
            {
                for (int i = 0; i < starters.Count; i++)
                {
                    _selectedIds.Add(starters[i].Id);
                }
            }
            UpdateActionButtons();
            RenderCards();
        }

        private void OnClearSelectedClick(object sender, RoutedEventArgs e)
        {
            _selectedIds.Clear();
            UpdateActionButtons();
            RenderCards();
        }

        private void OnOpenSelectedClick(object sender, RoutedEventArgs e)
        {
            List<AppItem> toOpen = _allApps.Where(a => _selectedIds.Contains(a.Id)).ToList();
            if (toOpen.Count == 0) return;

            if (toOpen.Count > 5)
            {
                MessageBoxResult res = MessageBox.Show(
                    this,
                    Locale.ConfirmBatchMessage(_isVietnamese, toOpen.Count),
                    Locale.ConfirmBatchTitle(_isVietnamese),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (res != MessageBoxResult.Yes) return;
            }

            for (int i = 0; i < toOpen.Count; i++)
            {
                OpenOfficialUrl(toOpen[i].OfficialUrl);
            }
        }
    }
}
