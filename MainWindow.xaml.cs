using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TwiStrap
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ShowPage(string title, string description)
        {
            PageContent.Children.Clear();

            var panel = new StackPanel();

            panel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 12)
            });

            panel.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 16,
                Foreground = Brushes.LightGray
            });

            PageContent.Children.Add(panel);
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
                MessageBox.Show("Nie udało się uruchomić Roblox.");
            }
        }

        private void Graphics_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Graphics", "Ustawienia grafiki dodamy w kolejnym kroku.");
        }

        private void FastFlags_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("FastFlags", "Tutaj będzie import, edycja i eksport plików JSON.");
        }

        private void Profiles_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Profiles", "Tutaj będzie zapisywanie i wczytywanie profili.");
        }

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            ShowPage("Appearance", "Tutaj będą motywy i wybór języka.");
        }
    }
}
