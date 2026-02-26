using System;
using System.Drawing;
using Rage;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;

namespace TrafficStopBackupStandalone
{
    [CalloutInfo("Transport Detainee", CalloutProbability.Medium)]
    public class TransportDetainee : Callout
    {
        private Vector3 _spawnPoint;
        private Vehicle _copVehicle;
        private Ped _cop;
        private Ped _suspect;
        private Blip _blip;
        private Blip _jailBlip;

        private bool _custodyTransferred = false;
        private Random _random = new Random();

        // Set jail location here (example coordinates)
        private Vector3 _jailLocation = new Vector3(1845.5f, 2605.3f, 45.7f); // Replace with actual jail coords

        public override bool OnBeforeCalloutDisplayed()
        {
            _spawnPoint = World.GetNextPositionOnStreet(
                Game.LocalPlayer.Character.Position.Around(300f)
            );

            ShowCalloutAreaBlipBeforeAccepting(_spawnPoint, 30f);
            CalloutMessage = "Transport Detainee Requested";
            CalloutPosition = _spawnPoint;

            Functions.PlayScannerAudioUsingPosition(
                "WE_HAVE CRIME_TRANSPORT_REQUIRED IN_OR_ON_POSITION",
                _spawnPoint
            );

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            try
            {
                // Spawn cop vehicle
                string vehicleModel = _random.Next(2) == 0 ? "oshp1" : "ohsp1";
                _copVehicle = new Vehicle(vehicleModel, _spawnPoint);
                _copVehicle.IsPersistent = true;

                // Spawn highway cop in vehicle
                _cop = new Ped("S_M_Y_HWAYCOP_01", _spawnPoint, 0f);
                _cop.IsPersistent = true;
                _cop.WarpIntoVehicle(_copVehicle, -1);

                // Spawn suspect in rear seat of cop car
                _suspect = new Ped(_spawnPoint, 0f);
                _suspect.IsPersistent = true;
                _suspect.WarpIntoVehicle(_copVehicle, 2);

                // Arrest the ped
                Functions.SetPedAsArrested(_suspect, true);

                // Play arrest idle animation
                _suspect.Tasks.PlayAnimation("mp_arresting", "idle", 1f, Rage.AnimationFlags.Loop);

                // Attach blip to cop vehicle
                _blip = _copVehicle.AttachBlip();
                _blip.Color = Color.Blue;
                _blip.EnableRoute(Color.Yellow);

                Game.DisplayNotification(
                    "Respond to the officer to ~b~transport the detainee~s~."
                );

                return base.OnCalloutAccepted();
            }
            catch (Exception e)
            {
                Game.LogTrivial($"[TransportDetainee] ERROR: {e}");
                return false;
            }
        }

        public override void Process()
        {
            base.Process();

            if (!_suspect.Exists() || !_copVehicle.Exists())
                return;

            // If player is near the cop vehicle and custody not yet transferred
            if (!_custodyTransferred && Game.LocalPlayer.Character.DistanceTo(_copVehicle) < 12f)
            {
                TransferCustody();
            }

            // If custody transferred, check if player reached jail
            if (_custodyTransferred && Game.LocalPlayer.Character.CurrentVehicle != null)
            {
                float distanceToJail = Game.LocalPlayer.Character.CurrentVehicle.DistanceTo(_jailLocation);
                if (distanceToJail < 10f)
                {
                    Game.DisplayNotification("~g~Detainee delivered to jail.");
                    End();
                }
            }
        }

        private void TransferCustody()
        {
            _custodyTransferred = true;

            if (_blip.Exists())
            {
                _blip.DisableRoute();
                _blip.Delete();
            }

            Game.DisplaySubtitle("Officer is transferring custody...", 3000);

            GameFiber.StartNew(() =>
            {
                GameFiber.Sleep(2000);

                Vehicle playerVehicle = Game.LocalPlayer.Character.CurrentVehicle;
                if (playerVehicle == null)
                {
                    Game.DisplayNotification("~r~You must be in a vehicle to receive the detainee.");
                    _custodyTransferred = false;
                    return;
                }

                // Release ped temporarily from arrest to enter vehicle
                Functions.SetPedAsArrested(_suspect, false);

                // Warp into player's vehicle rear seat
                _suspect.WarpIntoVehicle(playerVehicle, 2);

                // Re-arrest ped inside player vehicle
                Functions.SetPedAsArrested(_suspect, true);

                // Create a jail waypoint
                _jailBlip = new Blip(_jailLocation);
                _jailBlip.Color = Color.Yellow;
                _jailBlip.EnableRoute(Color.Yellow);

                Game.DisplayNotification("~g~Detainee secured. Drive to jail to complete transport.");
            });
        }

        public override void End()
        {
            base.End();

            if (_blip.Exists()) _blip.Delete();
            if (_jailBlip != null && _jailBlip.Exists()) _jailBlip.Delete();
            if (_cop.Exists()) _cop.Dismiss();
            if (_copVehicle.Exists()) _copVehicle.Dismiss();

            // Suspect remains inside player vehicle; STP is not used
        }
    }
}
