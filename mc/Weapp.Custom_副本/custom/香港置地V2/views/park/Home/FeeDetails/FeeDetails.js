const util = require('../../utils/util.js')
const master = require('../../../../utils/app/master.js')

Page(
  master.build({
    data: {
      headTitle: '缴费规则',
      payDesc: '',
      // eslint-disable-next-line camelcase
      _st_data: {
        _cp: 'home/index',
        _tit: '缴费规则',
      },
      shareData: {
        ShareTitle: '缴费规则',
      },
    },

    onLoad (options) {
      this.setData({
        mallID: getApp().globalData.mallId,
        pid: parseInt(options.pid || 0, 10),
      })
      this.getOrder()
    },

    getOrder () {
      util
        .invokeAPI_Util(util.apiPrefix('/Park/ParkBaseInfo'), {
          ParkID: this.data.pid,
        })
        .then(res => {
          if (res !== null && res.m === 1 && res.d !== null && res.d.PayDesc !== null) {
            this.setData({
              payDesc: res.d.PayDesc,
            })
          }
        })
    },

    onShareAppMessage () {
      return {
        path: this.shareUrl,
      }
    },

    onShareTimeline () {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
  })
)
