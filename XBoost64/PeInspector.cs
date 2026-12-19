namespace XBoost64;

internal enum ExecutableKind { X86, X64, Arm64, Unknown, Invalid }

internal static class PeInspector
{
    public static ExecutableKind GetKind(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var reader = new BinaryReader(stream);
            if (reader.ReadUInt16() != 0x5A4D) return ExecutableKind.Invalid; // MZ
            stream.Position = 0x3C;
            int peOffset = reader.ReadInt32();
            if (peOffset < 0 || peOffset > stream.Length - 6) return ExecutableKind.Invalid;
            stream.Position = peOffset;
            if (reader.ReadUInt32() != 0x00004550) return ExecutableKind.Invalid; // PE\0\0
            return reader.ReadUInt16() switch
            {
                0x014c => ExecutableKind.X86,
                0x8664 => ExecutableKind.X64,
                0xAA64 => ExecutableKind.Arm64,
                _ => ExecutableKind.Unknown
            };
        }
        catch { return ExecutableKind.Invalid; }
    }

    public static string Compatibility(string path, SystemInfo info)
    {
        var kind = GetKind(path);
        return kind switch
        {
            ExecutableKind.X86 => "32-битный EXE: обычно совместим с 32- и 64-битной Windows x86/x64.",
            ExecutableKind.X64 when info.WindowsArchitecture == "64-bit" =>
                "64-битный EXE: архитектура Windows подходит. Другие зависимости игры тоже должны быть установлены.",
            ExecutableKind.X64 => "Запуск запрещён: 64-битная программа не запускается в 32-битной Windows. Переключатель XBOOST этого не меняет.",
            ExecutableKind.Arm64 => "ARM64 EXE: совместимость зависит от версии Windows и процессора ARM64; автоматический запуск не разрешён.",
            ExecutableKind.Unknown => "Неизвестная архитектура EXE. Автоматический запуск не разрешён.",
            _ => "Файл не распознан как корректный Windows EXE."
        };
    }

    public static bool CanLaunch(string path, SystemInfo info)
    {
        var kind = GetKind(path);
        return kind == ExecutableKind.X86 ||
               (kind == ExecutableKind.X64 && info.WindowsArchitecture == "64-bit");
    }
}
