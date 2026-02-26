using System;
using System.IO;
using Rage;

namespace GTAPatrol2026Callouts
{
    public static class Settings
    {
        private static readonly InitializationFile ini = new InitializationFile("plugins/LSPDFR/GTAPatrol2026Callouts.ini");

        // Callout Toggles Only
        public static bool EnableClownPursuit { get; private set; } = true;
        public static bool EnableTrafficStopBackupSVPD { get; private set; } = true;
        public static bool EnableTrafficStopBackupSAHP { get; private set; } = true;
        public static bool EnableTrafficStopBackupBCSO { get; private set; } = true;
        public static bool EnableTrafficStopBackupBCRP { get; private set; } = true;
        public static bool EnablePedestrianStruck { get; private set; } = true;
        public static bool EnableLargeAnimalStruck { get; private set; } = true;
        public static bool EnableSuspiciousVehicle { get; private set; } = true;
        public static bool EnableTrafficStopBackupLSPD { get; private set; } = true;
        public static bool EnableTrafficStopBackupLSSD { get; private set; } = true;

        // General Settings
        public static bool EnableCalloutNotifications { get; private set; } = true;
        public static bool EnableScannerAudio { get; private set; } = true;

        public static void LoadSettings()
        {
            try
            {
                // Create default INI if it doesn't exist
                if (!File.Exists(ini.FileName))
                {
                    CreateDefaultINI();
                    return;
                }

                // Read callout toggle settings - with fallbacks
                EnableClownPursuit = ReadBooleanWithFallback("CalloutToggles", "EnableClownPursuit", true);
                EnableTrafficStopBackupSVPD = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupSVPD", true);
                EnableTrafficStopBackupSAHP = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupSAHP", true);
                EnableTrafficStopBackupBCSO = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupBCSO", true);
                EnableTrafficStopBackupBCRP = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupBCRP", true);
                EnablePedestrianStruck = ReadBooleanWithFallback("CalloutToggles", "EnablePedestrianStruck", true);
                EnableLargeAnimalStruck = ReadBooleanWithFallback("CalloutToggles", "EnableLargeAnimalStruck", true);
                EnableSuspiciousVehicle = ReadBooleanWithFallback("CalloutToggles", "EnableSuspiciousVehicle", true);
                EnableTrafficStopBackupLSPD = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupLSPD", true);
                EnableTrafficStopBackupLSSD = ReadBooleanWithFallback("CalloutToggles", "EnableTrafficStopBackupLSSD", true);

                // Read general settings
                EnableCalloutNotifications = ReadBooleanWithFallback("GeneralSettings", "EnableCalloutNotifications", true);
                EnableScannerAudio = ReadBooleanWithFallback("GeneralSettings", "EnableScannerAudio", true);

                LogSettings();
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[GTAPatrol2026] Error loading settings: {ex.Message}");
                Game.LogTrivial($"[GTAPatrol2026] Stack trace: {ex.StackTrace}");
            }
        }

        // Helper method to read boolean with section creation
        private static bool ReadBooleanWithFallback(string section, string key, bool defaultValue)
        {
            try
            {
                if (!ini.DoesSectionExist(section))
                {
                    // Create the section with default value
                    ini.Write(section, key, defaultValue);
                    return defaultValue;
                }

                return ini.ReadBoolean(section, key, defaultValue);
            }
            catch
            {
                return defaultValue;
            }
        }

        private static void CreateDefaultINI()
        {
            try
            {
                ini.Create();

                // Write callout toggle defaults
                ini.Write("CalloutToggles", "EnableClownPursuit", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupSVPD", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupSAHP", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupBCSO", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupBCRP", true);
                ini.Write("CalloutToggles", "EnablePedestrianStruck", true);
                ini.Write("CalloutToggles", "EnableLargeAnimalStruck", true);
                ini.Write("CalloutToggles", "EnableSuspiciousVehicle", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupLSPD", true);
                ini.Write("CalloutToggles", "EnableTrafficStopBackupLSSD", true);

                // Write general settings defaults
                ini.Write("GeneralSettings", "EnableCalloutNotifications", true);
                ini.Write("GeneralSettings", "EnableScannerAudio", true);

                // Write legacy vehicle sections (for backward compatibility)
                ini.Write("BCRP", "Vehicles", "police,police2");
                ini.Write("BCSO", "Vehicles", "sheriff,sheriff2");
                ini.Write("SAHP", "Vehicles", "policeb");
                ini.Write("SVPD", "Vehicles", "police,police2");
                ini.Write("LSSD", "Vehicles", "SHERIFF,SHERIFF2");
                ini.Write("LSPD", "Vehicles", "POLICE,POLICE2,POLICE3");

                Game.LogTrivial($"[GTAPatrol2026] Created default INI file at {ini.FileName}");
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"[GTAPatrol2026] Error creating default INI: {ex.Message}");
            }
        }

        private static void LogSettings()
        {
            Game.LogTrivial($"[GTAPatrol2026] === Settings Loaded ===");
            Game.LogTrivial($"[GTAPatrol2026] ClownPursuit: {EnableClownPursuit}");
            Game.LogTrivial($"[GTAPatrol2026] SVPD Traffic Stop: {EnableTrafficStopBackupSVPD}");
            Game.LogTrivial($"[GTAPatrol2026] SAHP Traffic Stop: {EnableTrafficStopBackupSAHP}");
            Game.LogTrivial($"[GTAPatrol2026] BCSO Traffic Stop: {EnableTrafficStopBackupBCSO}");
            Game.LogTrivial($"[GTAPatrol2026] BCRP Traffic Stop: {EnableTrafficStopBackupBCRP}");
            Game.LogTrivial($"[GTAPatrol2026] Pedestrian Struck: {EnablePedestrianStruck}");
            Game.LogTrivial($"[GTAPatrol2026] Large Animal Struck: {EnableLargeAnimalStruck}");
            Game.LogTrivial($"[GTAPatrol2026] Suspicious Vehicle: {EnableSuspiciousVehicle}");
            Game.LogTrivial($"[GTAPatrol2026] LSPD Traffic Stop: {EnableTrafficStopBackupLSPD}");
            Game.LogTrivial($"[GTAPatrol2026] LSSD Traffic Stop: {EnableTrafficStopBackupLSSD}");
            Game.LogTrivial($"[GTAPatrol2026] ===========================");
        }
    }
}