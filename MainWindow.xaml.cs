using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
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
            "TwiStrapSigma");

        private string SettingsPath => Path.Combine(appFolder, "settings.json");
        private string ProfilesFolder => Path.Combine(appFolder, "Profiles");
        private string ModsFolder => Path.Combine(appFolder, "Mods");
        private string BackupsFolder => Path.Combine(appFolder, "Backups");

        private Dictionary<string, string> settings = new();

        private TextBlock? fastFlagsStatus;
        private TextBlock? modsStatus;

        private const string EmptyJson = "{}";

        private static readonly string[] AllowedModExtensions =
        {
            ".png", ".jpg", ".jpeg", ".webp",
            ".ogg", ".wav", ".mp3",
            ".ttf", ".otf"
        };

        public MainWindow()
        {
            InitializeComponent();

            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(ProfilesFolder);
            Directory.CreateDirectory(ModsFolder);
            Directory.CreateDirectory(BackupsFolder);

            LoadSettings();
            ShowHome();
        }

        // SETTINGS

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    settings =
                        JsonSerializer.Deserialize<Dictionary<string, string>>(
                            File.ReadAllText(SettingsPath)) ?? new();
                }
            }
            catch
            {
                settings = new();
            }
        }

        private void SaveSettings()
        {
            Directory.CreateDirectory(appFolder);

            File.WriteAllText(
                SettingsPath,
                JsonSerializer.Serialize(
                    settings,
                    new JsonSerializerOptions { WriteIndented = true }));
        }

        private string GetValue(string key, string fallback = "")
        {
            return settings.TryGetValue(key, out string? value)
                ? value : fallback;
        }

        private bool GetBool(string key, bool fallback = false)
        {
            return bool.TryParse(GetValue(key), out bool result)
                ? result : fallback;
        }

        private void SetValue(string key, string value)
        {
            settings[key] = value;
            SaveSettings();
        }

        // UI HELPERS

        private StackPanel NewPage(string title, string description)
        {
            PageContent.Children.Clear();

            var root = new StackPanel();

            root.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 27,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 6)
            });

            root.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 13,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 20)
            });

            PageContent.Children.Add(new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = root
            });

            return root;
        }

        private Border MakeCard()
        {
            return new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(24, 24, 24)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 10)
            };
        }

        private Button MakeButton(string title, RoutedEventHandler action)
        {
            var button = new Button
            {
                Content = title,
                Background = Brushes.White,
                Foreground = Brushes.Black,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(16, 11, 16, 11),
                Margin = new Thickness(0, 0, 8, 8),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += action;
            return button;
        }

        private void AddToggle(
            StackPanel parent,
            string name,
            string description,
            bool defaultValue = false)
        {
            var card = MakeCard();
            var row = new Grid();

            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = GridLength.Auto });

            var text = new StackPanel();

            text.Children.Add(new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold
            });

            text.Children.Add(new TextBlock
            {
                Text = description,
                Foreground = Brushes.Gray,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 8, 0)
            });

            var check = new CheckBox
            {
                IsChecked = GetBool(name, defaultValue),
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Brushes.White
            };

            check.Checked += (_, _) => SetValue(name, "true");
            check.Unchecked += (_, _) => SetValue(name, "false");

            Grid.SetColumn(check, 1);

            row.Children.Add(text);
            row.Children.Add(check);

            card.Child = row;
            parent.Children.Add(card);
        }

        private void AddChoice(
            StackPanel parent,
            string name,
            string description,
            string[] options,
            string defaultValue)
        {
            var card = MakeCard();
            var row = new Grid();

            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(190) });

            var text = new StackPanel();

            text.Children.Add(new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold
            });

            text.Children.Add(new TextBlock
            {
                Text = description,
                Foreground = Brushes.Gray,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap
            });

            var combo = new ComboBox
            {
                ItemsSource = options,
                SelectedItem = GetValue(name, defaultValue),
                Background = Brushes.White,
                Foreground = Brushes.Black,
                Padding = new Thickness(5),
                VerticalAlignment = VerticalAlignment.Center
            };

            combo.SelectionChanged += (_, _) =>
            {
                if (combo.SelectedItem is string value)
                    SetValue(name, value);
            };

            Grid.SetColumn(combo, 1);

            row.Children.Add(text);
            row.Children.Add(combo);

            card.Child = row;
            parent.Children.Add(card);
        }

        private void AddNumber(
            StackPanel parent,
            string name,
            string description,
            string defaultValue)
        {
            var card = MakeCard();
            var row = new Grid();

            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(110) });

            var text = new StackPanel();

            text.Children.Add(new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold
            });

            text.Children.Add(new TextBlock
            {
                Text = description,
                Foreground = Brushes.Gray,
                FontSize = 11
            });

            var input = new TextBox
            {
                Text = GetValue(name, defaultValue),
                Background = Brushes.Black,
                Foreground = Brushes.White,
                Padding = new Thickness(8),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            input.LostFocus += (_, _) =>
            {
                if (int.TryParse(input.Text, out int number) && number >= 0)
                    SetValue(name, number.ToString());
                else
                    input.Text = GetValue(name, defaultValue);
            };

            Grid.SetColumn(input, 1);

            row.Children.Add(text);
            row.Children.Add(input);

            card.Child = row;
            parent.Children.Add(card);
        }

        // HOME

        private void ShowHome()
        {
            var root = NewPage(
                "TWI_STRAP SIGMA",
                "YOUR ROBLOX LAUNCHER");

            var hero = MakeCard();
            hero.Padding = new Thickness(25);

            var content = new StackPanel();

            content.Children.Add(new TextBlock
            {
                Text = "TWI_STRAP",
                FontSize = 34,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });

            content.Children.Add(new TextBlock
            {
                Text = "Your Roblox. Your settings. Your experience.",
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 8, 0, 20)
            });

            content.Children.Add(
                MakeButton("LAUNCH ROBLOX", Launch_Click));

            content.Children.Add(new TextBlock
            {
                Text = "FastFlags and backup settings can be prepared automatically before launch.",
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 12, 0, 0)
            });

            hero.Child = content;
            root.Children.Add(hero);

            var status = MakeCard();

            status.Child = new TextBlock
            {
                Text = "TWI_STRAP SIGMA • READY",
                Foreground = Brushes.LightGreen,
                FontWeight = FontWeights.Bold
            };

            root.Children.Add(status);
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        // ROBLOX LAUNCH

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveSettings();

                string? version = FindRobloxVersion();

                if (version == null)
                {
                    MessageBox.Show(
                        "Roblox Player was not found.\n\nInstall Roblox first, then try again.",
                        "TWI_STRAP",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                bool safeMode = GetBool("Safe Settings", true);
                bool autoFlags = GetBool("Auto Apply FastFlags", true);

                if (autoFlags &&
                    GetFastFlagsJson().Trim() != EmptyJson)
                {
                    ApplyFastFlagsToRoblox(safeMode);
                }

                int activeMods = GetInstalledMods()
                    .Count(path => File.Exists(
                        ModEnabledPath(Path.GetFileName(path))));

                string message =
                    "TWI_STRAP prepared your launch settings.\n\n" +
                    "FastFlags: " +
                    (autoFlags ? "automatic mode" : "automatic mode off") +
                    "\nActive mod packages: " + activeMods +
                    "\n\nNote: mod packages are managed by TWI_STRAP. " +
                    "They are not injected into the Roblox client.";

                Process.Start(new ProcessStartInfo
                {
                    FileName = "roblox://",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Roblox launch error:\n" + ex.Message,
                    "TWI_STRAP",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // GRAPHICS

        private void Graphics_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Graphics Settings",
                "Configure your Roblox graphics preferences.");

            AddToggle(root, "Force LOD on Meshes",
                "Experimental mesh setting.");

            AddToggle(root, "Lighting Attenuation",
                "Experimental lighting setting.");

            AddToggle(root, "Enable GPU Light Culling",
                "Experimental rendering setting.");

            AddChoice(root, "Frame Buffer",
                "Frame buffer option.",
                new[] { "0", "1", "2", "3", "4" }, "4");

            AddToggle(root, "High Quality Textures",
                "Experimental texture setting.");

            AddChoice(root, "Texture Quality",
                "Texture quality level.",
                new[] { "1", "2", "3" }, "3");

            AddToggle(root, "Lower Quality Textures",
                "Experimental texture setting.");

            AddToggle(root, "No Avatar Textures",
                "Experimental avatar texture setting.");

            AddToggle(root, "ShadowMap Bias",
                "Experimental shadow setting.");

            AddNumber(root, "ShadowMap Bias Value",
                "Shadow map bias value.", "75");

            AddToggle(root, "Humanoid Outline",
                "Experimental outline setting.");

            AddToggle(root, "Draw BVH Nodes",
                "Debug rendering option.");

            AddToggle(root, "No Animations",
                "Experimental animation option.");

            AddChoice(root, "Anti-Aliasing Quality (MSAA)",
                "Anti-aliasing setting.",
                new[] { "0", "2", "4", "8" }, "0");

            AddToggle(root, "Pause Voxelizer",
                "Experimental voxelizer setting.");

            AddToggle(root, "Gray Sky",
                "Requests a gray sky where supported.");

            AddToggle(root, "Disable Grass",
                "Experimental grass setting.");

            AddToggle(root, "Mesh Details",
                "Experimental mesh setting.");

            AddToggle(root,
                "Preserve Rendering Quality With Display Scaling",
                "Experimental display setting.");

            AddChoice(root, "Rendering Mode",
                "Graphics API.",
                new[] { "Direct3D11", "Vulkan", "OpenGL" },
                "Direct3D11");

            AddToggle(root, "Override Graphics Quality Level",
                "Enables a custom graphics quality setting.");

            AddChoice(root, "Graphics Quality Level",
                "Roblox graphics level.",
                Enumerable.Range(1, 10).Select(x => x.ToString()).ToArray(),
                "10");

            AddToggle(root, "Lighting Technologies",
                "Experimental lighting setting.");

            AddChoice(root, "Lighting Technology",
                "Lighting technology.",
                new[] { "Voxel", "ShadowMap", "Future" }, "Voxel");

            AddToggle(root, "Threads",
                "Experimental thread setting.");

            AddNumber(root, "Thread Count",
                "0 means default.", "0");

            AddToggle(root, "Avatar Chat Visualization",
                "Experimental chat visualization setting.");

            AddToggle(root, "HyperThreading",
                "Experimental thread setting.");

            AddToggle(root, "Smoother Terrain",
                "Experimental terrain setting.");

            AddToggle(root, "Low Quality Terrain Textures",
                "Experimental terrain setting.");

            AddChoice(root, "Terrain Texture Quality",
                "Terrain texture quality.",
                new[] { "4", "16", "32", "64" }, "4");

            AddToggle(root, "Disable Shadows",
                "Experimental shadow setting.");

            AddToggle(root, "Low Graphics - High Render Distance",
                "Experimental graphics setting.");

            AddToggle(root, "Disable Wind",
                "Experimental wind setting.");

            AddToggle(root, "Limits Light Updates",
                "Experimental lighting setting.");

            AddToggle(root, "Disables Fade In/Out Animation",
                "Experimental animation setting.");

            AddToggle(root, "Makes Avatars Shiny",
                "Experimental avatar rendering setting.");

            AddToggle(root, "Disable PostFX",
                "Disables post-processing where supported.");

            root.Children.Add(MakeButton(
                "SAVE GRAPHICS SETTINGS",
                (_, _) =>
                {
                    SaveSettings();
                    MessageBox.Show(
                        "Graphics preferences saved in TWI_STRAP.\n\n" +
                        "These preferences are not automatically converted into FastFlags.");
                }));
        }

        // FASTFLAGS

        private string GetFastFlagsJson()
        {
            return GetValue("FastFlagsJson", EmptyJson);
        }

        private Dictionary<string, JsonElement> ReadFastFlags()
        {
            using var document = JsonDocument.Parse(GetFastFlagsJson());

            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new Exception("JSON must contain an object { }.");

            var flags = new Dictionary<string, JsonElement>();

            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (string.IsNullOrWhiteSpace(property.Name))
                    throw new Exception("A flag name cannot be empty.");

                flags[property.Name] = property.Value.Clone();
            }

            return flags;
        }

        private void UpdateFastFlagsStatus()
        {
            if (fastFlagsStatus == null)
                return;

            try
            {
                var flags = ReadFastFlags();

                fastFlagsStatus.Text =
                    "Valid JSON configuration • " + flags.Count + " flags";

                fastFlagsStatus.Foreground = Brushes.LightGreen;
            }
            catch
            {
                fastFlagsStatus.Text = "No valid JSON configuration imported.";
                fastFlagsStatus.Foreground = Brushes.Orange;
            }
        }

        private void FastFlags_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "FastFlags",
                "Import and manage your Roblox JSON configuration.");

            var card = MakeCard();
            var layout = new StackPanel();

            layout.Children.Add(new TextBlock
            {
                Text = "ROBLOX FASTFLAGS",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 8)
            });

            layout.Children.Add(new TextBlock
            {
                Text = "Import a ClientAppSettings JSON file from your computer.",
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 18)
            });

            fastFlagsStatus = new TextBlock
            {
                FontSize = 13,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 18)
            };

            layout.Children.Add(fastFlagsStatus);

            var buttons = new WrapPanel();

            buttons.Children.Add(
                MakeButton("IMPORT JSON", ImportFastFlags_Click));

            buttons.Children.Add(
                MakeButton("EXPORT JSON", ExportFastFlags_Click));

            buttons.Children.Add(
                MakeButton("APPLY", ApplyFastFlags_Click));

            buttons.Children.Add(
                MakeButton("RESET", ResetFastFlags_Click));

            buttons.Children.Add(
                MakeButton("RESTORE BACKUP", RestoreRobloxConfig_Click));

            layout.Children.Add(buttons);

            card.Child = layout;
            root.Children.Add(card);

            UpdateFastFlagsStatus();
        }

        private void ImportFastFlags_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Import FastFlags JSON",
                Filter = "JSON files (*.json)|*.json",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                string json = File.ReadAllText(dialog.FileName);

                using var document = JsonDocument.Parse(json);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new Exception("The selected file must contain a JSON object.");

                string formattedJson = JsonSerializer.Serialize(
                    document.RootElement,
                    new JsonSerializerOptions { WriteIndented = true });

                SetValue("FastFlagsJson", formattedJson);
                SetValue("FastFlagsFileName", Path.GetFileName(dialog.FileName));

                UpdateFastFlagsStatus();

                MessageBox.Show(
                    "FastFlags imported successfully!\n\n" +
                    Path.GetFileName(dialog.FileName));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Import error:\n" + ex.Message);
            }
        }

        private void ExportFastFlags_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var flags = ReadFastFlags();

                var dialog = new SaveFileDialog
                {
                    Title = "Export FastFlags JSON",
                    Filter = "JSON files (*.json)|*.json",
                    FileName = "ClientAppSettings.json"
                };

                if (dialog.ShowDialog() != true)
                    return;

                File.WriteAllText(
                    dialog.FileName,
                    JsonSerializer.Serialize(
                        flags,
                        new JsonSerializerOptions { WriteIndented = true }));

                MessageBox.Show("JSON exported successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error:\n" + ex.Message);
            }
        }

        private void ResetFastFlags_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Remove the imported FastFlags configuration from TWI_STRAP?",
                "Reset FastFlags",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            SetValue("FastFlagsJson", EmptyJson);
            SetValue("FastFlagsFileName", "");

            UpdateFastFlagsStatus();

            MessageBox.Show(
                "Imported configuration cleared from TWI_STRAP.\n" +
                "This does not remove flags already written to Roblox.");
        }

        private string? FindRobloxVersion()
        {
            string versionsFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");

            if (!Directory.Exists(versionsFolder))
                return null;

            return Directory.GetDirectories(versionsFolder)
                .Where(path => File.Exists(
                    Path.Combine(path, "RobloxPlayerBeta.exe")))
                .OrderByDescending(Directory.GetLastWriteTime)
                .FirstOrDefault();
        }

        private void ApplyFastFlags_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ApplyFastFlagsToRoblox(
                    GetBool("Safe Settings", true));

                MessageBox.Show(
                    "FastFlags were written to Roblox.\n\n" +
                    "Roblox may ignore flags unsupported by its current version.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Apply error:\n" + ex.Message);
            }
        }

        private void ApplyFastFlagsToRoblox(bool makeBackup)
        {
            var importedFlags = ReadFastFlags();

            string? version = FindRobloxVersion();

            if (version == null)
                throw new Exception("Roblox Player installation was not found.");

            string clientSettings = Path.Combine(version, "ClientSettings");
            Directory.CreateDirectory(clientSettings);

            string configPath = Path.Combine(
                clientSettings, "ClientAppSettings.json");

            string backupFolder = Path.Combine(
                BackupsFolder,
                Path.GetFileName(version));

            Directory.CreateDirectory(backupFolder);

            string backupPath = Path.Combine(
                backupFolder, "ClientAppSettings.json");

            string createdMarker = Path.Combine(
                backupFolder, "created_by_twi_strap.txt");

            // Back up the original file only once.
            if (makeBackup && !File.Exists(backupPath) &&
                !File.Exists(createdMarker))
            {
                if (File.Exists(configPath))
                {
                    File.Copy(configPath, backupPath, false);
                }
                else
                {
                    File.WriteAllText(createdMarker, "Created by TWI_STRAP");
                }
            }

            // Merge imported flags with existing settings.
            var mergedFlags = new Dictionary<string, JsonElement>();

            if (File.Exists(configPath))
            {
                using var existingDocument =
                    JsonDocument.Parse(File.ReadAllText(configPath));

                if (existingDocument.RootElement.ValueKind != JsonValueKind.Object)
                    throw new Exception(
                        "Existing Roblox settings file is not a JSON object.");

                foreach (var property in existingDocument.RootElement.EnumerateObject())
                {
                    mergedFlags[property.Name] = property.Value.Clone();
                }
            }

            foreach (var flag in importedFlags)
            {
                mergedFlags[flag.Key] = flag.Value;
            }

            File.WriteAllText(
                configPath,
                JsonSerializer.Serialize(
                    mergedFlags,
                    new JsonSerializerOptions { WriteIndented = true }));
        }

        private void RestoreRobloxConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string? version = FindRobloxVersion();

                if (version == null)
                    throw new Exception("Roblox Player was not found.");

                string backupFolder = Path.Combine(
                    BackupsFolder,
                    Path.GetFileName(version));

                string backupPath = Path.Combine(
                    backupFolder, "ClientAppSettings.json");

                string createdMarker = Path.Combine(
                    backupFolder, "created_by_twi_strap.txt");

                string configPath = Path.Combine(
                    version, "ClientSettings", "ClientAppSettings.json");

                if (File.Exists(backupPath))
                {
                    File.Copy(backupPath, configPath, true);
                }
                else if (File.Exists(createdMarker))
                {
                    if (File.Exists(configPath))
                        File.Delete(configPath);
                }
                else
                {
                    throw new Exception(
                        "No TWI_STRAP backup was found for this Roblox version.");
                }

                MessageBox.Show(
                    "Roblox configuration backup restored.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore error:\n" + ex.Message);
            }
        }

        // MODS

        private string ModEnabledPath(string modName)
        {
            return Path.Combine(ModsFolder, modName + ".enabled");
        }

        private string[] GetInstalledMods()
        {
            Directory.CreateDirectory(ModsFolder);

            return Directory.GetDirectories(ModsFolder)
                .Where(path =>
                    !Path.GetFileName(path).StartsWith("_"))
                .OrderBy(path => Path.GetFileName(path))
                .ToArray();
        }

        private void RefreshMods(StackPanel root)
        {
            root.Children.Clear();

            var header = MakeCard();
            var headerPanel = new StackPanel();

            headerPanel.Children.Add(new TextBlock
            {
                Text = "MOD MANAGER",
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });

            headerPanel.Children.Add(new TextBlock
            {
                Text = "Import and organize your mod packages.",
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 6, 0, 14)
            });

            var buttons = new WrapPanel();

            buttons.Children.Add(MakeButton(
                "IMPORT ZIP",
                (_, _) => ImportMod(root)));

            buttons.Children.Add(MakeButton(
                "OPEN MODS FOLDER",
                (_, _) =>
                {
                    Directory.CreateDirectory(ModsFolder);

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = ModsFolder,
                        UseShellExecute = true
                    });
                }));

            headerPanel.Children.Add(buttons);

            modsStatus = new TextBlock
            {
                Text = "Supported package files: images, audio and fonts.",
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            };

            headerPanel.Children.Add(modsStatus);

            header.Child = headerPanel;
            root.Children.Add(header);

            var mods = GetInstalledMods();

            if (mods.Length == 0)
            {
                var empty = MakeCard();

                empty.Child = new TextBlock
                {
                    Text = "NO MODS INSTALLED\n\nImport a ZIP package to get started.",
                    Foreground = Brushes.Gray,
                    FontSize = 14,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(15)
                };

                root.Children.Add(empty);
                return;
            }

            foreach (string folder in mods)
            {
                string modName = Path.GetFileName(folder);
                bool enabled = File.Exists(ModEnabledPath(modName));

                var card = MakeCard();
                var grid = new Grid();

                grid.ColumnDefinitions.Add(new ColumnDefinition());
                grid.ColumnDefinitions.Add(
                    new ColumnDefinition { Width = GridLength.Auto });

                var info = new StackPanel();

                info.Children.Add(new TextBlock
                {
                    Text = modName,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    FontSize = 15
                });

                info.Children.Add(new TextBlock
                {
                    Text = enabled ? "ENABLED" : "DISABLED",
                    Foreground = enabled
                        ? Brushes.LightGreen
                        : Brushes.Gray,
                    FontSize = 11,
                    Margin = new Thickness(0, 5, 0, 0)
                });

                var actions = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center
                };

                actions.Children.Add(MakeButton(
                    enabled ? "DISABLE" : "ENABLE",
                    (_, _) =>
                    {
                        string marker = ModEnabledPath(modName);

                        if (File.Exists(marker))
                            File.Delete(marker);
                        else
                            File.WriteAllText(marker, "enabled");

                        RefreshMods(root);
                    }));

                actions.Children.Add(MakeButton(
                    "DELETE",
                    (_, _) =>
                    {
                        var answer = MessageBox.Show(
                            "Delete mod package " + modName + "?",
                            "Delete Mod",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (answer != MessageBoxResult.Yes)
                            return;

                        try
                        {
                            Directory.Delete(folder, true);

                            string marker = ModEnabledPath(modName);

                            if (File.Exists(marker))
                                File.Delete(marker);

                            RefreshMods(root);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Could not delete mod:\n" + ex.Message);
                        }
                    }));

                Grid.SetColumn(actions, 1);

                grid.Children.Add(info);
                grid.Children.Add(actions);

                card.Child = grid;
                root.Children.Add(card);
            }
        }

        private void ImportMod(StackPanel root)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Import TWI_STRAP Mod",
                Filter = "ZIP mod packages (*.zip)|*.zip",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return;

            string modName = SafeFileName(
                Path.GetFileNameWithoutExtension(dialog.FileName));

            if (string.IsNullOrWhiteSpace(modName))
            {
                MessageBox.Show("Invalid mod name.");
                return;
            }

            string destination = Path.Combine(ModsFolder, modName);

            if (Directory.Exists(destination))
            {
                MessageBox.Show(
                    "A mod with this name is already installed.");
                return;
            }

            string temporary = Path.Combine(
                ModsFolder, "_import_" + Guid.NewGuid().ToString("N"));

            try
            {
                Directory.CreateDirectory(temporary);

                int extractedFiles = 0;
                long totalBytes = 0;

                using (var archive = ZipFile.OpenRead(dialog.FileName))
                {
                    if (archive.Entries.Count > 2000)
                        throw new Exception("ZIP contains too many entries.");

                    foreach (var entry in archive.Entries)
                    {
                        if (string.IsNullOrEmpty(entry.Name))
                            continue;

                        string extension =
                            Path.GetExtension(entry.Name).ToLowerInvariant();

                        if (!AllowedModExtensions.Contains(extension))
                            continue;

                        totalBytes += entry.Length;

                        if (totalBytes > 250L * 1024 * 1024)
                            throw new Exception(
                                "Mod package is larger than 250 MB.");

                        string target = Path.GetFullPath(
                            Path.Combine(temporary, entry.FullName));

                        string rootPath = Path.GetFullPath(temporary)
                            + Path.DirectorySeparatorChar;

                        if (!target.StartsWith(
                            rootPath,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            throw new Exception(
                                "The ZIP contains an unsafe file path.");
                        }

                        Directory.CreateDirectory(
                            Path.GetDirectoryName(target)!);

                        entry.ExtractToFile(target, false);
                        extractedFiles++;
                    }
                }

                if (extractedFiles == 0)
                {
                    throw new Exception(
                        "No supported image, audio or font files were found.");
                }

                Directory.Move(temporary, destination);

                MessageBox.Show(
                    "Mod package imported!\n\n" +
                    modName +
                    "\nFiles: " + extractedFiles +
                    "\n\nThe package is stored in TWI_STRAP. " +
                    "It is not automatically installed into Roblox.");

                RefreshMods(root);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mod import error:\n" + ex.Message);

                if (Directory.Exists(temporary))
                {
                    try
                    {
                        Directory.Delete(temporary, true);
                    }
                    catch { }
                }
            }
        }

        private void Mods_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Mods",
                "TWI_STRAP SIGMA • MOD MANAGER");

            RefreshMods(root);
        }

        // PROFILES

        private void Profiles_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Profiles",
                "Save and load your TWI_STRAP configurations.");

            var card = MakeCard();
            var layout = new StackPanel();

            var nameInput = new TextBox
            {
                Text = "My Profile",
                Background = Brushes.Black,
                Foreground = Brushes.White,
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 12)
            };

            layout.Children.Add(new TextBlock
            {
                Text = "PROFILE NAME",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 8)
            });

            layout.Children.Add(nameInput);

            layout.Children.Add(MakeButton(
                "SAVE PROFILE",
                (_, _) =>
                {
                    try
                    {
                        string name = SafeFileName(nameInput.Text);

                        if (string.IsNullOrWhiteSpace(name))
                            throw new Exception("Enter a profile name.");

                        Directory.CreateDirectory(ProfilesFolder);

                        File.WriteAllText(
                            Path.Combine(ProfilesFolder, name + ".json"),
                            JsonSerializer.Serialize(
                                settings,
                                new JsonSerializerOptions { WriteIndented = true }));

                        MessageBox.Show("Profile saved successfully.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }));

            layout.Children.Add(MakeButton(
                "LOAD PROFILE",
                (_, _) =>
                {
                    var dialog = new OpenFileDialog
                    {
                        Title = "Load TWI_STRAP Profile",
                        Filter = "Profile JSON (*.json)|*.json",
                        InitialDirectory = ProfilesFolder
                    };

                    if (dialog.ShowDialog() != true)
                        return;

                    try
                    {
                        settings =
                            JsonSerializer.Deserialize<Dictionary<string, string>>(
                                File.ReadAllText(dialog.FileName)) ?? new();

                        SaveSettings();

                        MessageBox.Show(
                            "Profile loaded successfully.\n" +
                            "Some settings may require reopening their page.");

                        ShowHome();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Profile error:\n" + ex.Message);
                    }
                }));

            layout.Children.Add(MakeButton(
                "OPEN PROFILES FOLDER",
                (_, _) =>
                {
                    Directory.CreateDirectory(ProfilesFolder);

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = ProfilesFolder,
                        UseShellExecute = true
                    });
                }));

            card.Child = layout;
            root.Children.Add(card);
        }

        private string SafeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name.Trim();
        }

        // APPLICATION SETTINGS

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Settings",
                "TWI_STRAP SIGMA application settings.");

            AddToggle(root,
                "Auto Apply FastFlags",
                "Apply your imported FastFlags before Roblox starts.",
                true);

            AddToggle(root,
                "Safe Settings",
                "Create a backup before changing Roblox configuration.",
                true);

            AddToggle(root,
                "Auto Save",
                "Save TWI_STRAP settings automatically.",
                true);

            var card = MakeCard();
            var layout = new StackPanel();

            layout.Children.Add(new TextBlock
            {
                Text = "BLACK & WHITE THEME",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            });

            layout.Children.Add(new TextBlock
            {
                Text = "TWI_STRAP SIGMA • v1.1",
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 8, 0, 15)
            });

            layout.Children.Add(new TextBlock
            {
                Text = "Mods are stored and managed by TWI_STRAP. " +
                       "This version does not inject files into Roblox.",
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 12)
            });

            layout.Children.Add(MakeButton(
                "OPEN APP DATA FOLDER",
                (_, _) =>
                {
                    Directory.CreateDirectory(appFolder);

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = appFolder,
                        UseShellExecute = true
                    });
                }));

            card.Child = layout;
            root.Children.Add(card);
        }
    }
}
