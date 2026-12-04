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
using System.Windows.Media;

namespace TwiStrap
{
    public partial class MainWindow : Window
    {
        private readonly string appFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "twi_strap");

        private readonly string profilesFolder;
        private readonly string modsFolder;
        private readonly string presetsFolder;
        private readonly string settingsFile;
        private readonly string flagsFile;

        private Dictionary<string, bool> settings = new();
        private string flagsJson = "{}";
        private TextBox? flagsEditor;

        public MainWindow()
        {
            InitializeComponent();

            profilesFolder = Path.Combine(appFolder, "FastFlagProfiles");
            modsFolder = Path.Combine(appFolder, "Mods");
            presetsFolder = Path.Combine(appFolder, "ModPresets");
            settingsFile = Path.Combine(appFolder, "settings.json");
            flagsFile = Path.Combine(appFolder, "FastFlags.json");

            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(profilesFolder);
            Directory.CreateDirectory(modsFolder);
            Directory.CreateDirectory(presetsFolder);

            LoadSettings();
            LoadFlags();
            BuildNavigation();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowPage("Home");
        }

        // ---------------------------------------------------------
        // NAVIGATION
        // ---------------------------------------------------------

        private void BuildNavigation()
        {
            NavigationHost.Children.Clear();

            AddNavGroup("HOME",
                ("⌂", "Home"),
                ("＋", "Integrations"),
                ("›", "Bootstrapper"),
                ("#", "Shortcuts"));

            AddNavGroup("FASTFLAGS",
                ("P", "FastFlag Settings"),
                ("/", "FastFlag Editor"),
                ("=", "FastFlags Profiles"));

            AddNavGroup("MODS",
                ("_", "Mods"),
                ("C", "Community Mods"),
                ("=", "Preset Mods"),
                ("O", "Mod Generator"));

            AddNavGroup("ROBLOX",
                (":", "Roblox Settings"),
                ("^", "Roblox Optimization"));

            AddNavGroup("SETTINGS",
                ("T", "Appearance"),
                ("⚙", "Settings"));
        }

        private void AddNavGroup(string title, params (string icon, string page)[] items)
        {
            var heading = new TextBlock
            {
                Text = title,
                Foreground = new SolidColorBrush(Color.FromRgb(139, 139, 153)),
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(10, 17, 0, 7)
            };

            NavigationHost.Children.Add(heading);

            foreach (var item in items)
            {
                var button = new Button
                {
                    Content = item.icon + "     " + item.page,
                    Tag = item.page,
                    Height = 38,
                    Margin = new Thickness(0, 2, 0, 2),
                    Padding = new Thickness(12, 0, 8, 0),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Background = Brushes.Transparent,
                    Foreground = new SolidColorBrush(Color.FromRgb(220, 220, 230)),
                    BorderThickness = new Thickness(0),
                    FontSize = 12,
                    Cursor = System.Windows.Input.Cursors.Hand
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
                SaveFlags();
                flagsEditor = null;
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
                "Home" => "Launch Roblox your way",
                "FastFlag Settings" => "Configure your Roblox FastFlags",
                "FastFlag Editor" => "Edit and manage your JSON configuration",
                "FastFlags Profiles" => "Save and load your FastFlag configurations",
                "Mods" => "Manage your local mod files",
                "Settings" => "Configure twi_strap",
                "Appearance" => "Customize the launcher",
                _ => "twi_strap configuration"
            };
        }

        // ---------------------------------------------------------
        // HOME
        // ---------------------------------------------------------

        private void BuildHome()
        {
            var layout = new Grid();
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });

            var left = new StackPanel { Margin = new Thickness(0, 5, 24, 0) };

            var logo = new Border
            {
                Width = 125,
                Height = 125,
                CornerRadius = new CornerRadius(25),
                Background = Brush("#7655D9"),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new TextBlock
                {
                    Text = "V",
                    FontSize = 82,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };

            left.Children.Add(logo);
            left.Children.Add(Text("twi_strap", 27, true, "#252530", 0, 18));
            left.Children.Add(Text("Version 1.0", 12, false, "#858591", 0, 5));
            left.Children.Add(Text("Launch Roblox\nyour way", 18, true, "#343440", 0, 24));
            left.Children.Add(Text("Need help or want to hang out?", 12, false, "#777783", 0, 5));

            left.Children.Add(ActionButton("Open Roblox website", () =>
                OpenUrl("https://www.roblox.com/")));

            Grid.SetColumn(left, 0);
            layout.Children.Add(left);

            var right = new StackPanel();

            var status = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 15),
                Child = new StackPanel()
            };

            ((StackPanel)status.Child).Children.Add(Text("●  Ready", 15, true, "#319B68"));
            ((StackPanel)status.Child).Children.Add(Text(
                FindRobloxPlayer() == null ? "Roblox installation not detected" : "Roblox installation detected",
                11, false, "#858591", 0, 4));

            right.Children.Add(status);

            var launchCard = new Border
            {
                Background = Brush("#7655D9"),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(22),
                Margin = new Thickness(0, 0, 0, 15),
                Child = new StackPanel()
            };

            ((StackPanel)launchCard.Child).Children.Add(Text("Launch Roblox", 22, true, "#FFFFFF"));
            ((StackPanel)launchCard.Child).Children.Add(Text("Jump into Roblox Player", 12, false, "#E8E1FF", 0, 5));

            var launchButton = new Button
            {
                Content = "▶   LAUNCH ROBLOX",
                Height = 43,
                Margin = new Thickness(0, 18, 0, 0),
                Background = Brushes.White,
                Foreground = Brush("#7655D9"),
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
            launchButton.Click += (_, _) => LaunchRoblox();
            ((StackPanel)launchCard.Child).Children.Add(launchButton);

            right.Children.Add(launchCard);

            var cards = new Grid();
            cards.ColumnDefinitions.Add(new ColumnDefinition());
            cards.ColumnDefinitions.Add(new ColumnDefinition());

            var settingsCard = MakeCard("⚙  Settings", "Tune twi_strap to your liking", () => ShowPage("Settings"));
            var studioCard = MakeCard("▣  Studio", "Open Roblox Studio", LaunchStudio);

            settingsCard.Margin = new Thickness(0, 0, 7, 0);
            studioCard.Margin = new Thickness(7, 0, 0, 0);

            Grid.SetColumn(studioCard, 1);
            cards.Children.Add(settingsCard);
            cards.Children.Add(studioCard);
            right.Children.Add(cards);

            right.Children.Add(Text(
                "ⓘ  Roblox will open with your current configuration.",
                11, false, "#858591", 0, 18));

            Grid.SetColumn(right, 1);
            layout.Children.Add(right);

            ContentHost.Children.Add(layout);
        }

        // ---------------------------------------------------------
        // INTEGRATIONS / BOOTSTRAPPER
        // ---------------------------------------------------------

        private void BuildIntegrations()
        {
            AddHeading("Connected applications");

            AddInfoCard("Roblox Player",
                FindRobloxPlayer() ?? "Not detected",
                "Detects the installed Roblox Player executable.");

            AddInfoCard("Roblox Studio",
                FindRobloxStudio() ?? "Not detected",
                "Detects the installed Roblox Studio executable.");

            AddAction("Open Roblox website", () => OpenUrl("https://www.roblox.com/"));
            AddAction("Open Roblox installation folder", OpenRobloxFolder);
            AddAction("Refresh installation detection", () => ShowPage("Integrations"));
        }

        private void BuildBootstrapper()
        {
            AddHeading("Roblox bootstrapper");

            AddInfoCard("Installation status",
                FindRobloxPlayer() == null ? "Roblox not found" : "Roblox detected",
                "twi_strap checks the standard local Roblox installation folders.");

            AddAction("Launch Roblox Player", LaunchRoblox);
            AddAction("Launch Roblox Studio", LaunchStudio);
            AddAction("Open Roblox versions folder", OpenRobloxFolder);

            AddNote("This page currently detects and launches the official Roblox installation. It does not replace Roblox's updater or modify its installation files.");
        }

        // ---------------------------------------------------------
        // SHORTCUTS
        // ---------------------------------------------------------

        private void BuildShortcuts()
        {
            AddHeading("Your shortcuts");
            AddNote("Add shortcuts to programs on your computer. They are saved locally by twi_strap.");

            AddAction("＋  Add application shortcut", AddShortcut);

            var file = Path.Combine(appFolder, "shortcuts.json");
            var shortcuts = ReadStringList(file);

            foreach (var path in shortcuts)
            {
                var row = MakeCard(Path.GetFileName(path), path, () =>
                {
                    try
                    {
                        if (File.Exists(path))
                            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                        else
                            MessageBox.Show("The selected file no longer exists.");
                    }
                    catch (Exception ex) { ShowError(ex); }
                });

                ContentHost.Children.Add(row);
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

        // ---------------------------------------------------------
        // FASTFLAGS
        // ---------------------------------------------------------

        private void BuildFastFlagSettings()
        {
            AddHeading("FastFlag presets");
            AddNote("Choose a preset to place its values in your FastFlag configuration. Roblox may ignore flags that are unsupported by its current client.");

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

            AddNote("Presets are configuration suggestions, not guaranteed Roblox features. Some FastFlags may be ignored or removed by Roblox.");
        }

        private void BuildFastFlagEditor()
        {
            AddHeading("FastFlag JSON editor");
            AddNote("Edit your configuration below. The editor checks that the JSON is valid before applying it.");

            flagsEditor = new TextBox
            {
                Text = flagsJson,
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = System.Windows.TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 13,
                MinHeight = 330,
                Padding = new Thickness(12),
                Background = Brushes.White,
                Foreground = Brush("#252530"),
                BorderBrush = Brush("#DDDEE7"),
                BorderThickness = new Thickness(1)
            };

            ContentHost.Children.Add(flagsEditor);

            AddAction("＋  Add FastFlag", AddFastFlag);
            AddAction("Import JSON", ImportFlags);
            AddAction("Export JSON", ExportFlags);
            AddAction("Delete all FastFlags", DeleteAllFlags);
            AddAction("Apply configuration to Roblox", ApplyFlags);
            AddAction("Open FastFlags Profiles", () => ShowPage("FastFlags Profiles"));
        }

        private void AddFastFlag()
        {
            if (flagsEditor == null) return;

            var name = Ask("FastFlag name:", "NewFastFlag");
            if (string.IsNullOrWhiteSpace(name)) return;

            var value = Ask("Value (true, false, or text):", "true");
            if (value == null) return;

            try
            {
                var node = JsonNode.Parse(flagsEditor.Text) as JsonObject ?? new JsonObject();

                JsonNode? parsedValue;
                if (bool.TryParse(value, out var boolean))
                    parsedValue = JsonValue.Create(boolean);
                else if (long.TryParse(value, out var number))
                    parsedValue = JsonValue.Create(number);
                else
                    parsedValue = JsonValue.Create(value);

                node[name] = parsedValue;
                flagsEditor.Text = node.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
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
            catch (Exception ex) { ShowError(ex); }
        }

        private void ExportFlags()
        {
            var text = flagsEditor?.Text ?? flagsJson;

            try { ValidateFlags(text); }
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
            if (MessageBox.Show("Delete all FastFlags from this editor?",
                "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            if (flagsEditor != null) flagsEditor.Text = "{}";
            flagsJson = "{}";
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
                    MessageBox.Show("Roblox installation was not found. Install Roblox first.");
                    return;
                }

                var targetFolder = Path.Combine(version, "ClientSettings");
                Directory.CreateDirectory(targetFolder);

                var targetFile = Path.Combine(targetFolder, "ClientAppSettings.json");

                if (File.Exists(targetFile))
                {
                    var backup = targetFile + ".backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    File.Copy(targetFile, backup, true);
                }

                File.WriteAllText(targetFile, text);
                flagsJson = text;
                SaveFlags();

                MessageBox.Show(
                    "Configuration copied to Roblox ClientSettings.\n\n" +
                    "Roblox may ignore unsupported FastFlags. A backup of the previous file was created if one existed.",
                    "twi_strap");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ValidateFlags(string text)
        {
            using var document = JsonDocument.Parse(text);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("The JSON root must be an object { ... }.");
        }

        // ---------------------------------------------------------
        // FASTFLAG PROFILES
        // ---------------------------------------------------------

        private void BuildProfiles()
        {
            AddHeading("FastFlag profiles");
            AddNote("Save your current JSON configuration as a profile, then load it whenever you want.");

            AddAction("＋  Save current configuration as profile", SaveProfile);
            AddAction("Import profile from JSON", ImportProfile);

            var files = Directory.GetFiles(profilesFolder, "*.json");

            foreach (var profile in files)
            {
                var name = Path.GetFileNameWithoutExtension(profile);

                var card = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var row = new DockPanel();

                var delete = SmallButton("Delete", () =>
                {
                    if (MessageBox.Show("Delete profile " + name + "?", "Confirm",
                        MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        File.Delete(profile);
                        ShowPage("FastFlags Profiles");
                    }
                });

                DockPanel.SetDock(delete, Dock.Right);
                row.Children.Add(delete);

                var load = SmallButton("Load", () =>
                {
                    try
                    {
                        var text = File.ReadAllText(profile);
                        ValidateFlags(text);
                        flagsJson = text;
                        SaveFlags();
                        ShowPage("FastFlag Editor");
                    }
                    catch (Exception ex) { ShowError(ex); }
                });

                DockPanel.SetDock(load, Dock.Right);
                row.Children.Add(load);

                row.Children.Add(Text(name, 14, true, "#252530"));
                card.Child = row;
                ContentHost.Children.Add(card);
            }

            if (files.Length == 0)
                AddNote("You have no saved profiles yet.");
        }

        private void SaveProfile()
        {
            var name = Ask("Profile name:", "My profile");
            if (string.IsNullOrWhiteSpace(name)) return;

            var safeName = string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
            var text = flagsEditor?.Text ?? flagsJson;

            try
            {
                ValidateFlags(text);
                File.WriteAllText(Path.Combine(profilesFolder, safeName + ".json"), text);
                MessageBox.Show("Profile saved.");
                ShowPage("FastFlags Profiles");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ImportProfile()
        {
            var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dialog.ShowDialog() != true) return;

            try
            {
                var text = File.ReadAllText(dialog.FileName);
                ValidateFlags(text);

                var destination = Path.Combine(profilesFolder, Path.GetFileName(dialog.FileName));
                File.Copy(dialog.FileName, destination, true);

                MessageBox.Show("Profile imported.");
                ShowPage("FastFlags Profiles");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ---------------------------------------------------------
        // MODS
        // ---------------------------------------------------------

        private void BuildMods()
        {
            AddHeading("Local mod library");
            AddNote("This page manages files in twi_strap's own Mods folder. It does not inject files into Roblox.");

            AddAction("＋  Import mod files", ImportModFiles);
            AddAction("Open Mods folder", () => OpenFolder(modsFolder));
            AddAction("Refresh mod list", () => ShowPage("Mods"));

            var files = Directory.GetFiles(modsFolder);

            foreach (var file in files)
            {
                AddInfoCard(Path.GetFileName(file), file, "Stored in your local twi_strap Mods folder.");
            }

            if (files.Length == 0)
                AddNote("No local mod files have been added.");
        }

        private void ImportModFiles()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select mod files",
                Multiselect = true,
                Filter = "All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() != true) return;

            foreach (var file in dialog.FileNames)
            {
                var destination = Path.Combine(modsFolder, Path.GetFileName(file));
                File.Copy(file, destination, true);
            }

            ShowPage("Mods");
        }

        private void BuildCommunityMods()
        {
            AddHeading("Community mods");
            AddNote("This section is ready for community sources. Only add files from sources you trust.");

            AddAction("Open local Mods folder", () => OpenFolder(modsFolder));
            AddAction("Import a community mod file", ImportModFiles);

            AddInfoCard("Community library",
                "Local imports",
                "Imported files are stored locally. Online downloads and automatic installation are not enabled in this version.");
        }

        private void BuildPresetMods()
        {
            AddHeading("Preset mods");
            AddNote("Create and store preset configuration files in your local preset library.");

            AddAction("＋  Create preset", CreateModPreset);
            AddAction("Open preset folder", () => OpenFolder(presetsFolder));

            foreach (var file in Directory.GetFiles(presetsFolder, "*.json"))
            {
                AddInfoCard(Path.GetFileNameWithoutExtension(file),
                    file,
                    "Saved local preset");
            }
        }

        private void CreateModPreset()
        {
            var name = Ask("Preset name:", "My preset");
            if (string.IsNullOrWhiteSpace(name)) return;

            var safeName = string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
            var content = new JsonObject
            {
                ["name"] = name,
                ["created"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["description"] = "Custom twi_strap preset"
            };

            File.WriteAllText(
                Path.Combine(presetsFolder, safeName + ".json"),
                content.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

            ShowPage("Preset Mods");
        }

        private void BuildModGenerator()
        {
            AddHeading("Mod preset generator");
            AddNote("Generate a basic JSON preset file for your local mod collection.");

            var nameBox = MakeInput("Preset name");
            var descriptionBox = MakeInput("Description");

            ContentHost.Children.Add(nameBox);
            ContentHost.Children.Add(descriptionBox);

            AddAction("Generate preset JSON", () =>
            {
                var name = nameBox.Text.Trim();
                if (name.Length == 0)
                {
                    MessageBox.Show("Enter a preset name.");
                    return;
                }

                var safeName = string.Join("_", name.Split(Path.GetInvalidFileNameChars()));

                var data = new JsonObject
                {
                    ["name"] = name,
                    ["description"] = descriptionBox.Text,
                    ["created"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["files"] = new JsonArray()
                };

                File.WriteAllText(
                    Path.Combine(presetsFolder, safeName + ".json"),
                    data.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

                MessageBox.Show("Preset created in your local preset folder.");
                ShowPage("Preset Mods");
            });
        }

        // ---------------------------------------------------------
        // ROBLOX SETTINGS / OPTIMIZATION
        // ---------------------------------------------------------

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
            AddAction("Open Roblox settings folder", OpenRobloxSettingsFolder);
            AddAction("Launch Roblox Player", LaunchRoblox);
            AddAction("Launch Roblox Studio", LaunchStudio);
        }

        private void BuildOptimization()
        {
            AddHeading("Optimization preferences");

            AddNote("These are saved launcher preferences. They do not guarantee higher FPS, lower ping, or change Roblox's internal engine.");

            AddToggle("Show FPS preference", "ShowFps");
            AddToggle("Prefer lower background activity", "LowBackgroundActivity");
            AddToggle("Keep local configuration backups", "KeepBackups");

            AddAction("Open FastFlag Settings", () => ShowPage("FastFlag Settings"));
            AddAction("Open FastFlag Editor", () => ShowPage("FastFlag Editor"));
        }

        // ---------------------------------------------------------
        // APPEARANCE / SETTINGS
        // ---------------------------------------------------------

        private void BuildAppearance()
        {
            AddHeading("Appearance");

            AddInfoCard("Current theme", "Light", "The current twi_strap interface theme.");

            AddAction("Use light theme", () =>
            {
                settings["DarkTheme"] = false;
                SaveSettings();
                MessageBox.Show("Light theme is selected.");
            });

            AddAction("Use dark theme", () =>
            {
                settings["DarkTheme"] = true;
                SaveSettings();
                MessageBox.Show("Dark theme preference saved. Full dark theme support will be added to the interface later.");
            });

            AddNote("The light theme is currently active. The dark theme option saves your preference but is not yet applied to every control.");
        }

        private void BuildSettings()
        {
            AddHeading("General settings");

            AddToggle("Auto-save configuration", "AutoSave");
            AddToggle("Safe Settings", "SafeSettings");
            AddToggle("Keep backups", "KeepBackups");
            AddToggle("Windowed mode preference", "WindowedMode");

            AddAction("Open twi_strap data folder", () => OpenFolder(appFolder));
            AddAction("Open FastFlag profiles folder", () => OpenFolder(profilesFolder));
            AddAction("Save settings now", SaveSettings);

            AddNote("Windowed mode is currently stored as a preference. Roblox does not provide a universal supported launch switch for forcing every experience into windowed mode.");
        }

        private void AddToggle(string label, string key)
        {
            var check = new CheckBox
            {
                Content = label,
                IsChecked = settings.TryGetValue(key, out var value) && value,
                Foreground = Brush("#30303B"),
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

            var card = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 8),
                Child = check
            };

            ContentHost.Children.Add(card);
        }

        // ---------------------------------------------------------
        // ROBLOX DETECTION AND LAUNCH
        // ---------------------------------------------------------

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
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex) { ShowError(ex); }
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

        // ---------------------------------------------------------
        // UI HELPERS
        // ---------------------------------------------------------

        private void AddHeading(string text)
        {
            ContentHost.Children.Add(Text(text, 19, true, "#292934", 0, 12));
        }

        private void AddNote(string text)
        {
            var card = new Border
            {
                Background = Brush("#ECEAF4"),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(14),
                Margin = new Thickness(0, 0, 0, 13),
                Child = Text(text, 12, false, "#5D5B6B")
            };

            ContentHost.Children.Add(card);
        }

        private void AddInfoCard(string title, string value, string description)
        {
            var panel = new StackPanel();
            panel.Children.Add(Text(title, 14, true, "#292934"));
            panel.Children.Add(Text(value, 12, true, "#7655D9", 0, 5));
            panel.Children.Add(Text(description, 11, false, "#858591", 0, 4));

            ContentHost.Children.Add(new Border
            {
                Background = Brushes.White,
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
                Background = Brushes.White,
                Foreground = Brush("#343440"),
                BorderBrush = Brush("#E3E2EA"),
                BorderThickness = new Thickness(1),
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand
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
                Background = Brush("#7655D9"),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += (_, _) => action();
            return button;
        }

        private Border MakeCard(string title, string description, Action action)
        {
            var panel = new StackPanel();
            panel.Children.Add(Text(title, 15, true, "#292934"));
            panel.Children.Add(Text(description, 11, false, "#858591", 0, 6));

            var border = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(17),
                Cursor = System.Windows.Input.Cursors.Hand,
                Child = panel
            };

            border.MouseLeftButtonUp += (_, _) => action();
            return border;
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
                FontSize = 12
            };
        }

        private SolidColorBrush Brush(string hex)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }

        // ---------------------------------------------------------
        // FILES AND SETTINGS
        // ---------------------------------------------------------

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFile))
                    settings = JsonSerializer.Deserialize<Dictionary<string, bool>>(
                        File.ReadAllText(settingsFile)) ?? new Dictionary<string, bool>();
            }
            catch
            {
                settings = new Dictionary<string, bool>();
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
                    JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex) { ShowError(ex); }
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

                File.WriteAllText(flagsFile, flagsJson);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private List<string> ReadStringList(string path)
        {
            try
            {
                if (File.Exists(path))
                    return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(path)) ?? new List<string>();
            }
            catch { }

            return new List<string>();
        }

        private void WriteStringList(string path, List<string> values)
        {
            File.WriteAllText(path,
                JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = true }));
        }

        private void OpenFolder(string path)
        {
            try
            {
                Directory.CreateDirectory(path);
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private string? Ask(string title, string defaultValue)
        {
            var dialog = new Window
            {
                Title = "twi_strap",
                Width = 380,
                Height = 165,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = Brushes.White
            };

            var panel = new StackPanel { Margin = new Thickness(18) };
            panel.Children.Add(Text(title, 13, true, "#292934"));

            var input = new TextBox
            {
                Text = defaultValue,
                Height = 32,
                Margin = new Thickness(0, 12, 0, 12),
                Padding = new Thickness(7)
            };

            panel.Children.Add(input);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };

            string? result = null;

            var ok = SmallButton("OK", () => { result = input.Text; dialog.DialogResult = true; });
            var cancel = SmallButton("Cancel", () => dialog.DialogResult = false);

            buttons.Children.Add(cancel);
            buttons.Children.Add(ok);
            panel.Children.Add(buttons);

            dialog.Content = panel;
            return dialog.ShowDialog() == true ? result : null;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "twi_strap error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // ---------------------------------------------------------
        // WINDOW BUTTONS
        // ---------------------------------------------------------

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
