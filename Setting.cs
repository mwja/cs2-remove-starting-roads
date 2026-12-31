using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace RemoveStartingRoads
{
    [FileLocation(nameof(RemoveStartingRoads))]
    [SettingsUIGroupOrder(new[] { kGroup })]
    [SettingsUIShowGroupName(new[] { kGroup })]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";
        public const string kGroup = "Roads";

        public Setting(IMod mod) : base(mod) { SetDefaults(); }

        [SettingsUISection(kSection, kGroup)]
        public bool RemoveOnNewGame { get; set; }

        [SettingsUISection(kSection, kGroup)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        public bool RemoveNow { set { RemoveRoadsSystem.RequestRemoval(); } }

        public override void SetDefaults() { RemoveOnNewGame = true; }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;
        public LocaleEN(Setting setting) { m_Setting = setting; }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Remove Starting Roads" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kGroup), "Map roads" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RemoveOnNewGame)), "Remove the map's roads when starting a new city" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RemoveOnNewGame)),
                    "When you start a new city, every road and highway the map comes with is removed, so you start on bare land. Train tracks are kept. Loading a saved city never removes anything." },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RemoveNow)), "Remove all roads now" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RemoveNow)),
                    "Removes every road in the city that is open now. Only works in a city nobody has moved into yet, so it can't wipe a city you've built." },
                { m_Setting.GetOptionWarningLocaleID(nameof(Setting.RemoveNow)),
                    "Remove every road in this city? This only works if nobody lives in the city yet." },
            };
        }

        public void Unload() { }
    }
}
