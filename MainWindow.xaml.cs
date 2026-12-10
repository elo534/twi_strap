using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace TwiStrap
{
    public partial class MainWindow : Window
    {
        private readonly string appFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "twi_strap");

        private string profilesFolder = "";
        private string modsFolder = "";
        private string flagsFile = "";
        private string settingsFile = "";

        private Dictionary<string, bool> settings = new();
        private string flagsJson = "{}";
        private TextBox? flagsEditor;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        public MainWindow()
        {
            InitializeComponent();

            profilesFolder = Path.Combine(appFolder, "FastFlagProfiles");
            modsFolder = Path.Combine(appFolder, "Mods");
            flagsFile = Path.Combine(appFolder, "FastFlags.json");
            settingsFile = Path.Combine(appFolder, "settings.json");

            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(profilesFolder);
            Directory.CreateDirectory(modsFolder);

            LoadSettings();
            LoadFlags();
            BuildNavigation();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowPage("Home");
        }

        // NAVIGATION

        private void BuildNavigation()
        {
            NavigationHost.Children.Clear();

            AddNavGroup("HOME",
                ("⌂", "Home"),
                ("＋", "Integrations"),
                ("›", "Bootstrapper"),
                ("#", "Shortcuts"));

            AddNavGroup("FASTFLAGS",
                ("F", "FastFlag Settings"),
                ("/", "FastFlag Editor"),
                ("=", "FastFlags Profiles"));

            AddNavGroup("MODS",
                ("M", "Mods"),
                ("C", "Community Mods"),
                ("=", "Preset Mods"),
                ("G", "Mod Generator"));

            AddNavGroup("ROBLOX",
                ("R", "Roblox Settings"),
                ("O", "Roblox Optimization"));

            AddNavGroup("SETTINGS",
                ("A", "Appearance"),
                ("⚙", "Settings"));
        }

        private void AddNavGroup(string title, params (string icon, string page)[] items)
        {
            NavigationHost.Children.Add(new TextBlock
            {
                Text = title,
                Foreground = Brush("#777777"),
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(10, 17, 0, 7)
            });

            foreach (var item in items)
            {
                var button = new Button
                {
                    Content = item.icon + "     " + item.page,
                    Height = 38,
                    Margin = new Thickness(0, 2, 0, 2),
                    Padding = new Thickness(12, 0, 8, 0),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Background = Brushes.Transparent,
                    Foreground = Brush("#DDDDDD"),
                    BorderThickness = new Thickness(0),
                    FontSize = 12,
                    Cursor = Cursors.Hand
                };

                button.Click += (_, _) => ShowPage(item.page);
                NavigationHost.Children.Add(button);
            }
        }

        private void ShowPage(string page)
        {
            if (flagsEditor != null)
            {
                flagsJson = flagsEditor.Text;
                flagsEditor = null;
                SaveFlags();
            }

            ContentHost.Children.Clear();
            PageTitle.Text = page;
            PageSubtitle.Text = GetSubtitle(page);

            switch (page)
            {
                case "Home": BuildHome(); break;
                case "Integrations": BuildIntegrations(); break;
                case "Bootstrapper": BuildBootstrapper(); break;
                case "Shortcuts": BuildShortcuts(); break;
                case "FastFlag Settings": BuildFastFlagSettings(); break;
                case "FastFlag Editor": BuildFastFlagEditor(); break;
                case "FastFlags Profiles": BuildProfiles(); break;
                case "Mods": BuildMods(); break;
                case "Community Mods": BuildCommunityMods(); break;
                case "Preset Mods": BuildPresetMods(); break;
                case "Mod Generator": BuildModGenerator(); break;
                case "Roblox Settings": BuildRobloxSettings(); break;
                case "Roblox Optimization": BuildOptimization(); break;
                case "Appearance": BuildAppearance(); break;
                case "Settings": BuildSettings(); break;
                default: BuildHome(); break;
            }
        }

        private string GetSubtitle(string page)
        {
            return page switch
            {
                "Home" => "Your Roblox. Your launcher.",
                "FastFlag Settings" => "Configure your Roblox FastFlags",
                "FastFlag Editor" => "Edit and manage your JSON configuration",
                "FastFlags Profiles" => "Save and load configurations",
                "Mods" => "Manage your local mod files",
                "Appearance" => "Customize TWI_STRAP",
                "Settings" => "Configure your launcher",
                _ => "TWI_STRAP configuration"
            };
        }

        // HOME

        private void BuildHome()
        {
            var layout = new Grid();
            layout.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });
            layout.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });

            var left = new StackPanel
            {
                Margin = new Thickness(0, 5, 24, 0)
            };

            var logoGrid = new Grid
            {
                Width = 125,
                Height = 125,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var logoShape = new Border
            {
                Width = 88,
                Height = 88,
                Background = Brushes.White,
                CornerRadius = new CornerRadius(8),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new RotateTransform(45)
            };

            logoShape.Child = new TextBlock
            {
                Text = "T",
                FontSize = 58,
                FontWeight = FontWeights.Black,
                Foreground = Brush("#090909"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransform = new RotateTransform(-45)
            };

            logoGrid.Children.Add(logoShape);
            left.Children.Add(logoGrid);

            left.Children.Add(Text("TWI_STRAP", 27, true, "#FFFFFF", 0, 18));
            left.Children.Add(Text("Version 1.0", 12, false, "#888888", 0, 5));
            left.Children.Add(Text("Your Roblox.\nYour launcher.", 21, true, "#FFFFFF", 0, 30));
            left.Children.Add(Text("A simple way to manage your Roblox setup.", 12, false, "#999999", 0, 10));

            left.Children.Add(Text("ABOUT TWI_STRAP", 10, true, "#777777", 0, 35));
            left.Children.Add(ActionButton("About TWI_STRAP", () =>
                MessageBox.Show("TWI_STRAP is an independent Roblox launcher project.",
                    "About TWI_STRAP")));

            left.Children.Add(ActionButton("Open Roblox Website", () =>
                OpenUrl("https://www.roblox.com/")));

            left.Children.Add(Text("HELP & COMMUNITY", 10, true, "#777777", 0, 22));
            left.Children.Add(ActionButton("Join Discord", () =>
                MessageBox.Show("Add your official TWI_STRAP Discord invite here.",
                    "TWI_STRAP")));

            Grid.SetColumn(left, 0);
            layout.Children.Add(left);

            var right = new StackPanel();

            var statusPanel = new StackPanel();
            statusPanel.Children.Add(Text("●  SYSTEM STATUS", 13, true, "#FFFFFF"));
            statusPanel.Children.Add(Text(
                FindRobloxPlayer() == null
                    ? "Roblox installation not detected"
                    : "Roblox installation detected",
                12, false, "#AAAAAA", 0, 7));

            right.Children.Add(new Border
            {
                Background = Brush("#171717"),
                BorderBrush = Brush("#303030"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18),
                Margin = new Thickness(0, 0, 0, 15),
                Child = statusPanel
            });

            var launchPanel = new StackPanel();
            launchPanel.Children.Add(Text("Launch Roblox", 25, true, "#FFFFFF"));
            launchPanel.Children.Add(Text(
                "Jump into your favourite experiences.",
                12, false, "#BBBBBB", 0, 6));

            var launchButton = new Button
            {
                Content = "▶   LAUNCH ROBLOX",
                Height = 48,
                Margin = new Thickness(0, 22, 0, 0),
                Background = Brushes.White,
                Foreground = Brush("#090909"),
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };

            launchButton.Click += (_, _) => LaunchRoblox();
            launchPanel.Children.Add(launchButton);

            right.Children.Add(new Border
            {
                Background = Brush("#202020"),
                BorderBrush = Brush("#383838"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(23),
                Margin = new Thickness(0, 0, 0, 15),
                Child = launchPanel
            });

            var cards = new Grid();
            cards.ColumnDefinitions.Add(new ColumnDefinition());
            cards.ColumnDefinitions.Add(new ColumnDefinition());

            var settingsCard = CreateHomeCard(
                "⚙  Settings", "Configure TWI_STRAP",
                () => ShowPage("Settings"));

            var studioCard = CreateHomeCard(
                "▣  Studio", "Open Roblox Studio",
                LaunchStudio);

            settingsCard.Margin = new Thickness(0, 0, 7, 0);
            studioCard.Margin = new Thickness(7, 0, 0, 0);

            Grid.SetColumn(studioCard, 1);
            cards.Children.Add(settingsCard);
            cards.Children.Add(studioCard);
            right.Children.Add(cards);

            right.Children.Add(Text(
                "TWI_STRAP  •  Independent Roblox launcher",
                11, false, "#777777", 0, 22));

            Grid.SetColumn(right, 1);
            layout.Children.Add(right);
            ContentHost.Children.Add(layout);
        }

        private Border CreateHomeCard(string title, string description, Action action)
        {
            var panel = new StackPanel();
            panel.Children.Add(Text(title, 15, true, "#FFFFFF"));
            panel.Children.Add(Text(description, 11, false, "#999999", 0, 7));

            var card = new Border
            {
                Background = Brush("#171717"),
                BorderBrush = Brush("#303030"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(17),
                Cursor = Cursors.Hand,
                Child = panel
            };

            card.MouseLeftButtonUp += (_, _) => action();
            return card;
        }

        // INTEGRATIONS

        private void BuildIntegrations()
        {
            AddHeading("Connected applications");
            AddInfoCard("Roblox Player", FindRobloxPlayer() ?? "Not detected",
                "Detected Roblox Player executable.");
            AddInfoCard("Roblox Studio", FindRobloxStudio() ?? "Not detected",
                "Detected Roblox Studio executable.");
            AddAction("Open Roblox website", () => OpenUrl("https://www.roblox.com/"));
            AddAction("Open Roblox installation folder", OpenRobloxFolder);
        }

        private void BuildBootstrapper()
        {
            AddHeading("Roblox bootstrapper");
            AddInfoCard("Installation status",
                FindRobloxPlayer() == null ? "Roblox not found" : "Roblox detected",
                "Checks the standard Roblox installation folder.");
            AddAction("Launch Roblox Player", LaunchRoblox);
            AddAction("Launch Roblox Studio", LaunchStudio);
            AddAction("Open Roblox folder", OpenRobloxFolder);
            AddNote("This launcher starts the official Roblox installation. It does not replace Roblox's updater.");
        }

        // SHORTCUTS

        private void BuildShortcuts()
        {
            AddHeading("Your shortcuts");
            AddNote("Add shortcuts to applications on your computer.");
            AddAction("＋  Add application shortcut", AddShortcut);

            var file = Path.Combine(appFolder, "shortcuts.json");
            var shortcuts = ReadStringList(file);

            foreach (var path in shortcuts)
            {
                AddAction(Path.GetFileName(path), () =>
                {
                    if (File.Exists(path))
                        StartProgram(path);
                    else
                        MessageBox.Show("The selected file no longer exists.");
                });
            }

            if (shortcuts.Count == 0)
                AddNote("No shortcuts added yet.");
        }

        private void AddShortcut()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Choose an application",
                Filter = "Applications (*.exe)|*.exe|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            var file = Path.Combine(appFolder, "shortcuts.json");
            var list = ReadStringList(file);

            if (!list.Contains(dialog.FileName))
                list.Add(dialog.FileName);

            WriteStringList(file, list);
            ShowPage("Shortcuts");
        }

        // FASTFLAGS

        private void BuildFastFlagSettings()
        {
            AddHeading("FastFlag presets");
            AddNote("Select a preset to place its values in your FastFlag configuration. Roblox may ignore unsupported flags.");

            AddAction("Grey sky preset", () =>
            {
                flagsJson = """
                {
                  "FFlagDebugSkyGray": true,
                  "FFlagDisablePostFx": true,
                  "FFlagSkyUseRGBEEncoding": false,
                  "FFlagCloudsReflectOnWater": false,
                  "FFlagNewLightAttenuation": false
                }
                """;

                SaveFlags();
                ShowPage("FastFlag Editor");
            });

            AddAction("Empty configuration", () =>
            {
                flagsJson = "{}";
                SaveFlags();
                ShowPage("FastFlag Editor");
            });

            AddAction("Open FastFlag Editor", () => ShowPage("FastFlag Editor"));
            AddAction("Open FastFlags Profiles", () => ShowPage("FastFlags Profiles"));
        }

        private void BuildFastFlagEditor()
        {
            AddHeading("FastFlag JSON editor");
            AddNote("Edit your configuration below. JSON is validated before it is saved.");

            flagsEditor = new TextBox
            {
                Text = flagsJson,
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                MinHeight = 330,
                Padding = new Thickness(12),
                Background = Brush("#171717"),
                Foreground = Brushes.White,
                BorderBrush = Brush("#383838"),
                BorderThickness = new Thickness(1)
            };

            ContentHost.Children.Add(flagsEditor);

            AddAction("＋  Add FastFlag", AddFastFlag);
            AddAction("Import JSON", ImportFlags);
            AddAction("Export JSON", ExportFlags);
            AddAction("Delete all FastFlags", DeleteAllFlags);
            AddAction("Apply configuration", ApplyFlags);
            AddAction("Open FastFlags Profiles", () => ShowPage("FastFlags Profiles"));
        }

        private void AddFastFlag()
        {
            if (flagsEditor == null) return;

            var name = Ask("FastFlag name:", "NewFastFlag");
            if (string.IsNullOrWhiteSpace(name)) return;

            var value = Ask("Value (true, false, number or text):", "true");
            if (value == null) return;

            try
            {
                var node = JsonNode.Parse(flagsEditor.Text) as JsonObject
                    ?? new JsonObject();

                JsonNode? parsedValue;

                if (bool.TryParse(value, out var boolean))
                    parsedValue = JsonValue.Create(boolean);
                else if (long.TryParse(value, out var number))
                    parsedValue = JsonValue.Create(number);
                else
                    parsedValue = JsonValue.Create(value);

                node[name] = parsedValue;
                flagsEditor.Text = node.ToJsonString(JsonOptions);
            }
            catch
            {
                MessageBox.Show("Your current JSON is invalid. Fix it before adding a FastFlag.");
            }
        }

        private void ImportFlags()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                var text = File.ReadAllText(dialog.FileName);
                ValidateFlags(text);
                flagsJson = text;
                SaveFlags();
                ShowPage("FastFlag Editor");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ExportFlags()
        {
            var text = flagsEditor?.Text ?? flagsJson;

            try
            {
                ValidateFlags(text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Invalid JSON");
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "FastFlags.json"
            };

            if (dialog.ShowDialog() == true)
                File.WriteAllText(dialog.FileName, text);
        }

        private void DeleteAllFlags()
        {
            if (MessageBox.Show("Delete all FastFlags?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            flagsJson = "{}";
            if (flagsEditor != null)
                flagsEditor.Text = flagsJson;

            SaveFlags();
        }

        private void ApplyFlags()
        {
            var text = flagsEditor?.Text ?? flagsJson;

            try
            {
                ValidateFlags(text);

                var version = FindRobloxVersionFolder();
                if (version == null)
                {
                    MessageBox.Show("Roblox installation was not found.");
                    return;
                }

                var clientSettings = Path.Combine(version, "ClientSettings");
                Directory.CreateDirectory(clientSettings);

                var target = Path.Combine(clientSettings, "ClientAppSettings.json");

                if (File.Exists(target))
                {
                    var backup = target + ".backup";
                    File.Copy(target, backup, true);
                }

                File.WriteAllText(target, text);
                flagsJson = text;
                SaveFlags();

                MessageBox.Show("FastFlags configuration saved to Roblox ClientSettings.",
                    "TWI_STRAP");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ValidateFlags(string text)
        {
            var node = JsonNode.Parse(text);

            if (node is not JsonObject)
                throw new Exception("FastFlags JSON must contain a JSON object.");
        }

        // PROFILES

        private void BuildProfiles()
        {
            AddHeading("FastFlags Profiles");
            AddNote("Save your current configuration as a profile or load an existing one.");

            AddAction("Save current profile", SaveProfile);

            var files = Directory.GetFiles(profilesFolder, "*.json");

            foreach (var file in files)
            {
                var name = Path.GetFileNameWithoutExtension(file);

                AddAction("Load: " + name, () =>
                {
                    try
                    {
                        var content = File.ReadAllText(file);
                        ValidateFlags(content);
                        flagsJson = content;
                        SaveFlags();
                        ShowPage("FastFlag Editor");
                    }
                    catch (Exception ex)
                    {
                        ShowError(ex);
                    }
                });

                AddAction("Delete: " + name, () =>
                {
                    if (MessageBox.Show("Delete this profile?", "Confirm",
                        MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        File.Delete(file);
                        ShowPage("FastFlags Profiles");
                    }
                });
            }

            if (files.Length == 0)
                AddNote("No profiles saved yet.");
        }

        private void SaveProfile()
        {
            var name = Ask("Profile name:", "MyProfile");
            if (string.IsNullOrWhiteSpace(name)) return;

            try
            {
                ValidateFlags(flagsJson);
                var safeName = SafeFileName(name);
                File.WriteAllText(
                    Path.Combine(profilesFolder, safeName + ".json"),
                    flagsJson);

                ShowPage("FastFlags Profiles");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // MODS

        private void BuildMods()
        {
            AddHeading("My Mods");
            AddNote("Manage local mod files. This page does not inject code into Roblox.");

            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
            AddAction("Add mod file", AddMod);

            var files = Directory.GetFiles(modsFolder);

            foreach (var file in files)
            {
                AddInfoCard(Path.GetFileName(file), file, "Local mod file.");
            }

            if (files.Length == 0)
                AddNote("No local mod files found.");
        }

        private void AddMod()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select a mod file",
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            var destination = Path.Combine(
                modsFolder, Path.GetFileName(dialog.FileName));

            File.Copy(dialog.FileName, destination, true);
            ShowPage("Mods");
        }

        private void BuildCommunityMods()
        {
            AddHeading("Community Mods");
            AddNote("Community mod browsing is not connected yet.");
            AddAction("Open Roblox website", () => OpenUrl("https://www.roblox.com/"));
        }

        private void BuildPresetMods()
        {
            AddHeading("Preset Mods");
            AddNote("Create and manage local preset descriptions.");
            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
            AddAction("Create preset", CreatePreset);
        }

        private void CreatePreset()
        {
            var name = Ask("Preset name:", "MyPreset");
            if (string.IsNullOrWhiteSpace(name)) return;

            var data = new JsonObject
            {
                ["name"] = name,
                ["created"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            File.WriteAllText(
                Path.Combine(modsFolder, SafeFileName(name) + ".json"),
                data.ToJsonString(JsonOptions));

            ShowPage("Preset Mods");
        }

        private void BuildModGenerator()
        {
            AddHeading("Mod Generator");
            AddNote("Create a basic JSON preset description.");

            var nameBox = MakeInput("Preset name");
            var descriptionBox = MakeInput("Description");

            ContentHost.Children.Add(nameBox);
            ContentHost.Children.Add(descriptionBox);

            AddAction("Generate preset JSON", () =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Enter a preset name.");
                    return;
                }

                var data = new JsonObject
                {
                    ["name"] = nameBox.Text.Trim(),
                    ["description"] = descriptionBox.Text,
                    ["created"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["files"] = new JsonArray()
                };

                var path = Path.Combine(
                    modsFolder, SafeFileName(nameBox.Text) + ".json");

                File.WriteAllText(path, data.ToJsonString(JsonOptions));
                MessageBox.Show("Preset created.");
                ShowPage("Preset Mods");
            });
        }

        // ROBLOX SETTINGS

        private void BuildRobloxSettings()
        {
            AddHeading("Roblox installation");

            AddInfoCard("Player executable",
                FindRobloxPlayer() ?? "Not detected",
                "Detected Roblox Player path.");

            AddInfoCard("Studio executable",
                FindRobloxStudio() ?? "Not detected",
                "Detected Roblox Studio path.");

            AddAction("Open Roblox folder", OpenRobloxFolder);
            AddAction("Open Roblox website", () => OpenUrl("https://www.roblox.com/"));
            AddAction("Open Roblox ClientSettings", OpenRobloxSettingsFolder);
            AddAction("Launch Roblox Player", LaunchRoblox);
            AddAction("Launch Roblox Studio", LaunchStudio);
        }

        private void BuildOptimization()
        {
            AddHeading("Optimization preferences");
            AddNote("These are launcher preferences. They do not guarantee higher FPS or lower ping.");

            AddToggle("Show FPS preference", "ShowFps");
            AddToggle("Prefer lower background activity", "LowBackgroundActivity");
            AddToggle("Keep configuration backups", "KeepBackups");
        }

        // APPEARANCE AND SETTINGS

        private void BuildAppearance()
        {
            AddHeading("Appearance");
            AddInfoCard("Theme", "Black and white", "TWI_STRAP interface theme.");
            AddNote("The current interface uses a black background and white controls.");
        }

        private void BuildSettings()
        {
            AddHeading("General settings");

            AddToggle("Auto-save configuration", "AutoSave");
            AddToggle("Safe Settings", "SafeSettings");
            AddToggle("Keep backups", "KeepBackups");
            AddToggle("Windowed mode preference", "WindowedMode");

            AddAction("Open TWI_STRAP data folder", () => OpenFolder(appFolder));
            AddAction("Open FastFlag profiles folder", () => OpenFolder(profilesFolder));
            AddAction("Save settings now", SaveSettings);

            AddNote("Windowed mode is stored as a preference. It does not force every Roblox experience into windowed mode.");
        }

        private void AddToggle(string label, string key)
        {
            var check = new CheckBox
            {
                Content = label,
                IsChecked = settings.TryGetValue(key, out var value) && value,
                Foreground = Brushes.White,
                FontSize = 13,
                Margin = new Thickness(4, 10, 4, 10)
            };

            check.Checked += (_, _) =>
            {
                settings[key] = true;
                SaveSettings();
            };

            check.Unchecked += (_, _) =>
            {
                settings[key] = false;
                SaveSettings();
            };

            ContentHost.Children.Add(new Border
            {
                Background = Brush("#171717"),
                BorderBrush = Brush("#303030"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 8),
                Child = check
            });
        }

        // ROBLOX DETECTION AND LAUNCH

        private string? FindRobloxVersionFolder()
        {
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");

            if (!Directory.Exists(root)) return null;

            return Directory.GetDirectories(root)
                .OrderByDescending(Directory.GetLastWriteTime)
                .FirstOrDefault(folder =>
                    File.Exists(Path.Combine(folder, "RobloxPlayerBeta.exe")));
        }

        private string? FindRobloxPlayer()
        {
            var version = FindRobloxVersionFolder();
            if (version == null) return null;

            var path = Path.Combine(version, "RobloxPlayerBeta.exe");
            return File.Exists(path) ? path : null;
        }

        private string? FindRobloxStudio()
        {
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");

            if (!Directory.Exists(root)) return null;

            foreach (var folder in Directory.GetDirectories(root)
                .OrderByDescending(Directory.GetLastWriteTime))
            {
                var path = Path.Combine(folder, "RobloxStudioBeta.exe");
                if (File.Exists(path)) return path;
            }

            return null;
        }

        private void LaunchRoblox()
        {
            var path = FindRobloxPlayer();

            if (path == null)
            {
                MessageBox.Show("Roblox Player was not found. Install Roblox and try again.");
                return;
            }

            StartProgram(path);
        }

        private void LaunchStudio()
        {
            var path = FindRobloxStudio();

            if (path == null)
            {
                MessageBox.Show("Roblox Studio was not found.");
                return;
            }

            StartProgram(path);
        }

        private void StartProgram(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void OpenRobloxFolder()
        {
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Roblox");

            Directory.CreateDirectory(root);
            OpenFolder(root);
        }

        private void OpenRobloxSettingsFolder()
        {
            var version = FindRobloxVersionFolder();

            if (version == null)
            {
                MessageBox.Show("Roblox installation was not found.");
                return;
            }

            var folder = Path.Combine(version, "ClientSettings");
            Directory.CreateDirectory(folder);
            OpenFolder(folder);
        }

        // UI HELPERS

        private void AddHeading(string value)
        {
            ContentHost.Children.Add(Text(value, 19, true, "#FFFFFF", 0, 0));
        }

        private void AddNote(string value)
        {
            ContentHost.Children.Add(new Border
            {
                Background = Brush("#171717"),
                BorderBrush = Brush("#303030"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(14),
                Margin = new Thickness(0, 0, 0, 13),
                Child = Text(value, 12, false, "#BBBBBB")
            });
        }

        private void AddInfoCard(string title, string value, string description)
        {
            var panel = new StackPanel();
            panel.Children.Add(Text(title, 14, true, "#FFFFFF"));
            panel.Children.Add(Text(value, 12, true, "#DDDDDD", 0, 5));
            panel.Children.Add(Text(description, 11, false, "#999999", 0, 4));

            ContentHost.Children.Add(new Border
            {
                Background = Brush("#171717"),
                BorderBrush = Brush("#303030"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 10),
                Child = panel
            });
        }

        private void AddAction(string label, Action action)
        {
            ContentHost.Children.Add(ActionButton(label, action));
        }

        private Button ActionButton(string label, Action action)
        {
            var button = new Button
            {
                Content = label,
                Height = 43,
                Padding = new Thickness(14, 0, 14, 0),
                Margin = new Thickness(0, 0, 0, 9),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Background = Brush("#171717"),
                Foreground = Brushes.White,
                BorderBrush = Brush("#383838"),
                BorderThickness = new Thickness(1),
                FontSize = 12,
                Cursor = Cursors.Hand
            };

            button.Click += (_, _) => action();
            return button;
        }

        private Button SmallButton(string label, Action action)
        {
            var button = new Button
            {
                Content = label,
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(5, 0, 0, 0),
                Background = Brushes.White,
                Foreground = Brush("#090909"),
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };

            button.Click += (_, _) => action();
            return button;
        }

        private TextBlock Text(
            string value,
            double size,
            bool bold,
            string color,
            double left = 0,
            double top = 0)
        {
            return new TextBlock
            {
                Text = value,
                FontSize = size,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                Foreground = Brush(color),
                Margin = new Thickness(left, top, 0, 0),
                TextWrapping = TextWrapping.Wrap
            };
        }

        private TextBox MakeInput(string placeholder)
        {
            return new TextBox
            {
                Text = "",
                ToolTip = placeholder,
                Height = 38,
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 10),
                FontSize = 12,
                Background = Brush("#171717"),
                Foreground = Brushes.White,
                BorderBrush = Brush("#383838")
            };
        }

        private SolidColorBrush Brush(string hex)
        {
            return new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(hex));
        }

        // FILES AND SETTINGS

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                {
                    settings = JsonSerializer.Deserialize<Dictionary<string, bool>>(
                        File.ReadAllText(settingsFile)) ?? new();
                }
            }
            catch
            {
                settings = new();
            }

            if (!settings.ContainsKey("AutoSave")) settings["AutoSave"] = true;
            if (!settings.ContainsKey("SafeSettings")) settings["SafeSettings"] = true;
            if (!settings.ContainsKey("KeepBackups")) settings["KeepBackups"] = true;
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(appFolder);
                File.WriteAllText(settingsFile,
                    JsonSerializer.Serialize(settings, JsonOptions));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadFlags()
        {
            try
            {
                if (File.Exists(flagsFile))
                {
                    flagsJson = File.ReadAllText(flagsFile);
                    ValidateFlags(flagsJson);
                }
            }
            catch
            {
                flagsJson = "{}";
            }
        }

        private void SaveFlags()
        {
            try
            {
                if (settings.TryGetValue("AutoSave", out var enabled) && !enabled)
                    return;

                ValidateFlags(flagsJson);
                File.WriteAllText(flagsFile, flagsJson);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private List<string> ReadStringList(string path)
        {
            try
            {
                if (File.Exists(path))
                    return JsonSerializer.Deserialize<List<string>>(
                        File.ReadAllText(path)) ?? new();
            }
            catch { }

            return new();
        }

        private void WriteStringList(string path, List<string> values)
        {
            File.WriteAllText(path,
                JsonSerializer.Serialize(values, JsonOptions));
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
                ShowError(ex);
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
                ShowError(ex);
            }
        }

        private string SafeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            return string.Join("_", name.Split(invalid, StringSplitOptions.RemoveEmptyEntries));
        }

        private string? Ask(string title, string defaultValue)
        {
            var dialog = new Window
            {
                Title = "TWI_STRAP",
                Width = 380,
                Height = 165,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = Brush("#111111"),
                Foreground = Brushes.White
            };

            var panel = new StackPanel { Margin = new Thickness(18) };
            panel.Children.Add(Text(title, 13, true, "#FFFFFF"));

            var input = new TextBox
            {
                Text = defaultValue,
                Height = 32,
                Margin = new Thickness(0, 12, 0, 12),
                Padding = new Thickness(7),
                Background = Brush("#202020"),
                Foreground = Brushes.White,
                BorderBrush = Brush("#444444")
            };

            panel.Children.Add(input);

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            string? result = null;

            buttons.Children.Add(SmallButton("Cancel", () =>
                dialog.DialogResult = false));

            buttons.Children.Add(SmallButton("OK", () =>
            {
                result = input.Text;
                dialog.DialogResult = true;
            }));

            panel.Children.Add(buttons);
            dialog.Content = panel;

            return dialog.ShowDialog() == true ? result : null;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "TWI_STRAP error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // WINDOW BUTTONS

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
