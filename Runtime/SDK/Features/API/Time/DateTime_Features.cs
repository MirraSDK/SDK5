using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class DateTime_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<DateTime_Features> { }
#endif

        public DateTime_Features() {
            SetInfo("Date Time", nameof(ITime), nameof(DateTimeProvider));

            CreateString(nameof(IDateTime.CurrentDate), () => {
                return MirraSDK.Time.CurrentDate.ToString("dd/MM/yyyy\nHH:mm:ss");
            });
            CreateString(nameof(IDateTime.CurrentHoliday), () => {
                return MirraSDK.Time.CurrentHoliday.ToString();
            });
        }

    }

}