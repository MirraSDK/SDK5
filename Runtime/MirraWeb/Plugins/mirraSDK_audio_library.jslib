// Forwards the mute setting of the portal (CrazyGames) to Unity. Audio is created before the web instance exists, so the
// value is read once the instance is ready; portals without a game module report nothing.
const mirraSDK_audio_library = {

    mirraSDK_audio_onMutedChange: function (onMutedChangePtr) {
        Module.waitForMirraSDK().then(() => {
            const game = Module.mirraSDK.game;
            if (!game) return;
            // Unity starts unmuted; reporting an initial false would reset the volume the game may have set meanwhile.
            if (game.isMuted) {
                Module.invokeMonoPCallback(-1, onMutedChangePtr, true);
            }
            game.subscribeToMuteChange((isMuted) => {
                Module.invokeMonoPCallback(-1, onMutedChangePtr, isMuted);
            });
        });
    }

};
mergeInto(LibraryManager.library, mirraSDK_audio_library);