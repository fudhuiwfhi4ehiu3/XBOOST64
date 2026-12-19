using System.Runtime.InteropServices;

namespace XBoost64;

internal sealed record SystemInfo(string WindowsArchitecture, string ProcessArchitecture,
    string CpuArchitecture, bool SupportsX64, string SupportExplanation)
{
    public static SystemInfo Read()
    {
        string osArch = Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit";
        string processArch = Environment.Is64BitProcess ? "64-bit" : "32-bit";
        string cpu = Native.GetNativeArchitecture();
        bool x64 = cpu.Equals("x64", StringComparison.OrdinalIgnoreCase) ||
                   cpu.Equals("ARM64", StringComparison.OrdinalIgnoreCase);
        string explanation = x64
            ? "Процессор поддерживает 64-битную архитектуру."
            : "По данным Windows, поддержка x64 не подтверждена.";
        return new(osArch, processArch, cpu, x64, explanation);
    }

    private static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public UIntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort wProcessorLevel;
            public ushort wProcessorRevision;
        }

        [DllImport("kernel32.dll")]
        private static extern void GetNativeSystemInfo(out SYSTEM_INFO info);

        public static string GetNativeArchitecture()
        {
            try
            {
                GetNativeSystemInfo(out var info);
                return info.wProcessorArchitecture switch
                {
                    9 => "x64",
                    12 => "ARM64",
                    0 => "x86",
                    5 => "ARM",
                    6 => "Intel Itanium",
                    _ => $"Неизвестно (код {info.wProcessorArchitecture})"
                };
            }
            catch { return RuntimeInformation.OSArchitecture.ToString(); }
        }
    }
}
