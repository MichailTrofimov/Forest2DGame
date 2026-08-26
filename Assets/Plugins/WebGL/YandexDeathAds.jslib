mergeInto(LibraryManager.library, {
    YG_ShowDeathInterstitial: function () {
        if (typeof ysdk === 'undefined' || ysdk === null || !ysdk.adv) {
            console.warn('[Yandex Ads] SDK is not ready; death advertisement was skipped.');
            return;
        }

        ysdk.adv.showFullscreenAdv({
            callbacks: {
                onOpen: function () {
                    console.log('[Yandex Ads] Death advertisement opened.');
                },
                onClose: function (wasShown) {
                    console.log('[Yandex Ads] Death advertisement closed. Shown: ' + wasShown);
                },
                onError: function (error) {
                    console.warn('[Yandex Ads] Death advertisement error:', error);
                },
                onOffline: function () {
                    console.warn('[Yandex Ads] Player is offline; advertisement was skipped.');
                }
            }
        });
    }
});
