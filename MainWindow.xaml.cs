using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace AuraDesktop
{
    public partial class MainWindow : Window
    {
        readonly AuraConfig cfg = AuraConfig.Load();
        readonly Dictionary<string, WidgetWindow> wins = new Dictionary<string, WidgetWindow>();
        bool loading;

        public MainWindow()
        {
            InitializeComponent();
            foreach (var w in cfg.Widgets) Spawn(w);
            Refresh();
            try { using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")) AutoStart.IsChecked = k?.GetValue("AuraDesktop") != null; } catch { }
            Closing += (s, e) => { cfg.Save(); foreach (var w in wins.Values) w.Close(); };
        }

        void Spawn(WidgetConfig c)
        {
            var w = new WidgetWindow(c);
            w.Changed += () => cfg.Save();
            wins[c.Id] = w; w.Show();
            w.SetEditMode(EditBox.IsChecked == true);
        }
        void Add(string type, double fs, double wd, double ht, string text = "AURA")
        {
            var c = new WidgetConfig { Type = type, FontSize = fs, Width = wd, Height = ht, Text = text, X = 400 + wins.Count * 30, Y = 300 + wins.Count * 30 };
            cfg.Widgets.Add(c); Spawn(c); cfg.Save(); Refresh(); List.SelectedItem = c;
        }
        void AddClock(object s, RoutedEventArgs e) => Add("Clock", 56, 300, 150);
        void AddPerf(object s, RoutedEventArgs e) => Add("Perf", 32, 280, 120);
        void AddText(object s, RoutedEventArgs e) => Add("Text", 40, 240, 110);

        void DeleteSel(object s, RoutedEventArgs e)
        {
            if (!(List.SelectedItem is WidgetConfig c)) return;
            wins[c.Id].Close(); wins.Remove(c.Id); cfg.Widgets.Remove(c); cfg.Save(); Refresh();
        }
        void Refresh() { List.ItemsSource = null; List.ItemsSource = cfg.Widgets; }

        void EditChanged(object s, RoutedEventArgs e) { foreach (var w in wins.Values) w.SetEditMode(EditBox.IsChecked == true); }
        void HideChanged(object s, RoutedEventArgs e)
        {
            foreach (var c in cfg.Widgets) { c.Visible = HideAll.IsChecked != true; wins[c.Id].Apply(); }
            cfg.Save();
        }
        void AutoStartChanged(object s, RoutedEventArgs e)
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (AutoStart.IsChecked == true) k.SetValue("AuraDesktop", "\"" + Environment.ProcessPath + "\"");
                    else k.DeleteValue("AuraDesktop", false);
                }
            }
            catch (Exception ex) { MessageBox.Show("Impossible de modifier le démarrage Windows : " + ex.Message); }
        }

        void SelectionChanged1(object s, SelectionChangedEventArgs e)
        {
            var c = List.SelectedItem as WidgetConfig; Props.IsEnabled = c != null; if (c == null) return;
            loading = true;
            SOpacity.Value = c.Opacity; SRadius.Value = c.Radius; SFont.Value = c.FontSize;
            TColor.Text = c.Color; TBack.Text = c.Background; TText.Text = c.Text;
            loading = false;
        }
        void PropChanged(object s, RoutedEventArgs e)
        {
            if (loading || !(List.SelectedItem is WidgetConfig c)) return;
            c.Opacity = SOpacity.Value; c.Radius = SRadius.Value; c.FontSize = SFont.Value;
            c.Color = TColor.Text; c.Background = TBack.Text; c.Text = TText.Text;
            wins[c.Id].Apply(); cfg.Save();
        }
    }
}
