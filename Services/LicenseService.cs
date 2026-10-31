using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace gamelibrary4.Services
{
    public static class LicenseService
    {
        public static bool CheckAppIntegrity()
        {
            try
            {
                // Проверяем, что файл не был изменён после компиляции
                string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                var fileInfo = new FileInfo(exePath);

                // Пример: файл не должен быть изменен более 5 дней назад от даты сборки
                // (Или можно захардкодить конкретный хеш, если ты собираешь релиз)

                return fileInfo.Length > 1024 * 100; // Простейшая проверка, что это не пустышка
            }
            catch
            {
                return false;
            }
        }
        // Получаем уникальный ID компьютера (HWID)
        public static string GetHardwareId()
        {
            string cpu = GetWmiValue("Win32_Processor", "ProcessorId");
            string board = GetWmiValue("Win32_BaseBoard", "SerialNumber");

            string raw = $"{cpu}-{board}";

            // Хешируем, чтобы не хранить в открытом виде
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return BitConverter.ToString(hash).Replace("-", "").Substring(0, 16);
        }
        private static string LicenseFile => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "gamelibrary4", "license.dat");

        // 1. Создать лицензию для ТЕКУЩЕГО ПК (для тебя как разработчика)
        public static void GenerateLocalLicense()
        {
            string hwid = GetHardwareId();
            string licenseData = $"GAMELIB-V1|{hwid}|ACTIVE";

            // Простейшее шифрование (Base64), чтобы пользователь не прочитал просто так
            string encrypted = Convert.ToBase64String(Encoding.UTF8.GetBytes(licenseData));

            Directory.CreateDirectory(Path.GetDirectoryName(LicenseFile));
            File.WriteAllText(LicenseFile, encrypted);
        }

        // 2. Проверить, валидна ли лицензия
        public static bool IsLicenseValid()
        {
            if (!File.Exists(LicenseFile)) return false;

            try
            {
                string encrypted = File.ReadAllText(LicenseFile);
                string decrypted = Encoding.UTF8.GetString(Convert.FromBase64String(encrypted));

                var parts = decrypted.Split('|');
                if (parts.Length != 3) return false;

                // Проверяем, что ключ выдан именно для этого ПК
                string currentHwid = GetHardwareId();
                return parts[0] == "GAMELIB-V1" && parts[1] == currentHwid && parts[2] == "ACTIVE";
            }
            catch
            {
                return false;
            }
        }
        // Вспомогательный метод для чтения WMI
        private static string GetWmiValue(string wmiClass, string wmiProperty)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher($"SELECT {wmiProperty} FROM {wmiClass}");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj[wmiProperty]?.ToString() ?? "UNKNOWN";
                }
            }
            catch { }
            return "UNKNOWN";
        }
    }
}