const master = require('../../utils/app/master.js')
Page(
    master.build({
        data: {
            bottomHeight: 0,
        },
        onLoad() {
            this.safeAreaHandle();
        },
        async safeAreaHandle() {
            let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
            this.setData({
                bottomHeight: (screenHeight - bottom) * pixelRatio,
            })
        },
    }),
)