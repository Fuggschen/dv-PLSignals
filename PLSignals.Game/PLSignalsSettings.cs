using UnityModManagerNet;

namespace PLSignals
{
    public class PLSignalsSettings : UnityModManager.ModSettings, IDrawable
    {
        [Draw("Align Switches on Reserve", Tooltip = "When enabled, reserving a signal will physically flip misaligned switches.\nWhen disabled, reservation only extends up to the first misaligned switch.")]
        public bool AlignSwitchesOnReserve = true;

        // Local-only, drawn separately by Main.OnGUI so multiplayer clients can change it too.
        public LocalSettings Local = new LocalSettings();

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }

        public void OnChange()
        {
            PLMPUtil.BroadcastSettings(AlignSwitchesOnReserve);
        }
    }

    public class LocalSettings : IDrawable
    {
        [Draw("Disable Signal Spotlights", Tooltip = "Turns off the real-time light cast by signal lamps to improve performance.\nThe lamps themselves stay lit. Only affects your game.")]
        public bool DisableSpotlights = false;

        public void OnChange()
        {
            Patches.SignalSpotlightPatch.Apply(DisableSpotlights);
        }
    }
}
