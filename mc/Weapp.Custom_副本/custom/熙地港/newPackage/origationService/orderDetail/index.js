const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      signTitle: '订单详情',
      dataList: [],
      mallId: getApp().globalData.mallId,
      orderInfo: {},
    },

    onLoad: function (options) {
      this.setData({
        orderInfo: {
          type: options?.type || '',
          id: options?.id || '',
          orderNo: options?.orderNo || '',
        },
      })
      this._getTitle(options.type)
    },
    _getTitle (type) {
      let str = ''
      switch (type) {
        case '2':
          str = '订单详情-礼品包装'
          break
        case '1':
          str = '订单详情-物品领取'
          break
        case '3':
          str = '订单详情-广播'
          break
        case '4':
          str = '订单详情-失物招领'
          break
      }
      this.setData({
        signTitle: str,
      })
    },

    onReachBottom: function () {},
  })
)
