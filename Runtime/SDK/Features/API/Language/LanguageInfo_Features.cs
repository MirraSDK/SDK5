using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class LanguageInfo_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<LanguageInfo_Features> { }
#endif

        public LanguageInfo_Features() {
            SetInfo("Language Info", nameof(ILanguage), nameof(LanguageInfoProvider));

            CreateString(nameof(ILanguage.Current), () => {
                return MirraSDK.Language.Current.ToString();
            });
        }

    }

}