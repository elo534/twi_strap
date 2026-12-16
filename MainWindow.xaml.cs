using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace TwiStrap
{
    public partial class MainWindow : Window
    {
        private readonly string appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TWI_STRAP");

        private string settingsFile = "";
        private string flagsFile = "";
        private string modsFolder = "";

        private readonly Dictionary<string, bool> preferences = new();

        private TextBox? flagEditor;

        private readonly Brush panelBrush = CreateBrush("#191919");
        private readonly Brush borderBrush = CreateBrush("#303030");

        public MainWindow()
        {
            InitializeComponent();

            settingsFile = Path.Combine(appFolder, "settings.json");
            flagsFile = Path.Combine(appFolder, "FastFlags.json");
            modsFolder = Path.Combine(appFolder, "Mods");

            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(modsFolder);

            LoadSettings();
        }

        private static SolidColorBrush CreateBrush(string color)
        {
            return new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color)!);
        }

        // HOME

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "TWI_STRAP SIGMA\nVersion 1.0\n\nYour Roblox. Your launcher.",
                "About twi_strap",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Discord_Click(object sender, RoutedEventArgs e)
        {
            OpenUrl("https://discord.gg/aDfAPFDgQ");
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            OpenUrl("https://github.com/elo534/twi_strap");
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsWindow();
        }

        private void ShowSettingsWindow()
        {
            var window = new Window
            {
                Title = "TWI_STRAP Settings",
                Width = 900,
                Height = 650,
                MinWidth = 750,
                MinHeight = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = CreateBrush("#101010"),
                Foreground = Brushes.White
            };

            var root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
            root.ColumnDefinitions.Add(new ColumnDefinition());

            var sidebar = new StackPanel
            {
                Background = CreateBrush("#151515"),
                Margin = new Thickness(0),
                Width = 230
            };

            var contentArea = new Grid();
            contentArea.Margin = new Thickness(25);

            var contentStack = new StackPanel();

            var title = new TextBlock
            {
                Text = "Settings",
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 8)
            };

            var subtitle = new TextBlock
            {
                Text = "Configure TWI_STRAP SIGMA.",
                FontSize = 13,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 22)
            };

            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = contentStack
            };

            contentArea.Children.Add(title);
            contentArea.Children.Add(subtitle);
            contentArea.Children.Add(scroll);

            var scrollSidebar = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = sidebar
            };

            Grid.SetColumn(scrollSidebar, 0);
            Grid.SetColumn(contentArea, 1);

            root.Children.Add(scrollSidebar);
            root.Children.Add(contentArea);

            window.Content = root;

            void ShowPage(string page)
            {
                title.Text = page;
                subtitle.Text = GetSubtitle(page);
                contentStack.Children.Clear();

                switch (page)
                {
                    case "FastFlag Settings":
                        BuildFastFlagSettings(contentStack);
                        break;

                    case "FastFlag Editor":
                        BuildFastFlagEditor(contentStack);
                        break;

                    case "FastFlag Profiles":
                        BuildProfiles(contentStack);
                        break;

                    case "FastFlag Presets":
                        BuildPresets(contentStack);
                        break;

                    case "Import / Export":
                        BuildImportExport(contentStack);
                        break;

                    case "My Mods":
                    case "Mod Manager":
                        BuildModManager(contentStack);
                        break;

                    case "Preset Mods":
                        BuildPresetMods(contentStack);
                        break;

                    case "Community Mods":
                        BuildCommunityMods(contentStack);
                        break;

                    case "Mod Generator":
                        BuildModGenerator(contentStack);
                        break;

                    case "Mod Settings":
                        BuildModSettings(contentStack);
                        break;

                    case "Mod Backup":
                        BuildModBackup(contentStack);
                        break;

                    case "Roblox Manager":
                        BuildRobloxManager(contentStack);
                        break;

                    case "Roblox Settings":
                        BuildRobloxSettings(contentStack);
                        break;

                    case "Roblox Optimization":
                        BuildOptimization(contentStack);
                        break;

                    case "Graphics Settings":
                        BuildGraphicsSettings(contentStack);
                        break;

                    case "Installation Manager":
                        BuildInstallationManager(contentStack);
                        break;

                    case "Appearance":
                        BuildAppearance(contentStack);
                        break;

                    case "Settings":
                        BuildGeneralSettings(contentStack);
                        break;

                    case "About":
                        BuildAbout(contentStack);
                        break;

                    case "Updates":
                        BuildUpdates(contentStack);
                        break;

                    case "Logs":
                        BuildLogs(contentStack);
                        break;

                    default:
                        AddHeading(contentStack, page);
                        AddNote(contentStack, "This section is ready for development.");
                        break;
                }
            }

            void AddNavigation(string section, params string[] pages)
            {
                sidebar.Children.Add(new TextBlock
                {
                    Text = section,
                    Foreground = Brushes.Gray,
                    FontWeight = FontWeights.Bold,
                    FontSize = 11,
                    Margin = new Thickness(15, 17, 10, 7)
                });

                foreach (string page in pages)
                {
                    var button = new Button
                    {
                        Content = page,
                        Tag = page,
                        Height = 36,
                        Margin = new Thickness(8, 2, 8, 2),
                        Padding = new Thickness(10, 0, 5, 0),
                        HorizontalContentAlignment = HorizontalAlignment.Left,
                        Background = Brushes.Transparent,
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Cursor = System.Windows.Input.Cursors.Hand
                    };

                    button.Click += (_, _) => ShowPage(page);
                    sidebar.Children.Add(button);
                }
            }

            AddNavigation("FASTFLAGS",
                "FastFlag Settings",
                "FastFlag Editor",
                "FastFlag Profiles",
                "FastFlag Presets",
                "Import / Export");

            AddNavigation("ROBLOX MODS",
                "My Mods",
                "Preset Mods",
                "Community Mods",
                "Mod Generator",
                "Mod Manager",
                "Mod Settings",
                "Mod Backup");

            AddNavigation("ROBLOX",
                "Roblox Manager",
                "Roblox Settings",
                "Roblox Optimization",
                "Graphics Settings",
                "Installation Manager");

            AddNavigation("APPLICATION",
                "Appearance",
                "Settings",
                "About",
                "Updates",
                "Logs");

            ShowPage("Settings");
            window.ShowDialog();
        }

        private string GetSubtitle(string page)
        {
            return page switch
            {
                "FastFlag Settings" => "Manage your Roblox FastFlags.",
                "FastFlag Editor" => "Edit and manage JSON configuration.",
                "FastFlag Profiles" => "Manage saved configurations.",
                "My Mods" => "Manage local mod files.",
                "Roblox Optimization" => "Configure optimization preferences.",
                "Appearance" => "Customize your launcher.",
                "Settings" => "Configure TWI_STRAP SIGMA.",
                "About" => "Information about TWI_STRAP.",
                _ => "TWI_STRAP SIGMA • Version 1.0"
            };
        }

        // ROBLOX LAUNCHER

        private string? FindRoblox(string executable)
        {
            string root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Roblox",
                "Versions");

            if (!Directory.Exists(root))
                return null;

            return Directory.GetDirectories(root)
                .OrderByDescending(Directory.GetLastWriteTime)
                .Select(folder => Path.Combine(folder, executable))
                .FirstOrDefault(File.Exists);
        }

        private void LaunchRoblox_Click(object sender, RoutedEventArgs e)
        {
            LaunchProgram("RobloxPlayerBeta.exe");
        }

        private void Studio_Click(object sender, RoutedEventArgs e)
        {
            LaunchProgram("RobloxStudioBeta.exe");
        }

        private void LaunchProgram(string executable)
        {
            string? path = FindRoblox(executable);

            if (path == null)
            {
                MessageBox.Show(
                    executable + " was not found.\nPlease install Roblox first.",
                    "TWI_STRAP",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });

                if (executable == "RobloxPlayerBeta.exe")
                {
                    preferences["HasPlayed"] = true;
                    SaveSettings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Launch error");
            }
        }

        // FASTFLAGS

        private void BuildFastFlagSettings(Panel panel)
        {
            AddHeading(panel, "FastFlag Settings");
            AddNote(panel, "Manage your local FastFlag configuration.");

            AddAction(panel, "Open FastFlag Editor",
                () => ShowStandaloneSettingsPage("FastFlag Editor"));

            AddAction(panel, "Open FastFlags folder",
                () => OpenFolder(appFolder));
        }

        private void BuildFastFlagEditor(Panel panel)
        {
            AddHeading(panel, "FastFlag JSON Editor");

            string json = File.Exists(flagsFile)
                ? File.ReadAllText(flagsFile)
                : "{}";

            flagEditor = new TextBox
            {
                Text = json,
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                MinHeight = 300,
                Padding = new Thickness(12),
                Background = CreateBrush("#181818"),
                Foreground = Brushes.White,
                BorderBrush = borderBrush
            };

            panel.Children.Add(flagEditor);

            AddAction(panel, "SAVE FASTFLAGS", SaveFlags);
            AddAction(panel, "IMPORT JSON", ImportFlags);
            AddAction(panel, "EXPORT JSON", ExportFlags);
            AddAction(panel, "DELETE ALL", DeleteFlags);
        }

        private void ShowStandaloneSettingsPage(string page)
        {
            MessageBox.Show(
                "Open Settings and select " + page + " from the sidebar.",
                "TWI_STRAP");
        }

        private void SaveFlags()
        {
            try
            {
                if (flagEditor == null)
                    return;

                using var document = JsonDocument.Parse(flagEditor.Text);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new Exception("JSON root must be an object.");

                File.WriteAllText(flagsFile, flagEditor.Text);
                MessageBox.Show("FastFlags saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "FastFlags error");
            }
        }

        private void ImportFlags()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);
                using var document = JsonDocument.Parse(json);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new Exception("JSON root must be an object.");

                if (flagEditor != null)
                    flagEditor.Text = json;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Import error");
            }
        }

        private void ExportFlags()
        {
            if (flagEditor == null)
                return;

            var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "FastFlags.json"
            };

            if (dialog.ShowDialog() == true)
                File.WriteAllText(dialog.FileName, flagEditor.Text);
        }

        private void DeleteFlags()
        {
            if (MessageBox.Show(
                "Delete all FastFlags?",
                "Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            if (flagEditor != null)
                flagEditor.Text = "{}";
        }

        private void BuildProfiles(Panel panel)
        {
            AddHeading(panel, "FastFlag Profiles");
            AddNote(panel, "Profiles are local configuration files.");

            AddAction(panel, "Open profiles folder", () =>
                OpenFolder(Path.Combine(appFolder, "Profiles")));
        }

        private void BuildPresets(Panel panel)
        {
            AddHeading(panel, "FastFlag Presets");
            AddNote(panel, "Preset management will be expanded in a future version.");
        }

        private void BuildImportExport(Panel panel)
        {
            AddHeading(panel, "Import / Export");
            AddNote(panel, "Open FastFlag Editor to import or export JSON.");
        }

        // MODS

        private void BuildModManager(Panel panel)
        {
            AddHeading(panel, "Local Mods");
            AddNote(panel, "Files are stored locally by TWI_STRAP. This does not install them into Roblox.");

            AddAction(panel, "Import mod file", ImportMod);
            AddAction(panel, "Open Mods folder", () => OpenFolder(modsFolder));

            foreach (string file in Directory.GetFiles(modsFolder))
            {
                AddInfoCard(panel,
                    Path.GetFileName(file),
                    new FileInfo(file).Length.ToString("N0") + " bytes");
            }
        }

        private void ImportMod()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Import mod file",
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string destination = Path.Combine(
                    modsFolder,
                    Path.GetFileName(dialog.FileName));

                File.Copy(dialog.FileName, destination, true);
                MessageBox.Show("File copied to TWI_STRAP Mods folder.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mod import error");
            }
        }

        private void BuildPresetMods(Panel panel)
        {
            AddHeading(panel, "Preset Mods");
            AddNote(panel, "Preset mod collection is planned.");
        }

        private void BuildCommunityMods(Panel panel)
        {
            AddHeading(panel, "Community Mods");
            AddNote(panel, "Community mod browser is planned.");
            AddAction(panel, "Open GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));
        }

        private void BuildModGenerator(Panel panel)
        {
            AddHeading(panel, "Mod Generator");
            AddNote(panel, "Mod generator is planned.");
        }

        private void BuildModSettings(Panel panel)
        {
            AddHeading(panel, "Mod Settings");
            AddToggle(panel, "Enable mod management", "ModsEnabled", true);
            AddToggle(panel, "Keep mod backups", "ModBackups", true);
        }

        private void BuildModBackup(Panel panel)
        {
            AddHeading(panel, "Mod Backup");

            AddAction(panel, "Create backup", () =>
            {
                string backup = Path.Combine(
                    appFolder,
                    "Backups",
                    DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));

                Directory.CreateDirectory(backup);

                foreach (string file in Directory.GetFiles(modsFolder))
                {
                    File.Copy(file,
                        Path.Combine(backup, Path.GetFileName(file)),
                        true);
                }

                MessageBox.Show("Backup created:\n" + backup);
            });
        }

        // ROBLOX

        private void BuildRobloxManager(Panel panel)
        {
            AddHeading(panel, "Roblox Manager");
            AddInfoCard(panel, "Roblox Player",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");
            AddInfoCard(panel, "Roblox Studio",
                FindRoblox("RobloxStudioBeta.exe") ?? "Not detected");

            AddAction(panel, "Launch Roblox",
                () => LaunchProgram("RobloxPlayerBeta.exe"));

            AddAction(panel, "Launch Studio",
                () => LaunchProgram("RobloxStudioBeta.exe"));
        }

        private void BuildRobloxSettings(Panel panel)
        {
            AddHeading(panel, "Roblox Settings");
            AddInfoCard(panel, "Roblox installation",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");

            AddAction(panel, "Open Roblox folder", () =>
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Roblox");

                OpenFolder(folder);
            });
        }

        private void BuildOptimization(Panel panel)
        {
            AddHeading(panel, "Roblox Optimization");
            AddNote(panel, "Preferences do not guarantee higher FPS or lower ping.");
            AddToggle(panel, "Display FPS preference", "DisplayFPS", false);
            AddToggle(panel, "Keep optimization backups", "OptimizationBackups", true);
        }

        private void BuildGraphicsSettings(Panel panel)
        {
            AddHeading(panel, "Graphics Settings");
            AddNote(panel, "Graphics configuration is not automatically applied to Roblox.");
            AddAction(panel, "Open FastFlag Editor", () =>
                ShowStandaloneSettingsPage("FastFlag Editor"));
        }

        private void BuildInstallationManager(Panel panel)
        {
            AddHeading(panel, "Installation Manager");
            AddInfoCard(panel, "Roblox Player",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");
            AddInfoCard(panel, "Roblox Studio",
                FindRoblox("RobloxStudioBeta.exe") ?? "Not detected");
        }

        // APPLICATION

        private void BuildAppearance(Panel panel)
        {
            AddHeading(panel, "Appearance");
            AddInfoCard(panel, "Theme", "Black & White");
            AddNote(panel, "Custom backgrounds and additional appearance options are planned.");
            AddToggle(panel, "Enable dark theme", "DarkTheme", true);
        }

        private void BuildGeneralSettings(Panel panel)
        {
            AddHeading(panel, "TWI_STRAP SIGMA");
            AddInfoCard(panel, "Version", "1.0");
            AddInfoCard(panel, "Application data", appFolder);

            AddToggle(panel, "Automatically save settings", "AutoSave", true);
            AddToggle(panel, "Keep configuration backups", "KeepBackups", true);

            AddAction(panel, "OPEN APP DATA FOLDER",
                () => OpenFolder(appFolder));

            AddAction(panel, "SAVE SETTINGS", SaveSettings);

            AddAction(panel, "RESET SETTINGS", () =>
            {
                if (MessageBox.Show(
                    "Reset application preferences?",
                    "Confirm",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;

                preferences.Clear();
                SaveSettings();
                MessageBox.Show("Settings reset.");
            });
        }

        private void BuildAbout(Panel panel)
        {
            AddHeading(panel, "TWI_STRAP SIGMA");
            AddInfoCard(panel, "Version", "1.0");
            AddInfoCard(panel, "Tagline", "Your Roblox. Your launcher.");

            AddAction(panel, "GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));

            AddAction(panel, "Discord",
                () => OpenUrl("https://discord.gg/aDfAPFDgQ"));
        }

        private void BuildUpdates(Panel panel)
        {
            AddHeading(panel, "Updates");
            AddNote(panel, "Check GitHub for published releases.");
            AddAction(panel, "Open GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));
        }

        private void BuildLogs(Panel panel)
        {
            AddHeading(panel, "Logs");
            AddInfoCard(panel, "Application data", appFolder);
            AddAction(panel, "Open App Data folder",
                () => OpenFolder(appFolder));
        }

        // REUSABLE UI

        private void AddHeading(Panel panel, string text)
        {
            panel.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 12, 0, 12)
            });
        }

        private void AddNote(Panel panel, string text)
        {
            panel.Children.Add(new Border
            {
                Background = panelBrush,
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14),
                Margin = new Thickness(0, 0, 0, 12),
                Child = new TextBlock
                {
                    Text = text,
                    Foreground = Brushes.LightGray,
                    TextWrapping = TextWrapping.Wrap
                }
            });
        }

        private void AddInfoCard(Panel panel, string title, string value)
        {
            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });

            stack.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = 12,
                Foreground = Brushes.LightGray,
                Margin = new Thickness(0, 5, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });

            panel.Children.Add(new Border
            {
                Background = panelBrush,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 10),
                Child = stack
            });
        }

        private void AddToggle(Panel panel, string label, string key, bool defaultValue)
        {
            if (!preferences.ContainsKey(key))
                preferences[key] = defaultValue;

            var check = new CheckBox
            {
                Content = label,
                IsChecked = preferences[key],
                Foreground = Brushes.White,
                FontSize = 14,
                Padding = new Thickness(5),
                Margin = new Thickness(5, 8, 5, 8)
            };

            check.Checked += (_, _) =>
            {
                preferences[key] = true;
                SaveSettings();
            };

            check.Unchecked += (_, _) =>
            {
                preferences[key] = false;
                SaveSettings();
            };

            panel.Children.Add(new Border
            {
                Background = panelBrush,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 9),
                Child = check
            });
        }

        private void AddAction(Panel panel, string label, Action action)
        {
            var button = new Button
            {
                Content = label,
                Height = 43,
                Background = panelBrush,
                Foreground = Brushes.White,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 0, 14, 0),
                Margin = new Thickness(0, 0, 0, 9),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += (_, _) => action();
            panel.Children.Add(button);
        }

        // SETTINGS FILES

        private void LoadSettings()
        {
            try
            {
                if (!File.Exists(settingsFile))
                    return;

                var loaded = JsonSerializer.Deserialize<Dictionary<string, bool>>(
                    File.ReadAllText(settingsFile));

                if (loaded == null)
                    return;

                preferences.Clear();

                foreach (var item in loaded)
                    preferences[item.Key] = item.Value;
            }
            catch
            {
                preferences.Clear();
            }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(appFolder);

                File.WriteAllText(
                    settingsFile,
                    JsonSerializer.Serialize(
                        preferences,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Settings error");
            }
        }

        private void OpenFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);

                Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TWI_STRAP");
            }
        }

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TWI_STRAP");
            }
        }
    }
}
