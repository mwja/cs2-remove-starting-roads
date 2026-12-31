using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace RemoveStartingRoads
{
    /// <summary>Removes the roads and highways a map comes with when a new city is started.</summary>
    public class Mod : IMod
    {
        public static readonly ILog Log = LogManager.GetLogger(nameof(RemoveStartingRoads)).SetShowsErrorsInUI(false);
        public static Setting Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            Log.Info("Loading");
            Settings = new Setting(this);
            Settings.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Settings));
            AssetDatabase.global.LoadSettings(nameof(RemoveStartingRoads), Settings, new Setting(this));
            // same phase the game's own tools use to delete things
            updateSystem.UpdateAt<RemoveRoadsSystem>(SystemUpdatePhase.ToolUpdate);
        }

        public void OnDispose()
        {
            Log.Info("Disposing");
            if (Settings != null)
            {
                Settings.UnregisterInOptionsUI();
                Settings = null;
            }
        }
    }
}
