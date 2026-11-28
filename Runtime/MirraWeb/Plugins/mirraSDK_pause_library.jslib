const mirraSDK_pause_library = {

    mirraSDK_pause_isPaused: function () {
        return Module.MirraSDK.pause.isPaused;
    },

    // True on portals where window focus loss must not pause the game (CrazyGames).
    mirraSDK_pause_ignoresWindowFocus: function () {
        const pause = Module.MirraSDK && Module.MirraSDK.pause;
        return !!(pause && pause.ignoreWindowFocus);
    },

    // Every press on the page, seen before the engine. The Input System drops input while the engine believes it has no
    // focus, so a press that should end a stale focus pause never reaches C# input code.
    mirraSDK_pause_onPagePress: function (onPagePress_ptr) {
        const onPagePress = () => {
            Module.invokeMonoPCallback(-1, onPagePress_ptr);
        };
        ["pointerdown", "keydown", "touchstart"].forEach((name) => {
            window.addEventListener(name, onPagePress, { capture: true, passive: true });
        });
    },

    mirraSDK_pause_onPauseChange: function (onPauseChange_ptr) {
        const onPauseChange = (isPaused) => {
            Module.invokeMonoPCallback(-1, onPauseChange_ptr, isPaused);
        };
        Module.MirraSDK.pause.onPauseChange.add(onPauseChange);
    }

};
mergeInto(LibraryManager.library, mirraSDK_pause_library);