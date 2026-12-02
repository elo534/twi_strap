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
        private readonly string settingsPath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "TwiStrapSigma",
                "settings.json");

        private Dictionary<string, string> settings = new();

        public MainWindow()
        {
            InitializeComponent();
            LoadSettings();
            ShowHome();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsPath))
                {
                    settings =
                        JsonSerializer.Deserialize<Dictionary<string, string>>(
                            File.ReadAllText(settingsPath)) ?? new();
                }
            }
            catch
            {
                settings = new();
            }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(settingsPath)!);

                File.WriteAllText(
                    settingsPath,
                    JsonSerializer.Serialize(settings,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save settings: " + ex.Message);
            }
        }

        private void SetValue(string key, string value)
        {
            settings[key] = value;
            SaveSettings();
        }

        private string GetValue(string key, string fallback)
        {
            return settings.TryGetValue(key, out string? value)
                ? value : fallback;
        }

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
                Margin = new Thickness(0, 0, 0, 22)
            });

            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = root
            };

            PageContent.Children.Add(scroll);
            return root;
        }

        private void AddToggle(
            StackPanel parent,
            string name,
            string description)
        {
            var card = new Border
            {
                Background = new SolidColorBrush(
                    Color.FromRgb(24, 24, 24)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 9)
            };

            var row = new Grid();
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = GridLength.Auto });

            var text = new StackPanel();

            text.Children.Add(new TextBlock
            {
                Text = name,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            });

            text.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 11,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 10, 0)
            });

            var check = new CheckBox
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsChecked = GetValue(name, "false") == "true",
                Foreground = Brushes.White,
                Margin = new Thickness(15, 0, 0, 0)
            };

            check.Checked += (_, _) => SetValue(name, "true");
            check.Unchecked += (_, _) => SetValue(name, "false");

            Grid.SetColumn(text, 0);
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
            var card = new Border
            {
                Background = new SolidColorBrush(
                    Color.FromRgb(24, 24, 24)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 9)
            };

            var row = new Grid();
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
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
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 10, 0)
            });

            var combo = new ComboBox
            {
                ItemsSource = options,
                SelectedItem = GetValue(name, defaultValue),
                VerticalAlignment = VerticalAlignment.Center,
                Background = Brushes.Black,
                Foreground = Brushes.Black,
                Padding = new Thickness(5)
            };

            combo.SelectionChanged += (_, _) =>
            {
                if (combo.SelectedItem is string value)
                    SetValue(name, value);
            };

            Grid.SetColumn(text, 0);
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
            var card = new Border
            {
                Background = new SolidColorBrush(
                    Color.FromRgb(24, 24, 24)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 9)
            };

            var row = new Grid();
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(100) });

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

            Grid.SetColumn(text, 0);
            Grid.SetColumn(input, 1);

            row.Children.Add(text);
            row.Children.Add(input);
            card.Child = row;
            parent.Children.Add(card);
        }

        private void ShowHome()
        {
            var root = NewPage(
                "Welcome to TWI_STRAP SIGMA",
                "Your custom Roblox launcher.");

            var hero = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(28, 28, 28)),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(25),
                Margin = new Thickness(0, 0, 0, 15)
            };

            var content = new StackPanel();

            content.Children.Add(new TextBlock
            {
                Text = "TWI_STRAP SIGMA",
                FontSize = 28,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });

            content.Children.Add(new TextBlock
            {
                Text = "A new way to customize your Roblox experience.",
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 8, 0, 18)
            });

            var launch = new Button
            {
                Content = "LAUNCH ROBLOX",
                Padding = new Thickness(20, 12, 20, 12),
                Background = Brushes.White,
                Foreground = Brushes.Black,
                BorderThickness = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            launch.Click += Launch_Click;
            content.Children.Add(launch);
            hero.Child = content;
            root.Children.Add(hero);

            root.Children.Add(new TextBlock
            {
                Text = "Choose a section from the sidebar to configure your launcher.",
                Foreground = Brushes.LightGray,
                FontSize = 14,
                Margin = new Thickness(5, 10, 0, 0)
            });
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private void Launch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "roblox://",
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("Could not open Roblox. Check if Roblox is installed.");
            }
        }

        private void Graphics_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Graphics Settings",
                "Customize visual settings. Changes are saved locally.");

            AddToggle(root, "Force LOD on Meshes",
                "Forces level of detail on meshes.");

            AddToggle(root, "Lighting Attenuation",
                "Enables new lighting attenuation.");

            AddToggle(root, "Enable GPU Light Culling",
                "GPU light culling option.");

            AddChoice(root, "Frame Buffer",
                "Choose the frame buffer setting.",
                new[] { "0", "1", "2", "3", "4 (Recommended)" },
                "4 (Recommended)");

            AddToggle(root, "High Quality Textures",
                "Enables high quality textures.");

            AddChoice(root, "Texture Quality",
                "Texture quality level.",
                new[] { "1", "2", "3 (High)" }, "3 (High)");

            AddToggle(root, "Lower Quality Textures",
                "Uses lower quality textures.");

            AddToggle(root, "No Avatar Textures",
                "Disables avatar texture compositor.");

            AddToggle(root, "ShadowMap Bias",
                "Enables custom shadow map bias.");

            AddNumber(root, "ShadowMap Bias Value",
                "Shadow map bias value.", "75");

            AddToggle(root, "Humanoid Outline",
                "Draws outlines around humanoids.");

            AddToggle(root, "Draw BVH Nodes",
                "Debug visualization of body parts.");

            AddToggle(root, "No Animations",
                "Animation-related experimental option.");

            AddChoice(root, "Anti-Aliasing Quality (MSAA)",
                "Higher values may improve edge quality.",
                new[] { "0x (Default)", "2x", "4x", "8x" },
                "0x (Default)");

            AddToggle(root, "Pause Voxelizer",
                "Disables baked shadow updates.");

            AddToggle(root, "Gray Sky",
                "Requests a solid gray sky where supported.");

            AddToggle(root, "Disable Grass",
                "Disables default Roblox grass.");

            AddToggle(root, "Mesh Details",
                "Experimental mesh quality option.");

            AddToggle(root, "Preserve Rendering Quality With Display Scaling",
                "Preserves rendering quality with Windows display scaling.");

            AddChoice(root, "Rendering Mode",
                "Choose the rendering API.",
                new[] { "Direct3D11 (Default)", "Vulkan", "OpenGL" },
                "Direct3D11 (Default)");

            AddToggle(root, "Override Graphics Quality Level",
                "Enables a custom graphics quality level.");

            AddChoice(root, "Graphics Quality Level",
                "Select a graphics quality level.",
                Enumerable.Range(1, 10).Select(x => x.ToString()).ToArray(),
                "10");

            AddToggle(root, "Lighting Technologies",
                "Enables a custom lighting technology.");

            AddChoice(root, "Lighting Technology",
                "Choose a lighting technology.",
                new[] { "Voxel", "ShadowMap", "Future" }, "Voxel");

            AddToggle(root, "Threads",
                "Enables a custom task scheduler thread count.");

            AddNumber(root, "Thread Count",
                "0 means default.", "0");

            AddToggle(root, "Avatar Chat Visualization",
                "Displays avatar chat visualization.");

            AddToggle(root, "HyperThreading",
                "Experimental rendering thread option.");

            AddToggle(root, "Smoother Terrain",
                "Enables smoother terrain rendering.");

            AddToggle(root, "Low Quality Terrain Textures",
                "Uses lower terrain texture quality.");

            AddChoice(root, "Terrain Texture Quality",
                "Choose terrain texture quality.",
                new[] { "4 (Low)", "16", "32", "64" }, "4 (Low)");

            AddToggle(root, "Disable Shadows",
                "Disables in-game shadows.");

            AddToggle(root, "Low Graphics - High Render Distance",
                "Experimental low graphics configuration.");

            AddToggle(root, "Disable Wind",
                "Disables wind rendering.");

            AddToggle(root, "Limits Light Updates",
                "Limits local light updates.");

            AddToggle(root, "Disables Fade In/Out Animation",
                "Disables light update fade animations.");

            AddToggle(root, "Makes Avatars Shiny",
                "Experimental avatar rendering option.");

            AddToggle(root, "Disable PostFX",
                "Disables post-processing effects.");
        }

        private void FastFlags_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "FastFlags",
                "FastFlags configuration manager.");

            root.Children.Add(new TextBlock
            {
                Text = "FastFlags editor is the next module.",
                Foreground = Brushes.LightGray,
                FontSize = 14
            });
        }

        private void Mods_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Mods",
                "Manage custom launcher modifications.");

            root.Children.Add(new TextBlock
            {
                Text = "Mod management will be added next.",
                Foreground = Brushes.LightGray
            });
        }

        private void Profiles_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Profiles",
                "Your settings are currently saved locally.");

            root.Children.Add(new TextBlock
            {
                Text = "Settings file: " + settingsPath,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            });
        }

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            var root = NewPage(
                "Settings",
                "TWI_STRAP SIGMA application settings.");

            root.Children.Add(new TextBlock
            {
                Text = "Black and white theme enabled.",
                Foreground = Brushes.LightGray
            });
        }
    }
}
