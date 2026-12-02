using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class Audio_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<Audio_Features> { }
#endif

        public Audio_Features() {
            SetInfo("Audio", nameof(IAudio), nameof(AudioProvider));

            CreateBoolean(nameof(IAudio.Pause), () => {
                return MirraSDK.Audio.Pause;
            });
            CreateString(nameof(IAudio.Volume), () => {
                return MirraSDK.Audio.Volume.ToString();
            });
        }

    }

}