const master = require('../../../utils/app/master.js')
Page(
  master.build({
    data: {
      // 兔子插画（设计图中央主视觉），如有正式素材请替换此链接，如有正式素材请替换此链接
      riskImg: 'https://i1.mallcoo.cn/sp_mall/80d0600c-c38c-4329-b409-847b154e6010.png',
    },
    onLoad () {
      //
    },
    // 返回上一页
    goBack () {
      wx.navigateBack({
        delta: 1,
      })
    },
  })
)