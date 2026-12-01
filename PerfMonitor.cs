using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AuraDesktop
{
    public static class PerfMonitor
    {
        static PerformanceCounter cpu;
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYSTATUSEX { public uint dwLength, dwMemoryLoad; public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual; }
        [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX s);

        public static float Cpu()
        {
            try { if (cpu == null) { cpu = new PerformanceCounter("Processor", "% Processor Time", "_Total"); cpu.NextValue(); } return cpu.NextValue(); }
            catch { return 0; }
        }
        public static (double usedGb, double totalGb, uint percent) Ram()
        {
            var m = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)) };
            GlobalMemoryStatusEx(ref m);
            double t = m.ullTotalPhys / 1073741824.0, a = m.ullAvailPhys / 1073741824.0;
            return (t - a, t, m.dwMemoryLoad);
        }
    }
}
