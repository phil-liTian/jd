const master = require('../../utils/app/master.js')
Page(
  master.build({
    data: {
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      alipayHomeTop: 0,
      windowInfo: wx.getWindowInfo(),
      // base 时 top值
      maskList: [
        // { className: 'alipayHome', topKey: 'alipayHomeTop', tapUrl: 'pages/alipayHome/tabbar', top: 500 },
        // { className: 'fujinwangdian', topKey: 'fujinwangdianTop', tapUrl: 'page_service/fujinwangdian/fujinwangdian', top: 500  },
        // { className: 'jihuozhushou', topKey: 'jihuozhushouTop', tapUrl: 'pages_xinxichaxun/jihuozhushou/index', top: 690 },
        // { className: 'etcExpand', topKey: 'etcExpandTop', tapUrl: 'page_service/etcExpand/index', top: 650  },
        // { className: 'invoice', topKey: 'invoiceTop', tapUrl: 'pages_online/invoice/index', top: 870  },
        // { className: 'etcService', topKey: 'etcServiceTop', tapUrl: 'pages/alipayHome/etcService',top: 840  },
        { className: 'alipayHome', topKey: 'alipayHomeTop', tapUrl: 'pages/alipayHome/tabbar', top: 300 },
        { className: 'fujinwangdian', topKey: 'fujinwangdianTop', tapUrl: 'page_service/fujinwangdian/fujinwangdian', top: 400  },
        { className: 'jihuozhushou', topKey: 'jihuozhushouTop', tapUrl: 'pages_xinxichaxun/jihuozhushou/index', top: 510 },
        { className: 'etcExpand', topKey: 'etcExpandTop', tapUrl: 'page_service/etcExpand/index', top: 620  },
        { className: 'invoice', topKey: 'invoiceTop', tapUrl: 'pages_online/invoice/index', top: 720  },
        { className: 'etcService', topKey: 'etcServiceTop', tapUrl: 'pages/alipayHome/etcService',top: 820  },
      ]
    },

    getRealHeight (_baseHeight) {
      const { windowWidth } = this.data.windowInfo
      return _baseHeight * (windowWidth / 375)
    },

    getRealTop (alipayHomeHeight) {
      const { windowWidth } = this.data.windowInfo

      return alipayHomeHeight / ((windowWidth / 375) *  961) * 100
      // return alipayHomeHeight / ((windowWidth / 375) *  1046) * 100
    },

    handleClick(e) {
      const { tapurl } = e.currentTarget.dataset
      wx.navigateToMiniProgram({
        appId: 'wx1a337c9f84dea38b',
        path: tapurl,
        envVersion: 'release',
      })
      
    },

    onLoad () {
      let dataObj = {}
      this.data.maskList.forEach(item => {
        dataObj[item.topKey] = this.getRealTop(this.getRealHeight(item.top))
      })

      this.setData({
        dataObj
      })
    }
  })
)