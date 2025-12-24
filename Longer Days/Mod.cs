using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace Longer_Days
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(Longer_Days)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        // Make settings accessible to systems
        internal static Setting Settings;

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            Settings = new Setting(this);

            // Options UI + locale
            Settings.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Settings));

            // Load persisted settings (or defaults if none)
            AssetDatabase.global.LoadSettings(nameof(Longer_Days), Settings, new Setting(this));

            // Register our system to run every frame before simulation steps are processed
            updateSystem.UpdateAt<LongerDaysSpeedSystem>(SystemUpdatePhase.PreSimulation);

            log.Info("Longer Days: system registered");
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));

            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }
    }
}
