using MirraGames.SDK.SourceGenerator;
using MirraGames.SDK.Common;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class DeviceBrowser_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<DeviceBrowser_Features> { }
#endif

        public DeviceBrowser_Features() {
            SetInfo("Device Browser", nameof(IDevice), nameof(DeviceBrowserProvider));

            CreateButton(nameof(IDeviceBrowser.OpenUrl), () => {
                MirraSDK.Device.OpenUrl("https://google.com/");
            });
        }

    }

}