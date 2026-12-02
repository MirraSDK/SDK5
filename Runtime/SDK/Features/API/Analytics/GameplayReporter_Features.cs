using MirraGames.SDK.SourceGenerator;
using MirraGames.SDK.Common;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class GameplayReporter_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<GameplayReporter_Features> { }
#endif

        public GameplayReporter_Features() {
            SetInfo("Gameplay Reporter", nameof(IAnalytics), nameof(GameplayReporterProvider));

            CreateButton(nameof(IGameplayReporter.GameIsReady), () => {
                MirraSDK.Analytics.GameIsReady();
            });

            CreateButton(nameof(IGameplayReporter.GameplayStart), () => {
                MirraSDK.Analytics.GameplayStart();
            });

            CreateButton(nameof(IGameplayReporter.GameplayStop), () => {
                MirraSDK.Analytics.GameplayStop();
            });
        }

    }

}