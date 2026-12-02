using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class TimeScale_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<TimeScale_Features> { }
#endif

        public TimeScale_Features() {
            SetInfo("Time Scale", nameof(ITime), nameof(TimeScaleProvider));

            CreateString(nameof(ITimeScale.Scale), () => {
                return MirraSDK.Time.Scale.ToString();
            });
        }

    }

}