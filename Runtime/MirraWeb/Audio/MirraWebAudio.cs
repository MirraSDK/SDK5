using AOT;
using MirraGames.SDK.Common;
using MirraGames.SDK.UnityEngine;
using System;
using System.Runtime.InteropServices;

namespace MirraGames.SDK.MirraWeb {

    /// <summary>
    /// Unity audio that also follows the mute setting of the portal (CrazyGames). Once its instance exists the web layer
    /// reports an initial mute (never an initial unmute, which would reset the volume) and then every change; on portals
    /// without such a setting nothing is reported.
    /// </summary>
    [Provider(typeof(IAudio))]
    public class MirraWebAudio : UnityEngineAudio {

        [DllImport(Naming.InternalDll)] private static extern void mirraSDK_audio_onMutedChange(DelegateInt onMutedChange);

        private static event Action<bool> OnExternalMutedChange;

        public MirraWebAudio(UnityEngineAudio_Configuration config, IEventAggregator eventAggregator) : base(config, eventAggregator) {
            try {
                OnExternalMutedChange += OnMutedChange;
                mirraSDK_audio_onMutedChange(OnMutedChangeCallback);
            }
            catch (Exception exception) {
                Logger.CreateError(this, exception);
            }
        }

        [MonoPInvokeCallback(typeof(DelegateInt))]
        private static void OnMutedChangeCallback(int senderId, int isMuted) {
            try {
                OnExternalMutedChange?.Invoke(isMuted != 0);
            }
            catch (Exception exception) {
                Logger.CreateError(typeof(MirraWebAudio), exception);
            }
        }

        private void OnMutedChange(bool isMuted) {
            Logger.CreateText(this, nameof(OnMutedChange), isMuted);
            SetMuted(isMuted);
        }

    }

}
