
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
        private string currentPage = "Settings";

        private Dictionary<string, bool> preferences = new();
        private TextBox? flagEditor;

        private readonly Brush panelBrush = Brush("#303338");
        private readonly Brush borderBrush = Brush("#41454B");
        private readonly Brush purpleBrush = Brush("#B36ACB");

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

        private static SolidColorBrush Brush(string color)
        {
            return new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color)!);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowHome();
            BuildSidebar();
        }

        // ==========================================
        // HOME
        // ==========================================

        private void ShowHome()
        {
            HomePage.Visibility = Visibility.Visible;
            SettingsPage.Visibility = Visibility.Collapsed;

            Width = 950;
            Height = 460;
            MinWidth = 820;
            MinHeight = 420;

            Title = "twi_strap";
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            HomePage.Visibility = Visibility.Collapsed;
            SettingsPage.Visibility = Visibility.Visible;

            Width = 1100;
            Height = 760;
            MinWidth = 900;
            MinHeight = 600;

            Title = "twi_strap Settings";

            BuildSidebar();
            ShowSettingsPage("Settings");
        }

        private void BackHome_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            SaveSettings();
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "TWI_STRAP SIGMA\nVersion 1.0\n\n" +
                "Your Roblox. Your launcher.\n\n" +
                "Created by twi_1253v2<3",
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

        // ==========================================
        // ROBLOX LAUNCHER
        // ==========================================

        private string? FindRoblox(string executable)
        {
            string root = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");

            if (!Directory.Exists(root))
                return null;

            return Directory.GetDirectories(root)
                .OrderByDescending(Directory.GetLastWriteTime)
                .Select(x => Path.Combine(x, executable))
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

        // ==========================================
        // SIDEBAR
        // ==========================================

        private void BuildSidebar()
        {
            SettingsNavigation.Children.Clear();

            AddSidebarHeader("HOME");
            AddSidebarItem("⌂", "Continue Playing");
            AddSidebarItem("◇", "Shortcuts");

            AddSidebarSeparator();

            AddSidebarHeader("FASTFLAGS MANAGER");
            AddSidebarItem("⚑", "FastFlag Settings");
            AddSidebarItem("♢", "FastFlag Editor");
            AddSidebarItem("▤", "FastFlag Profiles");
            AddSidebarItem("▦", "FastFlag Presets");
            AddSidebarItem("⇄", "Import / Export");

            AddSidebarSeparator();

            AddSidebarHeader("ROBLOX MODS");
            AddSidebarItem("⚒", "My Mods");
            AddSidebarItem("▤", "Preset Mods");
            AddSidebarItem("▦", "Community Mods");
            AddSidebarItem("◉", "Mod Generator");
            AddSidebarItem("⚙", "Mod Manager");
            AddSidebarItem("☷", "Mod Settings");
            AddSidebarItem("▣", "Mod Backup");

            AddSidebarSeparator();

            AddSidebarHeader("ROBLOX");
            AddSidebarItem("▣", "Roblox Manager");
            AddSidebarItem("⚙", "Roblox Settings");
            AddSidebarItem("◉", "Roblox Optimization");
            AddSidebarItem("▥", "Graphics Settings");
            AddSidebarItem("▣", "Installation Manager");

            AddSidebarSeparator();

            AddSidebarHeader("APPLICATION");
            AddSidebarItem("◐", "Appearance");
            AddSidebarItem("⚙", "Settings");
            AddSidebarItem("ⓘ", "About");
            AddSidebarItem("↻", "Updates");
            AddSidebarItem("☷", "Logs");
        }

        private void AddSidebarHeader(string title)
        {
            var header = new TextBlock
            {
                Text = title,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = Brush("#BDBDBD"),
                Margin = new Thickness(5, 15, 0, 7)
            };

            SettingsNavigation.Children.Add(header);
        }

        private void AddSidebarSeparator()
        {
            SettingsNavigation.Children.Add(new Border
            {
                Height = 1,
                Background = Brush("#555555"),
                Margin = new Thickness(0, 10, 0, 4)
            });
        }

        private void AddSidebarItem(string icon, string title)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(35) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            grid.Children.Add(new TextBlock
            {
                Text = icon,
                FontSize = 17,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            var text = new TextBlock
            {
                Text = title,
                FontSize = 13,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };

            Grid.SetColumn(text, 1);
            grid.Children.Add(text);

            var button = new Button
            {
                Content = grid,
                Height = 37,
                Background = Brushes.Transparent,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Padding = new Thickness(4, 0, 4, 0),
                Margin = new Thickness(0, 1, 0, 1),
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = title
            };

            button.Click += (_, _) => Navigate(title);

            button.MouseEnter += (_, _) =>
            {
                button.Background = Brush("#303338");
            };

            button.MouseLeave += (_, _) =>
            {
                button.Background = currentPage == title
                    ? Brush("#303338")
                    : Brushes.Transparent;
            };

            SettingsNavigation.Children.Add(button);
        }

        private void Navigate(string page)
        {
            if (page == "Continue Playing")
            {
                if (preferences.ContainsKey("HasPlayed") &&
                    preferences["HasPlayed"])
                    LaunchProgram("RobloxPlayerBeta.exe");
                else
                    MessageBox.Show("You have not launched Roblox yet.");
                return;
            }

            if (page == "Shortcuts")
            {
                ShowSettingsPage(page);
                return;
            }

            if (page == "About")
            {
                ShowSettingsPage(page);
                return;
            }

            ShowSettingsPage(page);
        }

        // ==========================================
        // PAGE NAVIGATION
        // ==========================================

        private void ShowSettingsPage(string page)
        {
            currentPage = page;

            SettingsTitle.Text = page;
            SettingsSubtitle.Text = GetSubtitle(page);
            SettingsContent.Children.Clear();

            flagEditor = null;

            switch (page)
            {
                case "FastFlag Settings":
                    BuildFastFlagSettings();
                    break;

                case "FastFlag Editor":
                    BuildFastFlagEditor();
                    break;

                case "FastFlag Profiles":
                    BuildProfiles();
                    break;

                case "FastFlag Presets":
                    BuildPresets();
                    break;

                case "Import / Export":
                    BuildImportExport();
                    break;

                case "My Mods":
                case "Mod Manager":
                    BuildModManager();
                    break;

                case "Preset Mods":
                    BuildPresetMods();
                    break;

                case "Community Mods":
                    BuildCommunityMods();
                    break;

                case "Mod Generator":
                    BuildModGenerator();
                    break;

                case "Mod Settings":
                    BuildModSettings();
                    break;

                case "Mod Backup":
                    BuildModBackup();
                    break;

                case "Roblox Manager":
                    BuildRobloxManager();
                    break;

                case "Roblox Settings":
                    BuildRobloxSettings();
                    break;

                case "Roblox Optimization":
                    BuildOptimization();
                    break;

                case "Graphics Settings":
                    BuildGraphicsSettings();
                    break;

                case "Installation Manager":
                    BuildInstallationManager();
                    break;

                case "Appearance":
                    BuildAppearance();
                    break;

                case "Settings":
                    BuildGeneralSettings();
                    break;

                case "Shortcuts":
                    BuildShortcuts();
                    break;

                case "About":
                    BuildAbout();
                    break;

                case "Updates":
                    BuildUpdates();
                    break;

                case "Logs":
                    BuildLogs();
                    break;

                default:
                    AddHeading(page);
                    AddNote("This section is ready for development.");
                    break;
            }
        }

        private string GetSubtitle(string page)
        {
            return page switch
            {
                "FastFlag Settings" => "Manage your Roblox FastFlags.",
                "FastFlag Editor" => "Edit and manage JSON configuration.",
                "FastFlag Profiles" => "Manage your saved configurations.",
                "My Mods" => "Manage your installed modifications.",
                "Mod Manager" => "Enable, disable and manage mods.",
                "Roblox Optimization" => "Configure optimization preferences.",
                "Appearance" => "Customize your launcher.",
                "Settings" => "Configure TWI_STRAP SIGMA.",
                "About" => "Information about TWI_STRAP.",
                "Logs" => "Application activity and diagnostics.",
                _ => "TWI_STRAP SIGMA • Version 1.0"
            };
        }

        // ==========================================
        // FASTFLAGS
        // ==========================================

        private void BuildFastFlagSettings()
        {
            AddHeading("FastFlag Settings");

            AddNote("Configure your FastFlags. Unsupported flags may be ignored by Roblox.");

            AddToggle("Allow TWI_STRAP to manage FastFlags",
                "ManageFastFlags", true);

            AddAction("Open FastFlag Editor",
                () => ShowSettingsPage("FastFlag Editor"));

            AddAction("Open FastFlag Profiles",
                () => ShowSettingsPage("FastFlag Profiles"));

            AddAction("Open FastFlag Presets",
                () => ShowSettingsPage("FastFlag Presets"));

            AddAction("Open FastFlags folder",
                () => OpenFolder(appFolder));
        }

        private void BuildFastFlagEditor()
        {
            AddHeading("FastFlag JSON Editor");

            string json = "{}";

            if (File.Exists(flagsFile))
                json = File.ReadAllText(flagsFile);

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
                MinHeight = 370,
                Padding = new Thickness(12),
                Background = Brush("#181818"),
                Foreground = Brushes.White,
                BorderBrush = borderBrush
            };

            SettingsContent.Children.Add(flagEditor);

            AddAction("SAVE FASTFLAGS", SaveFlags);
            AddAction("IMPORT JSON", ImportFlags);
            AddAction("EXPORT JSON", ExportFlags);
            AddAction("DELETE ALL", DeleteFlags);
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

                MessageBox.Show("FastFlags saved successfully.");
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

        private void BuildProfiles()
        {
            AddHeading("FastFlag Profiles");
            AddNote("Profiles are separate configuration files.");

            AddAction("Open profiles folder",
                () => OpenFolder(Path.Combine(appFolder, "Profiles")));

            AddAction("Create profiles folder", () =>
            {
                Directory.CreateDirectory(Path.Combine(appFolder, "Profiles"));
                MessageBox.Show("Profiles folder created.");
            });
        }

        private void BuildPresets()
        {
            AddHeading("FastFlag Presets");
            AddNote("Create and manage your own FastFlag presets.");

            AddAction("Open FastFlag Editor",
                () => ShowSettingsPage("FastFlag Editor"));
        }

        private void BuildImportExport()
        {
            AddHeading("Import / Export");

            AddAction("Import FastFlags", ImportFlags);
            AddAction("Export FastFlags", ExportFlags);
            AddAction("Open configuration folder",
                () => OpenFolder(appFolder));
        }

        // ==========================================
        // ROBLOX MODS
        // ==========================================

        private void BuildModManager()
        {
            AddHeading("Roblox Mods");

            AddNote("Manage local mod files. Only use trusted and compatible files.");

            AddAction("Import mod file", ImportMod);
            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
            AddAction("Refresh mod list", () =>
                ShowSettingsPage("Mod Manager"));

            AddHeading("Installed files");

            Directory.CreateDirectory(modsFolder);

            var files = Directory.GetFiles(modsFolder);

            if (files.Length == 0)
                AddNote("No mods installed yet.");

            foreach (string file in files)
            {
                AddInfoCard(
                    Path.GetFileName(file),
                    new FileInfo(file).Length.ToString("N0") + " bytes");
            }
        }

        private void ImportMod()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Import mod",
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

                MessageBox.Show("File imported into Mods folder.");
                ShowSettingsPage("Mod Manager");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mod import error");
            }
        }

        private void BuildPresetMods()
        {
            AddHeading("Preset Mods");
            AddNote("Your preset mod collection will appear here.");
            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
        }

        private void BuildCommunityMods()
        {
            AddHeading("Community Mods");
            AddNote("Community mod browser will be added in a future update.");
            AddAction("Open project GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));
        }

        private void BuildModGenerator()
        {
            AddHeading("Mod Generator");
            AddNote("Create your own mod configuration.");
            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
        }

        private void BuildModSettings()
        {
            AddHeading("Mod Settings");
            AddToggle("Enable mod management", "ModsEnabled", true);
            AddToggle("Keep mod backups", "ModBackups", true);
        }

        private void BuildModBackup()
        {
            AddHeading("Mod Backup");

            AddAction("Open Mods folder", () => OpenFolder(modsFolder));

            AddAction("Create backup", () =>
            {
                string backup = Path.Combine(
                    appFolder,
                    "Backups",
                    DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));

                Directory.CreateDirectory(backup);

                foreach (string file in Directory.GetFiles(modsFolder))
                {
                    File.Copy(
                        file,
                        Path.Combine(backup, Path.GetFileName(file)),
                        true);
                }

                MessageBox.Show("Backup created:\n" + backup);
            });
        }

        // ==========================================
        // ROBLOX
        // ==========================================

        private void BuildRobloxManager()
        {
            AddHeading("Roblox Manager");

            AddInfoCard("Roblox Player",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");

            AddInfoCard("Roblox Studio",
                FindRoblox("RobloxStudioBeta.exe") ?? "Not detected");

            AddAction("Launch Roblox",
                () => LaunchProgram("RobloxPlayerBeta.exe"));

            AddAction("Launch Studio",
                () => LaunchProgram("RobloxStudioBeta.exe"));

            AddAction("Open Roblox website",
                () => OpenUrl("https://www.roblox.com/"));
        }

        private void BuildRobloxSettings()
        {
            AddHeading("Roblox Settings");

            AddInfoCard("Installation",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");

            AddAction("Open Roblox folder", () =>
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Roblox");

                OpenFolder(folder);
            });
        }

        private void BuildOptimization()
        {
            AddHeading("Roblox Optimization");

            AddNote("These are preferences. They do not guarantee higher FPS or lower ping.");

            AddToggle("Display FPS preference", "DisplayFPS", false);
            AddToggle("Keep optimization backups", "OptimizationBackups", true);
        }

        private void BuildGraphicsSettings()
        {
            AddHeading("Graphics Settings");

            AddNote("Graphics preferences. Changes are not automatically applied to Roblox.");

            AddInfoCard("Graphics configuration",
                "Manage supported settings through FastFlag Editor.");

            AddAction("Open FastFlag Editor",
                () => ShowSettingsPage("FastFlag Editor"));
        }

        private void BuildInstallationManager()
        {
            AddHeading("Installation Manager");

            AddInfoCard("Roblox Player",
                FindRoblox("RobloxPlayerBeta.exe") ?? "Not detected");

            AddInfoCard("Roblox Studio",
                FindRoblox("RobloxStudioBeta.exe") ?? "Not detected");

            AddAction("Open Roblox installation folder", () =>
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Roblox", "Versions");

                OpenFolder(folder);
            });
        }

        // ==========================================
        // APPLICATION
        // ==========================================

        private void BuildAppearance()
        {
            AddHeading("Appearance");

            AddInfoCard("Current theme", "Black & White");
            AddInfoCard("Accent color", "White / Grey");

            AddNote("Custom backgrounds, GIF/MP4, opacity, Mica and custom fonts are planned.");

            AddToggle("Enable dark theme", "DarkTheme", true);
        }

        private void BuildGeneralSettings()
        {
            AddHeading("TWI_STRAP SIGMA");

            AddInfoCard("Version", "1.0");
            AddInfoCard("Creator signature", "twi_1253v2<3");

            AddToggle("Automatically save settings", "AutoSave", true);
            AddToggle("Keep configuration backups", "KeepBackups", true);
            AddToggle("Allow TWI_STRAP to manage FastFlags",
                "ManageFastFlags", true);

            AddHeading("Application");

            AddAction("OPEN APP DATA FOLDER",
                () => OpenFolder(appFolder));

            AddAction("SAVE SETTINGS", SaveSettings);

            AddAction("RESET SETTINGS", () =>
            {
                if (MessageBox.Show(
                    "Reset application preferences?",
                    "Confirm",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;

                preferences.Clear();
                SaveSettings();
                ShowSettingsPage("Settings");
            });
        }

        private void BuildShortcuts()
        {
            AddHeading("Shortcuts");

            AddAction("Launch Roblox",
                () => LaunchProgram("RobloxPlayerBeta.exe"));

            AddAction("Launch Studio",
                () => LaunchProgram("RobloxStudioBeta.exe"));

            AddAction("Open Discord",
                () => OpenUrl("https://discord.gg/aDfAPFDgQ"));

            AddAction("Open App Data",
                () => OpenFolder(appFolder));
        }

        private void BuildAbout()
        {
            AddHeading("TWI_STRAP SIGMA");

            AddInfoCard("Version", "1.0");
            AddInfoCard("Creator", "twi_1253v2<3");
            AddInfoCard("Tagline", "Your Roblox. Your launcher.");

            AddAction("GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));

            AddAction("Discord",
                () => OpenUrl("https://discord.gg/aDfAPFDgQ"));
        }

        private void BuildUpdates()
        {
            AddHeading("Updates");

            AddInfoCard("Current version", "TWI_STRAP SIGMA v1.0");

            AddNote("Check the project repository for published releases.");

            AddAction("Open GitHub",
                () => OpenUrl("https://github.com/elo534/twi_strap"));
        }

        private void BuildLogs()
        {
            AddHeading("Logs");

            AddInfoCard("Application", "TWI_STRAP SIGMA");
            AddInfoCard("Data folder", appFolder);

            AddAction("Open App Data folder",
                () => OpenFolder(appFolder));
        }

        // ==========================================
        // REUSABLE UI
        // ==========================================

        private void AddHeading(string text)
        {
            SettingsContent.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 12, 0, 12)
            });
        }

        private void AddNote(string text)
        {
            SettingsContent.Children.Add(new Border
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

        private void AddInfoCard(string title, string value)
        {
            var panel = new StackPanel();

            panel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });

            panel.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = 12,
                Foreground = Brushes.LightGray,
                Margin = new Thickness(0, 5, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });

            SettingsContent.Children.Add(new Border
            {
                Background = panelBrush,
                BorderBrush = borderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 10),
                Child = panel
            });
        }

        private void AddToggle(string label, string key, bool defaultValue)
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

            SettingsContent.Children.Add(new Border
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

        private void AddAction(string label, Action action)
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

            SettingsContent.Children.Add(button);
        }

        // ==========================================
        // SETTINGS FILES
        // ==========================================

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                {
                    preferences =
                        JsonSerializer.Deserialize<Dictionary<string, bool>>(
                            File.ReadAllText(settingsFile)) ?? new();
                }
            }
            catch
            {
                preferences = new();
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
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }));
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
                MessageBox.Show(ex.Message);
            }
        }


        // ==========================================
        // XAML NAVIGATION EVENT HANDLERS
        // These handlers keep the buttons in MainWindow.xaml
        // connected to the same navigation system as the sidebar.
        // ==========================================

        private void FastFlags_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("FastFlag Settings");
        }

        private void FastFlagEditor_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("FastFlag Editor");
        }

        private void Profiles_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("FastFlag Profiles");
        }

        private void Mods_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("My Mods");
        }

        private void MyMods_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("My Mods");
        }

        private void PresetMods_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Preset Mods");
        }

        private void CommunityMods_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Community Mods");
        }

        private void ModGenerator_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Mod Generator");
        }

        private void RobloxManager_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Roblox Manager");
        }

        private void RobloxSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Roblox Settings");
        }

        private void Optimization_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Roblox Optimization");
        }

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Appearance");
        }

        private void GeneralSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage("Settings");
        }

        private void OpenFileOrFolder(string path)
        {
            if (File.Exists(path))
            {
                Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
            }
            else
            {
                OpenFolder(appFolder);
            }
        }
    }
}
