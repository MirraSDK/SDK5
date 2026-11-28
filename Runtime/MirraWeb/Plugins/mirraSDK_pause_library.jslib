const mirraSDK_pause_library = {

    mirraSDK_pause_isPaused: function () {
        return Module.MirraSDK.pause.isPaused;
    },

    // True on portals where window focus loss must not pause the game (CrazyGames).
    mirraSDK_pause_ignoresWindowFocus: function () {
        const pause = Module.MirraSDK && Module.MirraSDK.pause;
        return !!(pause && pause.ignoreWindowFocus);
    },

    mirraSDK_pause_onPauseChange: function (onPauseChange_ptr) {
        const onPauseChange = (isPaused) => {
            Module.invokeMonoPCallback(-1, onPauseChange_ptr, isPaused);
        };
        Module.MirraSDK.pause.onPauseChange.add(onPauseChange);
    }

};
mergeInto(LibraryManager.library, mirraSDK_pause_library);