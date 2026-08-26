mergeInto(LibraryManager.library, {
    ForestQuest_IsMobileBrowser: function () {
        var userAgent = (navigator.userAgent || navigator.vendor || window.opera || '').toLowerCase();
        var mobileUserAgent = /android|webos|iphone|ipad|ipod|blackberry|iemobile|opera mini|mobile/.test(userAgent);

        // Recent iPadOS versions can identify as Macintosh, so include the
        // touch-capable iPad case without treating a normal desktop browser
        // as mobile just because Unity reports touchSupported.
        var ipadDesktopMode = /macintosh/.test(userAgent) && navigator.maxTouchPoints > 1;
        return (mobileUserAgent || ipadDesktopMode) ? 1 : 0;
    }
});
