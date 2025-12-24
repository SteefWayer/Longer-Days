using Game;
using Game.Simulation;
using Unity.Entities;
using Unity.Mathematics;

namespace Longer_Days
{
    /// <summary>
    /// Scales SimulationSystem.selectedSpeed by a user-defined factor (derived from MinutesPerDay),
    /// without compounding the scaling each frame.
    /// </summary>
    public partial class LongerDaysSpeedSystem : GameSystemBase
    {
        private SimulationSystem _sim;

        // Track unscaled speed chosen by the game/user (0, 1, 2, 3, etc.)
        private float _lastRawSelectedSpeed = -1f;

        // Track scaled speed we applied last, so we can detect if user changed it
        private float _lastAppliedScaledSpeed = -1f;

        protected override void OnCreate()
        {
            base.OnCreate();
            _sim = World.GetOrCreateSystemManaged<SimulationSystem>();
        }

        protected override void OnUpdate()
        {
            if (_sim == null || Mod.Settings == null)
                return;

            float scale = Mod.Settings.GetTimeScale();

            // Safety clamp: avoid extreme values causing weirdness
            scale = math.clamp(scale, 0.01f, 4f);

            float current = _sim.selectedSpeed;

            // Pause should remain pause
            if (current <= 0f)
            {
                _lastRawSelectedSpeed = 0f;
                _lastAppliedScaledSpeed = 0f;
                return;
            }

            // If something else (player speed buttons / game) changed speed since last time,
            // treat that as the new raw speed.
            bool speedExternallyChanged =
                _lastAppliedScaledSpeed < 0f || math.abs(current - _lastAppliedScaledSpeed) > 0.0001f;

            if (speedExternallyChanged)
            {
                // Recover raw speed: if current is already scaled, unscale it
                // (works for our own previous apply too, and for reloads)
                float recoveredRaw = current / math.max(scale, 1e-6f);

                // Keep it reasonable (CS2 usually uses 0..8-ish in debug)
                _lastRawSelectedSpeed = math.max(0f, recoveredRaw);
            }

            float target = _lastRawSelectedSpeed * scale;

            // Avoid reassigning if already correct
            if (math.abs(_sim.selectedSpeed - target) > 0.0001f)
                _sim.selectedSpeed = target;

            _lastAppliedScaledSpeed = target;
        }
    }
}
