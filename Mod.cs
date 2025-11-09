using System.Reflection;
using AdvancedSimulationSpeed.Extensions;
using AdvancedSimulationSpeed.Systems;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Colossal.IO.AssetDatabase;

namespace AdvancedSimulationSpeed
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(AdvancedSimulationSpeed)}.{nameof(Mod)}")
            .SetShowsErrorsInUI(false);
        public static string Version => Assembly.GetExecutingAssembly().GetName().Version.ToString(4);
        public static string Name => Assembly.GetExecutingAssembly().GetName().Name;
        public static string InformationalVersion => Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
        public static string modName => nameof(AdvancedSimulationSpeed);
        public static Setting setting;
        
        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));
            setting = new Setting(this);
            setting.RegisterInOptionsUI();
            
            foreach (var item in new LocaleHelper(modName+".Locale.json").GetAvailableLanguages())
            {
                GameManager.instance.localizationManager.AddSource(item.LocaleId, item);
            }
            

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            
            
            AssetDatabase.global.LoadSettings(nameof(AdvancedSimulationSpeed), setting, new Setting(this));
            updateSystem.UpdateAt<AdvancedSimSpeedUISystem>(SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            if (setting != null)
            {
                setting.UnregisterInOptionsUI();
                setting = null;
            }
        }
    }
}