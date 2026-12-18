using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TwiStrap
{
    public partial class MainWindow : Window
    {
        private readonly string appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TWI_STRAP");

        private string settingsFile = "";
        private string flagsFile = "";
        private string profilesFolder = "";
        private string modsFolder = "";
        private string backupFolder = "";

        private readonly Dictionary<string, bool> preferences = new();
        private readonly Dictionary<string, string> flags = new();

        private TextBox? jsonEditor;
        private TextBox? searchBox;
        private StackPanel? flagsList;
        private string currentSection = "FastFlag Settings";

        private readonly Brush panel = Brush("#191919");
        private readonly Brush line = Brush("#303030");
        private readonly Brush muted = Brush("#999999");
        private readonly Brush accent = Brush("#8170D8");

        private static SolidColorBrush Brush(string color)
        {
            return new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(color));
        }

        public MainWindow()
        {
            InitializeComponent();

            settingsFile = Path.Combine(appFolder, "settings.json");
            flagsFile = Path.Combine(appFolder, "FastFlags.json");
            profilesFolder = Path.Combine(appFolder, "Profiles");
            modsFolder = Path.Combine(appFolder, "Mods");
            backupFolder = Path.Combine(appFolder, "Backups");

            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(profilesFolder);
            Directory.CreateDirectory(modsFolder);
            Directory.CreateDirectory(backupFolder);

            LoadSettings();
            LoadFlags();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HomePage.Visibility = Visibility.Visible;
            SettingsPage.Visibility = Visibility.Collapsed;
        }

        // HOME

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            HomePage.Visibility = Visibility.Collapsed;
            SettingsPage.Visibility = Visibility.Visible;
            BuildNavigation();
            ShowSection("FastFlag Settings");
        }

        private void BackHome_Click(object sender, RoutedEventArgs e)
        {
            SettingsPage.Visibility = Visibility.Collapsed;
            HomePage.Visibility = Visibility.Visible;
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "TWI_STRAP SIGMA\nVersion 1.0\nYour Roblox. Your launcher.",
                "About TWI_STRAP",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Discord_Click(object sender, RoutedEventArgs e)
        {
            OpenUrl("https://discord.gg/aDfAPFDgQ");
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "TWI_STRAP SIGMA\n\nUse Settings to configure FastFlags, graphics, mods and Roblox options.",
                "Help",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void LaunchRoblox_Click(object sender, RoutedEventArgs e)
        {
            string? player = FindRoblox("RobloxPlayerBeta.exe");

            if (player == null)
            {
                MessageBox.Show(
                    "Roblox Player was not found. Install Roblox first.",
                    "Roblox not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = player,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowError("Could not launch Roblox.", ex);
            }
        }

        private void Studio_Click(object sender, RoutedEventArgs e)
        {
            string? studio = FindRoblox("RobloxStudioBeta.exe");

            if (studio == null)
            {
                MessageBox.Show(
                    "Roblox Studio was not found.",
                    "Studio not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = studio,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowError("Could not launch Roblox Studio.", ex);
            }
        }

        private string? FindRoblox(string executable)
        {
            string versions = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");

            if (!Directory.Exists(versions))
                return null;

            return Directory.GetDirectories(versions)
                .Select(x => Path.Combine(x, executable))
                .FirstOrDefault(File.Exists);
        }

        // NAVIGATION

        private readonly Dictionary<string, string[]> navigationGroups = new()
        {
            ["FASTFLAGS"] = new[]
            {
                "FastFlag Settings",
                "FastFlag Editor",
                "Profiles",
                "Presets",
                "Import / Export"
            },
            ["ROBLOX"] = new[]
            {
                "Graphics Settings",
                "Roblox Manager",
                "Roblox Settings",
                "Roblox Optimization",
                "Installation Manager"
            },
            ["MODS"] = new[]
            {
                "My Mods",
                "Preset Mods",
                "Community Mods",
                "Mod Generator",
                "Mod Backup"
            },
            ["APPLICATION"] = new[]
            {
                "Global",
                "Appearance",
                "Extensions",
                "Deployment",
                "Settings",
                "Logs",
                "About"
            }
        };

        private void BuildNavigation()
        {
            SettingsNavigation.Children.Clear();

            foreach (var group in navigationGroups)
            {
                var heading = new TextBlock
                {
                    Text = group.Key,
                    Foreground = muted,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(9, 17, 0, 7)
                };

                SettingsNavigation.Children.Add(heading);

                foreach (string item in group.Value)
                {
                    var button = new Button
                    {
                        Content = item,
                        Tag = item,
                        Height = 36,
                        Margin = new Thickness(0, 2, 0, 2),
                        Padding = new Thickness(12, 0, 5, 0),
                        HorizontalContentAlignment =
                            HorizontalAlignment.Left,
                        Background = Brushes.Transparent,
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Cursor = System.Windows.Input.Cursors.Hand
                    };

                    button.Click += NavigationButton_Click;
                    SettingsNavigation.Children.Add(button);
                }
            }
        }

        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string section)
                ShowSection(section);
        }

        private void ShowSection(string section)
        {
            currentSection = section;
            SettingsTitle.Text = section;
            SettingsSubtitle.Text = "TWI_STRAP SIGMA • CONFIGURATION";
            SettingsContent.Children.Clear();

            switch (section)
            {
                case "FastFlag Settings": BuildFastFlagSettings(); break;
                case "FastFlag Editor": BuildFastFlagEditor(); break;
                case "Profiles": BuildProfiles(); break;
                case "Presets": BuildPresets(); break;
                case "Import / Export": BuildImportExport(); break;
                case "Graphics Settings": BuildGraphicsSettings(); break;
                case "Roblox Manager": BuildRobloxManager(); break;
                case "Roblox Settings": BuildRobloxSettings(); break;
                case "Roblox Optimization": BuildOptimization(); break;
                case "Installation Manager": BuildInstallation(); break;
                case "My Mods": BuildMyMods(); break;
                case "Preset Mods": BuildPresetMods(); break;
                case "Community Mods": BuildCommunityMods(); break;
                case "Mod Generator": BuildModGenerator(); break;
                case "Mod Backup": BuildModBackup(); break;
                case "Global": BuildGlobal(); break;
                case "Appearance": BuildAppearance(); break;
                case "Extensions": BuildExtensions(); break;
                case "Deployment": BuildDeployment(); break;
                case "Settings": BuildGeneralSettings(); break;
                case "Logs": BuildLogs(); break;
                case "About": BuildAbout(); break;
            }
        }

        // UI HELPERS

        private void Heading(string title, string? description = null)
        {
            SettingsContent.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 5, 0, 7)
            });

            if (!string.IsNullOrWhiteSpace(description))
                Note(description);
        }

        private void Note(string text)
        {
            SettingsContent.Children.Add(new TextBlock
            {
                Text = text,
                Foreground = muted,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 14)
            });
        }

        private Border Card(UIElement child)
        {
            var border = new Border
            {
                Background = panel,
                BorderBrush = line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 5, 0, 8),
                Child = child
            };

            return border;
        }

        private void AddButton(string title, Action action)
        {
            var button = new Button
            {
                Content = title,
                Background = Brush("#29243D"),
                Foreground = Brushes.White,
                BorderBrush = accent,
                Padding = new Thickness(13, 8, 13, 8),
                Margin = new Thickness(0, 5, 7, 5),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += (_, _) => action();
            SettingsContent.Children.Add(button);
        }

        private void Toggle(string key, string title, string description = "")
        {
            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = title,
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                FontSize = 13
            });

            if (!string.IsNullOrWhiteSpace(description))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = description,
                    Foreground = muted,
                    FontSize = 11,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 3, 0, 0)
                });
            }

            var check = new CheckBox
            {
                Content = "ON",
                IsChecked = GetPreference(key),
                Foreground = Brushes.White,
                Margin = new Thickness(0, 8, 0, 0),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            check.Checked += (_, _) =>
            {
                preferences[key] = true;
                check.Content = "ON";
                SaveSettings();
            };

            check.Unchecked += (_, _) =>
            {
                preferences[key] = false;
                check.Content = "OFF";
                SaveSettings();
            };

            stack.Children.Add(check);
            SettingsContent.Children.Add(Card(stack));
        }

        private bool GetPreference(string key)
        {
            return preferences.TryGetValue(key, out bool value) && value;
        }

        private TextBox TextInput(string text, string? initial = null)
        {
            return new TextBox
            {
                Text = initial ?? "",
                ToolTip = text,
                Background = Brush("#101010"),
                Foreground = Brushes.White,
                BorderBrush = line,
                Padding = new Thickness(9),
                Margin = new Thickness(0, 5, 0, 8)
            };
        }

        // FASTFLAGS

        private void BuildFastFlagSettings()
        {
            Heading("FastFlag Settings",
                "Configure how TWI_STRAP manages your Roblox FastFlags.");

            Toggle("ManageFastFlags",
                "Allow TWI_STRAP to manage FastFlags",
                "Master switch for applying the configuration.");

            Toggle("AutoSaveFlags", "Automatically save changes");
            Toggle("ValidateFlags", "Validate JSON before saving");
            Toggle("BackupBeforeApply", "Create backup before applying");
            Toggle("ShowFlagWarnings", "Show warnings for unknown flags");
            Toggle("RestorePreviousFlags", "Keep previous configuration");

            AddButton("Open FastFlags Editor",
                () => ShowSection("FastFlag Editor"));

            AddButton("Open FastFlags folder",
                () => OpenFolder(appFolder));
        }

        private void BuildFastFlagEditor()
        {
            Heading("FastFlag Editor",
                "Edit your FastFlags as JSON. Invalid JSON will not be saved.");

            var toolbar = new WrapPanel();

            ButtonIn(toolbar, "Import JSON", ImportFlags);
            ButtonIn(toolbar, "Export JSON", ExportFlags);
            ButtonIn(toolbar, "Save", SaveFlags);
            ButtonIn(toolbar, "Delete All", DeleteAllFlags);

            SettingsContent.Children.Add(toolbar);

            searchBox = TextInput("Search flags");
            searchBox.TextChanged += (_, _) => RefreshFlagsList();
            SettingsContent.Children.Add(searchBox);

            flagsList = new StackPanel();
            SettingsContent.Children.Add(flagsList);

            RefreshFlagsList();

            Heading("JSON editor");
            jsonEditor = new TextBox
            {
                Text = SerializeFlags(),
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                MinHeight = 250,
                Background = Brush("#090909"),
                Foreground = Brush("#D8D8D8"),
                BorderBrush = line,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Padding = new Thickness(12)
            };

            SettingsContent.Children.Add(jsonEditor);

            AddButton("Apply JSON editor", ApplyJsonEditor);
            AddButton("Add new flag", AddNewFlag);
        }

        private void ButtonIn(Panel panelControl, string label, Action action)
        {
            var button = new Button
            {
                Content = label,
                Background = Brush("#29243D"),
                Foreground = Brushes.White,
                BorderBrush = accent,
                Padding = new Thickness(12, 7, 12, 7),
                Margin = new Thickness(0, 0, 7, 7)
            };

            button.Click += (_, _) => action();
            panelControl.Children.Add(button);
        }

        private void RefreshFlagsList()
        {
            if (flagsList == null)
                return;

            flagsList.Children.Clear();

            string query = searchBox?.Text ?? "";

            foreach (var item in flags
                .Where(x => x.Key.Contains(query,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.Key))
            {
                var row = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                row.ColumnDefinitions.Add(new ColumnDefinition());
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(85) });

                var name = new TextBlock
                {
                    Text = item.Key,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };

                var value = new TextBox
                {
                    Text = item.Value,
                    Background = Brush("#101010"),
                    Foreground = Brushes.White,
                    BorderBrush = line,
                    Padding = new Thickness(5),
                    Margin = new Thickness(4, 0, 4, 0)
                };

                value.TextChanged += (_, _) =>
                {
                    flags[item.Key] = value.Text;
                    if (GetPreference("AutoSaveFlags"))
                        SaveFlagsToDisk();
                };

                var remove = new Button
                {
                    Content = "REMOVE",
                    Background = Brush("#302020"),
                    Foreground = Brushes.White,
                    BorderBrush = line,
                    Padding = new Thickness(5)
                };

                remove.Click += (_, _) =>
                {
                    flags.Remove(item.Key);
                    RefreshFlagsList();
                    if (jsonEditor != null)
                        jsonEditor.Text = SerializeFlags();
                    SaveFlagsToDisk();
                };

                Grid.SetColumn(value, 1);
                Grid.SetColumn(remove, 2);

                row.Children.Add(name);
                row.Children.Add(value);
                row.Children.Add(remove);

                flagsList.Children.Add(Card(row));
            }
        }

        private void AddNewFlag()
        {
            var name = TextInput("Flag name");
            var value = TextInput("Flag value", "True");

            var panelControl = new StackPanel();
            panelControl.Children.Add(new TextBlock
            {
                Text = "Flag name",
                Foreground = Brushes.White
            });
            panelControl.Children.Add(name);
            panelControl.Children.Add(new TextBlock
            {
                Text = "Flag value",
                Foreground = Brushes.White
            });
            panelControl.Children.Add(value);

            var window = new Window
            {
                Title = "Add FastFlag",
                Width = 420,
                Height = 260,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = Brush("#151515"),
                Foreground = Brushes.White,
                Content = new StackPanel { Margin = new Thickness(18) }
            };

            var root = (StackPanel)window.Content;
            root.Children.Add(panelControl);

            var save = new Button
            {
                Content = "ADD FLAG",
                Background = Brush("#29243D"),
                Foreground = Brushes.White,
                Padding = new Thickness(12),
                Margin = new Thickness(0, 10, 0, 0)
            };

            save.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(name.Text))
                {
                    MessageBox.Show("Enter a flag name.");
                    return;
                }

                if (flags.ContainsKey(name.Text.Trim()))
                {
                    MessageBox.Show("This flag already exists.");
                    return;
                }

                flags[name.Text.Trim()] = value.Text;
                SaveFlagsToDisk();
                window.Close();
                RefreshFlagsList();
                if (jsonEditor != null)
                    jsonEditor.Text = SerializeFlags();
            };

            root.Children.Add(save);
            window.ShowDialog();
        }

        private void ApplyJsonEditor()
        {
            if (jsonEditor == null)
                return;

            try
            {
                var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                    jsonEditor.Text);

                if (parsed == null)
                    throw new Exception("JSON must contain an object.");

                var converted = new Dictionary<string, string>();

                foreach (var item in parsed)
                {
                    if (item.Value.ValueKind == JsonValueKind.String)
                        converted[item.Key] = item.Value.GetString() ?? "";
                    else
                        converted[item.Key] = item.Value.ToString();
                }

                flags.Clear();

                foreach (var item in converted)
                    flags[item.Key] = item.Value;

                SaveFlagsToDisk();
                RefreshFlagsList();

                MessageBox.Show("JSON imported into the editor.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Invalid JSON:\n" + ex.Message,
                    "JSON validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void ImportFlags()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);
                var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

                if (parsed == null)
                    throw new Exception("The file does not contain a JSON object.");

                foreach (var item in parsed)
                    flags[item.Key] = item.Value.ValueKind == JsonValueKind.String
                        ? item.Value.GetString() ?? ""
                        : item.Value.ToString();

                SaveFlagsToDisk();

                if (jsonEditor != null)
                    jsonEditor.Text = SerializeFlags();

                RefreshFlagsList();
                MessageBox.Show("FastFlags imported successfully.");
            }
            catch (Exception ex)
            {
                ShowError("Could not import JSON.", ex);
            }
        }

        private void ExportFlags()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "FastFlags.json"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                File.WriteAllText(dialog.FileName, SerializeFlags());
                MessageBox.Show("FastFlags exported.");
            }
            catch (Exception ex)
            {
                ShowError("Could not export flags.", ex);
            }
        }

        private void SaveFlags()
        {
            try
            {
                if (jsonEditor != null)
                    ApplyJsonEditor();
                else
                    SaveFlagsToDisk();
            }
            catch (Exception ex)
            {
                ShowError("Could not save flags.", ex);
            }
        }

        private void DeleteAllFlags()
        {
            if (MessageBox.Show(
                "Delete all FastFlags?",
                "Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            flags.Clear();
            SaveFlagsToDisk();

            if (jsonEditor != null)
                jsonEditor.Text = SerializeFlags();

            RefreshFlagsList();
        }

        private string SerializeFlags()
        {
            return JsonSerializer.Serialize(flags,
                new JsonSerializerOptions { WriteIndented = true });
        }

        private void SaveFlagsToDisk()
        {
            if (GetPreference("BackupBeforeApply") && File.Exists(flagsFile))
                BackupFile(flagsFile, "FastFlags");

            File.WriteAllText(flagsFile, SerializeFlags());
        }

        private void LoadFlags()
        {
            if (!File.Exists(flagsFile))
                return;

            try
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(
                    File.ReadAllText(flagsFile));

                if (loaded == null)
                    return;

                flags.Clear();

                foreach (var item in loaded)
                    flags[item.Key] = item.Value;
            }
            catch
            {
                MessageBox.Show(
                    "FastFlags.json could not be read. The existing file was not overwritten.",
                    "FastFlags warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void BuildImportExport()
        {
            Heading("Import / Export", "Manage your FastFlags JSON file.");
            AddButton("Import JSON", ImportFlags);
            AddButton("Export JSON", ExportFlags);
            AddButton("Open data folder", () => OpenFolder(appFolder));
        }

        // PROFILES AND PRESETS

        private void BuildProfiles()
        {
            Heading("Profiles", "Save and load separate FastFlags configurations.");

            var name = TextInput("Profile name");
            SettingsContent.Children.Add(name);

            AddButton("Save current profile", () =>
            {
                if (string.IsNullOrWhiteSpace(name.Text))
                {
                    MessageBox.Show("Enter a profile name.");
                    return;
                }

                string path = Path.Combine(
                    profilesFolder,
                    SafeFileName(name.Text) + ".json");

                File.WriteAllText(path, SerializeFlags());
                MessageBox.Show("Profile saved.");
            });

            AddButton("Load profile", () =>
            {
                var dialog = new OpenFileDialog
                {
                    InitialDirectory = profilesFolder,
                    Filter = "JSON files (*.json)|*.json"
                };

                if (dialog.ShowDialog() != true)
                    return;

                try
                {
                    var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(
                        File.ReadAllText(dialog.FileName));

                    if (loaded == null)
                        throw new Exception("Invalid profile.");

                    flags.Clear();
                    foreach (var item in loaded)
                        flags[item.Key] = item.Value;

                    SaveFlagsToDisk();
                    ShowSection("Profiles");
                    MessageBox.Show("Profile loaded.");
                }
                catch (Exception ex)
                {
                    ShowError("Could not load profile.", ex);
                }
            });

            AddButton("Open profiles folder", () => OpenFolder(profilesFolder));
        }

        private void BuildPresets()
        {
            Heading("Presets", "Choose a starting configuration. Review each flag before using it.");

            AddButton("Empty profile", () =>
            {
                flags.Clear();
                SaveFlagsToDisk();
                MessageBox.Show("Empty profile created.");
            });

            AddButton("Balanced example", () =>
            {
                flags.Clear();
                flags["FFlagDebugDisplayFPS"] = "True";
                SaveFlagsToDisk();
                MessageBox.Show("Example preset loaded. Check compatibility before launching.");
            });

            AddButton("Restore saved flags", () =>
            {
                LoadFlags();
                MessageBox.Show("Saved FastFlags reloaded.");
            });
        }

        // GRAPHICS

        private readonly (string Key, string Name, string Description)[] graphicsOptions =
        {
            ("Graphics.DisplayFPS", "Display FPS", "Show the FPS counter if supported."),
            ("Graphics.DisablePostFX", "Disable post-processing", "May change visual effects."),
            ("Graphics.DisableShadows", "Disable shadows", "Visual quality may be reduced."),
            ("Graphics.DisableGrass", "Disable grass", "Only works where the client supports it."),
            ("Graphics.LowerTextures", "Lower texture detail", "May reduce texture quality."),
            ("Graphics.ForceLOD", "Mesh LOD preference", "Client support may vary."),
            ("Graphics.DisableClouds", "Disable clouds", "Visual effect preference."),
            ("Graphics.DisableBloom", "Disable bloom", "May change lighting appearance."),
            ("Graphics.DisableBlur", "Disable blur", "May change visual effects."),
            ("Graphics.DisableSunRays", "Disable sun rays", "Visual effect preference."),
            ("Graphics.DisableColorCorrection", "Disable color correction", "May change scene colors."),
            ("Graphics.DisableDepthOfField", "Disable depth of field", "Visual effect preference."),
            ("Graphics.DisableAntialiasing", "Disable antialiasing", "Edges may look jagged."),
            ("Graphics.LowTextureMemory", "Low texture memory mode", "Compatibility varies."),
            ("Graphics.ReduceParticles", "Reduce particles", "Only supported by some experiences."),
            ("Graphics.ReduceEffects", "Reduce visual effects", "Experience support varies."),
            ("Graphics.DisableWaterReflections", "Disable water reflections", "Visual quality may change."),
            ("Graphics.LimitRendering", "Limit rendering features", "Use only if supported."),
            ("Graphics.PauseVoxelizer", "Pause voxelizer preference", "Experimental; may not be supported."),
            ("Graphics.LowDetailMode", "Low detail preference", "May affect visual quality.")
        };

        private void BuildGraphicsSettings()
        {
            Heading("Graphics Settings",
                "20 local preferences. These are saved by TWI_STRAP; they are not all guaranteed Roblox FastFlags.");

            foreach (var option in graphicsOptions)
                Toggle(option.Key, option.Name, option.Description);

            AddButton("Reset graphics preferences", () =>
            {
                foreach (var option in graphicsOptions)
                    preferences[option.Key] = false;

                SaveSettings();
                ShowSection("Graphics Settings");
            });
        }

        // ROBLOX PAGES

        private void BuildRobloxManager()
        {
            Heading("Roblox Manager", "Roblox installation information.");

            string? player = FindRoblox("RobloxPlayerBeta.exe");
            string? studio = FindRoblox("RobloxStudioBeta.exe");

            Note("Player: " + (player ?? "Not found"));
            Note("Studio: " + (studio ?? "Not found"));

            AddButton("Open Roblox versions folder", () =>
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Roblox", "Versions");

                OpenFolder(path);
            });
        }

        private void BuildRobloxSettings()
        {
            Heading("Roblox Settings");
            Toggle("Roblox.CloseOnLaunch", "Close launcher after starting Roblox");
            Toggle("Roblox.RememberLastProfile", "Remember last profile");
            Toggle("Roblox.ShowLaunchConfirmation", "Confirm before launching");
            Toggle("Roblox.OpenStudio", "Enable Studio shortcut");
        }

        private void BuildOptimization()
        {
            Heading("Roblox Optimization",
                "These are preferences and presets, not guaranteed FPS improvements.");

            Toggle("Optimization.Backup", "Back up configuration before changes");
            Toggle("Optimization.DisplayFPS", "Display FPS");
            Toggle("Optimization.LowEffects", "Prefer reduced visual effects");
            Toggle("Optimization.Validate", "Validate configuration before saving");

            AddButton("Open Graphics Settings",
                () => ShowSection("Graphics Settings"));
            AddButton("Open FastFlag Editor",
                () => ShowSection("FastFlag Editor"));
        }

        private void BuildInstallation()
        {
            Heading("Installation Manager");
            Note("TWI_STRAP does not download or replace Roblox installation files.");

            AddButton("Find Roblox Player", () =>
            {
                MessageBox.Show(
                    FindRoblox("RobloxPlayerBeta.exe") ?? "Roblox Player not found.");
            });

            AddButton("Find Roblox Studio", () =>
            {
                MessageBox.Show(
                    FindRoblox("RobloxStudioBeta.exe") ?? "Roblox Studio not found.");
            });
        }

        // MODS

        private void BuildMyMods()
        {
            Heading("My Mods", "Local files in your TWI_STRAP Mods folder.");
            AddButton("Open Mods folder", () => OpenFolder(modsFolder));
            AddButton("Import mod file", ImportMod);

            foreach (string file in Directory.GetFiles(modsFolder))
                Note(Path.GetFileName(file));
        }

        private void ImportMod()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string destination = Path.Combine(
                    modsFolder, Path.GetFileName(dialog.FileName));

                File.Copy(dialog.FileName, destination, true);
                MessageBox.Show("File copied to Mods folder.");
                ShowSection("My Mods");
            }
            catch (Exception ex)
            {
                ShowError("Could not import file.", ex);
            }
        }

        private void BuildPresetMods()
        {
            Heading("Preset Mods",
                "Preset catalog is not connected to a trusted download source yet.");
            Note("You can add your own local files through My Mods.");
            AddButton("Open My Mods", () => ShowSection("My Mods"));
        }

        private void BuildCommunityMods()
        {
            Heading("Community Mods");
            Note("No community catalog is configured. Only use files from sources you trust.");
            AddButton("Open Mods folder", () => OpenFolder(modsFolder));
        }

        private void BuildModGenerator()
        {
            Heading("Mod Generator");
            Note("Create a text-based mod configuration file.");

            var name = TextInput("File name");
            var content = TextInput("Configuration content");

            SettingsContent.Children.Add(name);
            SettingsContent.Children.Add(content);

            AddButton("Create configuration", () =>
            {
                if (string.IsNullOrWhiteSpace(name.Text))
                {
                    MessageBox.Show("Enter a file name.");
                    return;
                }

                string file = Path.Combine(
                    modsFolder, SafeFileName(name.Text) + ".txt");

                File.WriteAllText(file, content.Text);
                MessageBox.Show("Configuration file created.");
            });
        }

        private void BuildModBackup()
        {
            Heading("Mod Backup");
            AddButton("Create Mods backup", () =>
            {
                string destination = Path.Combine(
                    backupFolder, "Mods-" +
                    DateTime.Now.ToString("yyyyMMdd-HHmmss"));

                Directory.CreateDirectory(destination);

                foreach (string file in Directory.GetFiles(modsFolder))
                    File.Copy(file,
                        Path.Combine(destination, Path.GetFileName(file)));

                MessageBox.Show("Mods backup created.");
            });

            AddButton("Open backup folder", () => OpenFolder(backupFolder));
        }

        // GLOBAL AND APPEARANCE

        private void BuildGlobal()
        {
            Heading("Global Settings");
            Toggle("Global.ManageFlags", "Enable global FastFlags management");
            Toggle("Global.StartWithWindows", "Start TWI_STRAP with Windows",
                "This option stores a preference; automatic startup registration is not implemented.");
            Toggle("Global.Notifications", "Enable notifications");
            Toggle("Global.ConfirmActions", "Confirm important actions");
        }

        private void BuildAppearance()
        {
            Heading("Appearance", "Choose the interface style.");

            var theme = new ComboBox
            {
                ItemsSource = new[] { "Dark", "Black", "Light" },
                SelectedItem = preferences.ContainsKey("Theme.Light") &&
                    preferences["Theme.Light"] ? "Light" : "Dark",
                Background = panel,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 5, 0, 10)
            };

            theme.SelectionChanged += (_, _) =>
            {
                preferences["Theme.Light"] = theme.SelectedItem?.ToString() == "Light";
                SaveSettings();
            };

            SettingsContent.Children.Add(theme);

            Toggle("Appearance.Animations", "Enable interface animations");
            Toggle("Appearance.Transparency", "Enable transparency preference");

            AddButton("Choose background image", () =>
            {
                var dialog = new OpenFileDialog
                {
                    Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp"
                };

                if (dialog.ShowDialog() == true)
                {
                    preferences["Appearance.BackgroundSelected"] = true;
                    preferences["Appearance.BackgroundPath"] = false;
                    SaveSettings();
                    MessageBox.Show(
                        "Background path selection is not yet connected to the window renderer.");
                }
            });
        }

        private void BuildExtensions()
        {
            Heading("Extensions");
            Note("Extension loading is not enabled in this version.");
            Toggle("Extensions.Allow", "Allow extension support preference");
        }

        private void BuildDeployment()
        {
            Heading("Deployment");
            Note("Manage local configuration backups and data folders.");
            AddButton("Open application data", () => OpenFolder(appFolder));
            AddButton("Open backups", () => OpenFolder(backupFolder));
            AddButton("Create full settings backup", () =>
            {
                BackupFile(settingsFile, "Settings");
                BackupFile(flagsFile, "FastFlags");
                MessageBox.Show("Available configuration backups created.");
            });
        }

        private void BuildGeneralSettings()
        {
            Heading("Settings");
            Toggle("Settings.AutoSave", "Automatically save preferences");
            Toggle("Settings.ConfirmDelete", "Confirm before deleting");
            Toggle("Settings.ShowWarnings", "Show warnings");
            AddButton("Open application data folder", () => OpenFolder(appFolder));

            AddButton("Reset preferences", () =>
            {
                if (MessageBox.Show(
                    "Reset all TWI_STRAP preferences?",
                    "Reset",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;

                preferences.Clear();
                SaveSettings();
                ShowSection("Settings");
            });
        }

        private void BuildLogs()
        {
            Heading("Logs");
            Note("Application log folder: " + appFolder);
            Note("Settings file: " + settingsFile);
            Note("FastFlags file: " + flagsFile);
            AddButton("Open application data folder", () => OpenFolder(appFolder));
        }

        private void BuildAbout()
        {
            Heading("About TWI_STRAP SIGMA");
            Note("Version 1.0");
            Note("Your Roblox. Your launcher.");
            AddButton("Join Discord", () => OpenUrl("https://discord.gg/aDfAPFDgQ"));
        }

        // SETTINGS STORAGE

        private void LoadSettings()
        {
            if (!File.Exists(settingsFile))
                return;

            try
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, bool>>(
                    File.ReadAllText(settingsFile));

                if (loaded == null)
                    return;

                foreach (var item in loaded)
                    preferences[item.Key] = item.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Settings could not be loaded:\n" + ex.Message);
            }
        }

        private void SaveSettings()
        {
            try
            {
                File.WriteAllText(settingsFile,
                    JsonSerializer.Serialize(preferences,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                ShowError("Could not save settings.", ex);
            }
        }

        private void BackupFile(string source, string prefix)
        {
            if (!File.Exists(source))
                return;

            string destination = Path.Combine(
                backupFolder,
                prefix + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");

            File.Copy(source, destination, true);
        }

        // UTILITIES

        private string SafeFileName(string name)
        {
            foreach (char invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '_');

            return name.Trim();
        }

        private void OpenFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);

                Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowError("Could not open folder.", ex);
            }
        }

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowError("Could not open link.", ex);
            }
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show(
                message + "\n\n" + ex.Message,
                "TWI_STRAP error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
