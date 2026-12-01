using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AuraDesktop
{
    public partial class WidgetWindow : Window
    {
        public WidgetConfig Cfg { get; }
        public event Action Changed;
        readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        bool edit;

        public WidgetWindow(WidgetConfig cfg)
        {
            InitializeComponent();
            Cfg = cfg;
            Apply();
            timer.Tick += (s, e) => Tick();
            timer.Start();
            Tick();
            MouseLeftButtonDown += (s, e) => { if (edit) { DragMove(); Cfg.X = Left; Cfg.Y = Top; Changed?.Invoke(); } };
            MouseWheel += (s, e) => { if (edit) { double f = e.Delta > 0 ? 1.05 : 0.95; Cfg.Width = Math.Max(80, Cfg.Width * f); Cfg.Height = Math.Max(60, Cfg.Height * f); Apply(); Changed?.Invoke(); } };
            Closed += (s, e) => timer.Stop();
        }

        static Brush Parse(string hex, double opacity = 1)
        {
            try { var c = (Color)ColorConverter.ConvertFromString(hex); var b = new SolidColorBrush(c) { Opacity = opacity }; b.Freeze(); return b; }
            catch { return Brushes.White; }
        }

        public void Apply()
        {
            Left = Cfg.X; Top = Cfg.Y; Width = Cfg.Width; Height = Cfg.Height;
            Card.CornerRadius = new CornerRadius(Cfg.Radius);
            Card.Background = Parse(Cfg.Background, Cfg.Opacity);
            MainText.Foreground = Parse(Cfg.Color); SubText.Foreground = Parse(Cfg.Color);
            MainText.FontSize = Cfg.FontSize;
            Visibility = Cfg.Visible ? Visibility.Visible : Visibility.Hidden;
        }

        public void SetEditMode(bool on) { edit = on; Card.BorderThickness = new Thickness(on ? 2 : 0); }

        void Tick()
        {
            switch (Cfg.Type)
            {
                case "Clock":
                    MainText.Text = DateTime.Now.ToString("HH:mm", CultureInfo.CurrentCulture);
                    SubText.Text = DateTime.Now.ToString("dddd d MMMM", CultureInfo.CurrentCulture);
                    break;
                case "Perf":
                    var r = PerfMonitor.Ram();
                    MainText.Text = $"CPU {PerfMonitor.Cpu():0} %";
                    SubText.Text = $"RAM {r.usedGb:0.0} / {r.totalGb:0.0} Go";
                    break;
                default:
                    MainText.Text = Cfg.Text; SubText.Text = "";
                    break;
            }
        }
    }
}
