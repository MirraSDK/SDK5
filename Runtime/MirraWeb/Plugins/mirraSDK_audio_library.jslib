// Forwards the mute setting of the portal (CrazyGames) to Unity. Audio is created before the web instance exists, so the
// value is read once the instance is ready; portals without a game module report nothing.
const mirraSDK_audio_library = {

    mirraSDK_audio_onMutedChange: function (onMutedChangePtr) {
        Module.waitForMirraSDK().then(() => {
            const game = Module.mirraSDK.game;
            if (!game) return;
            Module.invokeMonoPCallback(-1, onMutedChangePtr, game.isMuted);
            game.subscribeToMuteChange((isMuted) => {
                Module.invokeMonoPCallback(-1, onMutedChangePtr, isMuted);
            });
        });
    }

};
mergeInto(LibraryManager.library, mirraSDK_audio_library);