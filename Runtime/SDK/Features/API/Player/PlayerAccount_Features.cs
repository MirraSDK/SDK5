using MirraGames.SDK.Common;
using MirraGames.SDK.SourceGenerator;
using UnityEngine;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class PlayerAccount_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<PlayerAccount_Features> { }
#endif

        public PlayerAccount_Features() {
            SetInfo("Player Account", nameof(IPlayer), nameof(PlayerAccountProvider));

            CreateString(nameof(IPlayerAccount.DisplayName), () => {
                return MirraSDK.Player.DisplayName;
            });
            CreateString(nameof(IPlayerAccount.FirstName), () => {
                return MirraSDK.Player.FirstName;
            });
            CreateString(nameof(IPlayerAccount.LastName), () => {
                return MirraSDK.Player.LastName;
            });
            CreateString(nameof(IPlayerAccount.Username), () => {
                return MirraSDK.Player.Username;
            });
            CreateString(nameof(IPlayerAccount.UniqueId), () => {
                return MirraSDK.Player.UniqueId;
            });
            CreateBoolean(nameof(IPlayerAccount.IsLoggedIn), () => {
                return MirraSDK.Player.IsLoggedIn;
            });
            CreateButton(nameof(IPlayerAccount.InvokeLogin), () => {
                MirraSDK.Player.InvokeLogin(onLoginSuccess: () => {
                    Debug.Log("Login successful.");
                },
                onLoginError: () => {
                    Debug.LogError("Login failed.");
                });
            });
        }

    }

}