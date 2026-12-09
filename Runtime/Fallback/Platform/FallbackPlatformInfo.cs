using MirraGames.SDK.Common;
using UnityEngine;
using Logger = MirraGames.SDK.Common.Logger;

namespace MirraGames.SDK.Fallback {

    [Provider(typeof(IPlatformInfo))]
    public class FallbackPlatformInfo : CommonPlatformInfo {

        // App store configurations such as GooglePlay and AppleAppStore share this provider and are named after their PlatformType.
        private readonly PlatformType? storePlatform;

        public FallbackPlatformInfo() {
            string configurationName = PreferencesReader.CreateReader().GetConfigurationName();
            PlatformType platform = configurationName.ToEnumOrDefault(PlatformType.Unknown);
            if (platform != PlatformType.Unknown) {
                storePlatform = platform;
            }
        }

        protected override PlatformType GetCurrentImpl() {
            if (storePlatform.HasValue) {
                return storePlatform.Value;
            }
            Logger.NotImplementedWarning(this, nameof(GetCurrentImpl));
            return default;
        }

        protected override DeploymentType GetDeploymentImpl() {
            Logger.NotImplementedWarning(this, nameof(GetDeploymentImpl));
            return default;
        }

        // A store identifies the app by its package name (Android) or bundle ID (iOS).
        protected override string GetAppIdImpl() {
            if (storePlatform.HasValue) {
                return Application.identifier;
            }
            Logger.NotImplementedWarning(this, nameof(GetAppIdImpl));
            return default;
        }

    }

}