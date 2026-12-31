const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");

Page(master.build({
  data: {
    headTitle: '服务评价',
    bgColor: 'transparent',
    isSubmit: false,
    orderNo: '',
    appraiseContent: '',
    windowScrollHeight: getApp().globalData.windowHeight,
    orderData: {},
    //埋点信息
    _st_data: {
      _cp: 'ParkGarage/feedback',
      _tit: '服务评价',
      _signid: 0,
    },
  },

  onLoad(options) {
    this.data.orderNo = options.orderNo
    this.getData()
  },

  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () { },
  getData() {
    common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetUserParkingOrderDetail', {
      MallID: getApp().globalData.mallId,
      OrderNo: this.data.orderNo
    }, {
      successCallback: (res) => {
        if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
          if (res.d.Avatar) {
            if (!res.d.Avatar.startsWith('https')) {
              res.d.Avatar = common.formatImgUrl(res.d.Avatar, 68, 68, 1, 80, '_raw')
            }
          } else {
            res.d.Avatar = getApp().globalData.defaultImgUrl
          }
          this.setData({
            orderData: res.d,
          })
          if (!!res.d.AppraiseContent) {
            this.setData({
              isSubmit: true,
              appraiseContent: res.d.AppraiseContent
            })
          }
        }
      },
      errorCallback: function (err) {
        common.showToast(err?.e || '数据请求失败')
      }
    })
  },
  handleSubmitData() {
    if (this.data.isSubmit) return
    if (this.data.appraiseContent.replace(/(^\s*)|(\s*$)/g, '') === '') {
      common.showToast('输入评论不能为空')
      return
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/SubmitParkingOrderAppraise', {
      MallID: getApp().globalData.mallId,
      OrderNo: this.data.orderNo,
      Content: this.data.appraiseContent
    }, {
      successCallback: (res) => {
        if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
          wx.showToast({
            icon: 'success',
            duration: 2000,
            title: '评价成功',
          })
          this.setData({
            isSubmit: true,
          })
        }
      },
      errorCallback: function (err) {
        common.showToast(err?.e || '提交失败')
      }
    })
  },
  bindinput(e) {
    this.setData({
      appraiseContent: e.detail.value
    })
  }
}))