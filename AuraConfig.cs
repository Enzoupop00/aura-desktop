using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AuraDesktop
{
    public class WidgetConfig
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = "Clock";   // Clock | Perf | Text
        public string Text { get; set; } = "AURA";
        public double X { get; set; } = 300;
        public double Y { get; set; } = 300;
        public double Width { get; set; } = 280;
        public double Height { get; set; } = 140;
        public double Opacity { get; set; } = 0.85;
        public double Radius { get; set; } = 24;
        public double FontSize { get; set; } = 48;
        public string Color { get; set; } = "#F4F6FB";
        public string Background { get; set; } = "#151824";
        public bool Visible { get; set; } = true;
    }

    public class AuraConfig
    {
        public List<WidgetConfig> Widgets { get; set; } = new List<WidgetConfig>();

        static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AuraDesktop");
        static string FilePath => Path.Combine(Dir, "config.json");

        public static AuraConfig Load()
        {
            try { if (File.Exists(FilePath)) return JsonSerializer.Deserialize<AuraConfig>(File.ReadAllText(FilePath)) ?? new AuraConfig(); }
            catch { /* fichier corrompu : repartir de zéro, l'ancien est conservé en .bak */
                try { File.Copy(FilePath, FilePath + ".bak", true); } catch { } }
            return new AuraConfig();
        }

        public void Save()
        {
            Directory.CreateDirectory(Dir);
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            File.Copy(tmp, FilePath, true);
            File.Delete(tmp);
        }
    }
}
