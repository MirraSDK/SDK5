using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class DeviceInfo_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<DeviceInfo_Features> { }
#endif

        public DeviceInfo_Features() {
            SetInfo("Device Info", nameof(IDevice), nameof(DeviceInfoProvider));

            CreateBoolean(nameof(IDeviceInfo.IsMobile), () => {
                return MirraSDK.Device.IsMobile;
            });
            CreateString(nameof(IDeviceInfo.SystemType), () => {
                return MirraSDK.Device.SystemType.ToString();
            });
        }

    }

}