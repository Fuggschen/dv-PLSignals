using System.Collections.Generic;
using HarmonyLib;
using Signals.Common;
using Signals.Game.Lights;
using UnityEngine;

namespace PLSignals.Patches
{
    /// <summary>
    /// Tracks the spotlight of every signal lamp so it can be switched off at runtime.
    /// DV Signals and <see cref="IndicatorEmission"/> only drive the light's intensity,
    /// never <see cref="Behaviour.enabled"/>, so disabling the component sticks while the
    /// lamp emission and glare keep working.
    /// </summary>
    [HarmonyPatch(typeof(SignalLight), nameof(SignalLight.Initialize))]
    internal static class SignalSpotlightPatch
    {
        private static readonly List<Light> s_lights = new List<Light>();

        private static void Postfix(SignalLightDefinition def)
        {
            if (def.Light == null) return;

            s_lights.Add(def.Light);
            def.Light.enabled = !Main.Settings.Local.DisableSpotlights;
        }

        internal static void Apply(bool disabled)
        {
            // Lights of signals destroyed on world unload leave dead entries behind.
            s_lights.RemoveAll(light => light == null);

            foreach (var light in s_lights)
            {
                light.enabled = !disabled;
            }
        }
    }
}
