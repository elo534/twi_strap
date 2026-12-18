using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace TwiStrap
{
    public class FastFlagItem
    {
        public string Tag { get; set; } = "Custom";
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<FastFlagItem> Flags { get; set; } = new ObservableCollection<FastFlagItem>();
        private readonly string localConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GraphicsSettings.json");

        public MainWindow()
        {
            InitializeComponent();
            FlagsGrid.ItemsSource = Flags;
            LoadInitialFlags();
        }

        private void LoadInitialFlags()
        {
            if (File.Exists(localConfigPath))
            {
                try
                {
                    string json = File.ReadAllText(localConfigPath);
                    ImportFromJsonString(json, clearExisting: true);
                    return;
                }
                catch
                {
                }
            }
            LoadTwistedPreset();
        }

        private void LoadTwistedPreset()
        {
            Flags.Clear();
            AddOrUpdateFlag("DFIntTaskSchedulerTargetFps", "9999", "Performance");
            AddOrUpdateFlag("DFFlagDebugPauseVoxelizer", "True", "Graphics");
            AddOrUpdateFlag("FIntFRMMaxGrassDistance", "0", "Graphics");
            AddOrUpdateFlag("FIntFRMMinGrassDistance", "0", "Graphics");
            AddOrUpdateFlag("DFFlagTextureQualityOverrideEnabled", "True", "Graphics");
            AddOrUpdateFlag("DFIntTextureQualityOverride", "0", "Graphics");
            AddOrUpdateFlag("FFlagDebugGraphicsPreferD3D11", "True", "Fix");
            AddOrUpdateFlag("FFlagHandleAltEnterFullscreenManually", "True", "Fix");
            UpdateFlagCounter();
        }

        private void AddOrUpdateFlag(string name, string value, string tag = "Custom")
        {
            var existing = Flags.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.Value = value;
                FlagsGrid.Items.Refresh();
            }
            else
            {
                Flags.Add(new FastFlagItem { Tag = tag, Name = name, Value = value });
            }
            UpdateFlagCounter();
        }

        private void UpdateFlagCounter()
        {
            if (FlagCountText != null)
            {
                FlagCountText.Text = $"Flags added: {Flags.Count}";
            }
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (PageStart == null) return;

            PageStart.Visibility = Visibility.Collapsed;
            PageFastFlagSettings.Visibility = Visibility.Collapsed;
            PageFastFlagEditor.Visibility = Visibility.Collapsed;
            PageMods.Visibility = Visibility.Collapsed;
            PageOther.Visibility = Visibility.Collapsed;

            if (sender == NavStart) PageStart.Visibility = Visibility.Visible;
            else if (sender == NavFastFlagSettings) PageFastFlagSettings.Visibility = Visibility.Visible;
            else if (sender == NavFastFlagEditor) PageFastFlagEditor.Visibility = Visibility.Visible;
            else if (sender == NavMods) PageMods.Visibility = Visibility.Visible;
            else PageOther.Visibility = Visibility.Visible;
        }

        private void GoToSettings_Click(object sender, RoutedEventArgs e)
        {
            NavFastFlagSettings.IsChecked = true;
        }

        private void LaunchRoblox_Click(object sender, RoutedEventArgs e)
        {
            ApplyFlagsToRobloxFolder();
            LaunchRobloxExecutable("RobloxPlayerBeta.exe");
        }

        private void LaunchStudio_Click(object sender, RoutedEventArgs e)
        {
            LaunchRobloxExecutable("RobloxStudioBeta.exe");
        }

        private void LaunchRobloxExecutable(string exeName)
        {
            try
            {
                string versionsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "Versions");
                if (Directory.Exists(versionsDir))
                {
                    var exeFile = Directory.GetFiles(versionsDir, exeName, SearchOption.AllDirectories)
                                           .OrderByDescending(File.GetLastWriteTime)
                                           .FirstOrDefault();
                    if (exeFile != null)
                    {
                        Process.Start(new ProcessStartInfo(exeFile) { UseShellExecute = true });
                        StatusText.Text = $"Uruchomiono {exeName}";
                        return;
                    }
                }
                MessageBox.Show($"Nie znaleziono {exeName} w folderze Roblox\Versions. Zainstaluj Robloxa.", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd uruchamiania: {ex.Message}", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveToRoblox_Click(object sender, RoutedEventArgs e)
        {
            ApplyFlagsToRobloxFolder();
            MessageBox.Show("Pomyślnie zapisano FastFlagi do folderu Robloxa!", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ApplyFlagsToRobloxFolder()
        {
            try
            {
                string json = BuildJsonFromFlags();
                File.WriteAllText(localConfigPath, json);

                if (ChkAllowFlags.IsChecked != true) return;

                string versionsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "Versions");
                if (Directory.Exists(versionsDir))
                {
                    foreach (var dir in Directory.GetDirectories(versionsDir))
                    {
                        if (File.Exists(Path.Combine(dir, "RobloxPlayerBeta.exe")))
                        {
                            string clientSettingsDir = Path.Combine(dir, "ClientSettings");
                            Directory.CreateDirectory(clientSettingsDir);
                            File.WriteAllText(Path.Combine(clientSettingsDir, "ClientAppSettings.json"), json);
                        }
                    }
                }
                StatusText.Text = "Zapisano ustawienia ✔";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Błąd zapisu!";
                MessageBox.Show($"Nie udało się zapisać flag: {ex.Message}", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SyncQuickSettingsToFlags(object sender, RoutedEventArgs e)
        {
            if (Flags == null || ChkUncapFps == null) return;

            AddOrUpdateFlag("DFIntTaskSchedulerTargetFps", ChkUncapFps.IsChecked == true ? "9999" : "60", "Performance");
            AddOrUpdateFlag("DFFlagDebugPauseVoxelizer", (ChkPauseVoxelizer.IsChecked == true).ToString(), "Graphics");
            AddOrUpdateFlag("FIntFRMMaxGrassDistance", ChkDisableGrass.IsChecked == true ? "0" : "100", "Graphics");
            AddOrUpdateFlag("FFlagDebugSkyGray", (ChkGraySky.IsChecked == true).ToString(), "Graphics");
        }

        private void ApplyFpsLimit_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtFpsLimit.Text, out int fps) && fps > 0)
            {
                AddOrUpdateFlag("DFIntTaskSchedulerTargetFps", fps.ToString(), "Performance");
                StatusText.Text = $"Limit FPS: {fps}";
            }
        }

        private void CmbRenderMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbRenderMode == null || Flags == null) return;
            AddOrUpdateFlag("FFlagDebugGraphicsPreferD3D11", (CmbRenderMode.SelectedIndex == 0).ToString(), "Fix");
            AddOrUpdateFlag("FFlagDebugGraphicsPreferVulkan", (CmbRenderMode.SelectedIndex == 1).ToString(), "Fix");
            AddOrUpdateFlag("FFlagDebugGraphicsPreferOpenGL", (CmbRenderMode.SelectedIndex == 2).ToString(), "Fix");
        }

        private void AddFlag_Click(object sender, RoutedEventArgs e)
        {
            Flags.Add(new FastFlagItem { Tag = "Custom", Name = "FFlagNowaFlaga", Value = "True" });
            UpdateFlagCounter();
        }

        private void DeleteSelectedFlag_Click(object sender, RoutedEventArgs e)
        {
            var selected = FlagsGrid.SelectedItems.Cast<FastFlagItem>().ToList();
            foreach (var item in selected)
            {
                Flags.Remove(item);
            }
            UpdateFlagCounter();
        }

        private void ClearAllFlags_Click(object sender, RoutedEventArgs e)
        {
            Flags.Clear();
            UpdateFlagCounter();
        }

        private void LoadTwistedPreset_Click(object sender, RoutedEventArgs e)
        {
            LoadTwistedPreset();
            StatusText.Text = "Wczytano preset Twisted";
        }

        private void ImportJsonClipboard_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = Clipboard.GetText();
                ImportFromJsonString(text, clearExisting: false);
                MessageBox.Show("Zaimportowano flagi ze schowka!", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Niepoprawny format JSON w schowku:
{ex.Message}", "Błąd importu", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ImportJsonFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*" };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    ImportFromJsonString(File.ReadAllText(dlg.FileName), clearExisting: false);
                    MessageBox.Show("Zaimportowano flagi z pliku!", "twi_strap", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd odczytu pliku JSON:
{ex.Message}", "Błąd importu", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void ImportFromJsonString(string json, bool clearExisting)
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            if (dict == null) return;

            if (clearExisting) Flags.Clear();
            foreach (var kv in dict)
            {
                AddOrUpdateFlag(kv.Key, kv.Value.ToString(), "Imported");
            }
        }

        private string BuildJsonFromFlags()
        {
            var dict = new Dictionary<string, object>();
            foreach (var f in Flags)
            {
                if (string.IsNullOrWhiteSpace(f.Name)) continue;
                if (bool.TryParse(f.Value, out bool bVal)) dict[f.Name] = bVal;
                else if (int.TryParse(f.Value, out int iVal)) dict[f.Name] = iVal;
                else dict[f.Name] = f.Value;
            }
            return JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
        }

        private void ExportJsonFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Pliki JSON (*.json)|*.json", FileName = "twi_strap_flags.json" };
            if (dlg.ShowDialog() == true)
            {
                File.WriteAllText(dlg.FileName, BuildJsonFromFlags());
                StatusText.Text = "Wyeksportowano JSON";
            }
        }

        private void CopyJsonClipboard_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(BuildJsonFromFlags());
            StatusText.Text = "Skopiowano JSON do schowka";
        }

        private void OpenAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("twi_strap v1.5.0
Dedykowany bootstrapper z obsługą FastFlagów dla gry Twisted.", "About twi_strap", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenDiscord_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://discord.com") { UseShellExecute = true });
        }

        private void OpenWiki_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com") { UseShellExecute = true });
        }
    }
}
