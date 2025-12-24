using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using System.Collections.Generic;

namespace Longer_Days
{
    [FileLocation(nameof(Longer_Days))]
    [SettingsUIGroupOrder(kTimeGroup)]
    [SettingsUIShowGroupName(kTimeGroup)]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";
        public const string kTimeGroup = "Time";

        // Vanilla based on SimulationSystem: 60 sim ticks/sec and TimeSystem: 262144 ticks/day
        public const float VanillaMinutesPerDay = 262144f / 60f / 60f; // ≈ 72.8178

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        /// <summary>
        /// Real-time minutes that one in-game day should take at speed 1.
        /// Higher = slower simulation time progression (more realistic clock vs travel).
        /// </summary>
        [SettingsUISlider(min = 30, max = 1440, step = 10, scalarMultiplier = 1, unit = Unit.kInteger)]
        [SettingsUISection(kSection, kTimeGroup)]
        public int MinutesPerDay { get; set; }

        /// <summary>
        /// Convenience: converts MinutesPerDay to a multiplier for SimulationSystem.selectedSpeed.
        /// scale < 1 => slower sim => longer days
        /// </summary>
        public float GetTimeScale()
        {
            float desired = MinutesPerDay;
            if (desired < 30) desired = 30;
            if (desired > 1440) desired = 1440;

            return VanillaMinutesPerDay / desired;
        }

        public override void SetDefaults()
        {
            // A good “realism” default without making the game unbearably slow:
            // 240 minutes/day = 4 hours per in-game day at speed 1.
            MinutesPerDay = 240;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Mod name shown in Options UI
                { m_Setting.GetSettingsLocaleID(), "Longer Days" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },

                // Group name
                { m_Setting.GetOptionGroupLocaleID(Setting.kTimeGroup), "Time" },

                // Slider label + description
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.MinutesPerDay)), "Minutes per in-game day" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.MinutesPerDay)),
                    "Sets how long a full in-game day takes in real time (at speed 1). Higher values slow the simulation clock so schedules, economy, and travel times stay realistic." },

                // Optional warning strings (only used if you later add [SettingsUIWarning] etc.)
                { m_Setting.GetOptionWarningLocaleID(nameof(Setting.MinutesPerDay)),
                    "Very high values will slow all progression (economy, construction, aging/education). Use what feels right for your city." },
            };
        }

        public void Unload() { }
    }
}
