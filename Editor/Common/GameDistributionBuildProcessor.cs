#if UNITY_WEBGL
using MirraGames.SDK.Common;
using MirraGames.SDK.MirraWeb;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MirraGames.SDK.Editor
{
    // Passes the GameDistribution game ID of the Toolkit to DreamsTemplate, so a project enters it once. A filled value
    // makes the template show a preroll while the build downloads; "Preroll During Loading" in the Toolkit turns it off.
    public class GameDistributionBuildProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string GameIdTemplateVariable = "GAMEDISTRIBUTION_GAME_ID";

        private static readonly WebGLTemplateVariable gameIdVariable = new WebGLTemplateVariable(GameIdTemplateVariable);

        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL) return;
            PreferencesEditor preferencesEditor = PreferencesEditor.CreateEditor();
            string configurationName = preferencesEditor.GetBuildConfigurationName();
            GameDistribution_PropertyGroup settings = preferencesEditor.GetPropertyGroup<GameDistribution_PropertyGroup>(configurationName);
            string gameId = (settings.gameId ?? "").Trim();
            if (gameId.Length == 0 || !settings.showLoadingPreroll || !gameIdVariable.IsDeclared()) return;
            if (!gameIdVariable.Register())
            {
                Debug.LogWarning($"[GameDistribution] This editor has no PlayerSettings.templateCustomKeys. Set {GameIdTemplateVariable} to {gameId} in Player Settings for a preroll during loading.");
                return;
            }
            string playerSettingsValue = gameIdVariable.GetValue().Trim();
            if (playerSettingsValue.Length > 0)
            {
                if (playerSettingsValue != gameId) Debug.LogWarning($"[GameDistribution] {GameIdTemplateVariable} in Player Settings is {playerSettingsValue}, but the Toolkit has {gameId}. The preroll uses the value from Player Settings.");
                return;
            }
            gameIdVariable.SetForBuild(gameId);
            Debug.Log($"<color=cyan>[GameDistribution] PRE-BUILD: {GameIdTemplateVariable} set to {gameId} for this build, the template shows a preroll during loading.</color>");
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            gameIdVariable.Restore();
        }
    }
}
#endif
