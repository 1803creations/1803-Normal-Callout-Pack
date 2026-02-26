using GTAPatrol2026Callouts;
using LSPD_First_Response.Mod.API;
using Rage;

namespace GTAPatrol2026Callouts
{
    public class Main : Plugin
    {
        public override void Initialize()
        {
            Game.LogTrivial("[GTAPatrol2026Callouts] Initializing...");

            // Load settings from INI file
            Settings.LoadSettings();

            Functions.OnOnDutyStateChanged += OnDutyChanged;
        }

        private void OnDutyChanged(bool onDuty)
        {
            if (onDuty)
            {
                // Only register callouts that are enabled in settings
                if (Settings.EnableClownPursuit)
                    Functions.RegisterCallout(typeof(ClownPursuit));

                if (Settings.EnableTrafficStopBackupSVPD)
                    Functions.RegisterCallout(typeof(TrafficStopBackupSVPD));

                if (Settings.EnableTrafficStopBackupSAHP)
                    Functions.RegisterCallout(typeof(TrafficStopBackupSAHP));

                if (Settings.EnableTrafficStopBackupBCSO)
                    Functions.RegisterCallout(typeof(TrafficStopBackupBCSO));

                if (Settings.EnableTrafficStopBackupBCRP)
                    Functions.RegisterCallout(typeof(TrafficStopBackupBCRP));

                if (Settings.EnablePedestrianStruck)
                    Functions.RegisterCallout(typeof(PedestrianStruck));

                if (Settings.EnableLargeAnimalStruck)
                    Functions.RegisterCallout(typeof(LargeAnimalStruck));

                if (Settings.EnableSuspiciousVehicle)
                    Functions.RegisterCallout(typeof(SuspiciousVehicle));

                if (Settings.EnableTrafficStopBackupLSPD)
                    Functions.RegisterCallout(typeof(TrafficStopBackupLSPD));

                if (Settings.EnableTrafficStopBackupLSSD)
                    Functions.RegisterCallout(typeof(TrafficStopBackupLSSD));

                Game.LogTrivial("[GTAPatrol2026Callouts] All enabled callouts registered.");
            }
        }

        public override void Finally()
        {
            Game.LogTrivial("[GTAPatrol2026Callouts] Plugin terminated.");
        }
    }
}