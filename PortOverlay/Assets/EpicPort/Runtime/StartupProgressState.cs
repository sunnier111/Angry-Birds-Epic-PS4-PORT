using System;
using System.Collections.Generic;

namespace EpicPort.Input
{
    // Completed initialization work, never a clock-based approximation.
    public sealed class StartupProgressState
    {
        private static readonly string[] milestones = { "01_FirstAwake", "02_FirstStart", "03_DeviceCompatibility", "04_InternetConnection", "06_BalancingLoaded", "07_BalancingInitialized", "08_VersionChecked", "0X_BattlegroundsDownloaded", "10_AudioDownloaded", "11_RootLoaded", "12_AudioInitialized", "13_LocaInitialized", "14_GenericScenesLoaded", "15_RootDone" };
        private static readonly float[] weights = { .02f, .05f, .10f, .15f, .25f, .35f, .40f, .45f, .50f, .55f, .60f, .65f, .90f, .95f };
        public float Value { get; private set; }
        public bool Finished { get; private set; }

        public void Observe(IDictionary<string, float> completed, float loadedSceneFraction, bool initializationReady, bool originalStartupVisible)
        {
            if (Finished) return;
            if (completed != null)
            {
                for (int i = 0; i < milestones.Length; i++)
                    if (completed.ContainsKey(milestones[i])) Value = Math.Max(Value, weights[i]);
                if (completed.ContainsKey("13_LocaInitialized") && !completed.ContainsKey("14_GenericScenesLoaded") && !float.IsNaN(loadedSceneFraction))
                    Value = Math.Max(Value, .65f + .25f * Math.Max(0, Math.Min(1, loadedSceneFraction)));
            }
            if (initializationReady && !originalStartupVisible) { Value = 1; Finished = true; }
        }
    }
}
