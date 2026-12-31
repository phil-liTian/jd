import commonBehavior from '../commonBehavior'
import common from '../../../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    isCustom: {
      type: Boolean,
      value: false,
    },
    circleInfo: {
      type: Object,
      value: {},
    },
    topic: {
      type: Object,
      value: {},
    },
  },
  ready() {},
  data: {
    giftAPIDomain: getApp().globalData.domain + 'api/custom/', //api域名
    giftWebDomain: getApp().globalData.domain + 'a/custom/', //web域名
    popupShow: false,
  },
  methods: {
    checkUser: function() {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function(res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
    showPopup() {
      this.setData({
        popupShow: true,
      })
    },
    gotoFeedback: function() {
      this.setData({
        isShowNoUser: false,
      })
      let mallid = getApp().globalData.mallId
      let url = getApp().globalData.domain + 'a/home/' + mallid + '/Feedback/List'
      common.goRoutePage(url)
    },
    startCamera(e) {
      const { type } = e.currentTarget.dataset
      const { circleInfo, topic } = this.properties
      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            if (common.isLogin()) {
              wx.chooseImage({
                sizeType: ['original', 'compressed'],
                count: 9,
                // sourceType: ['album', 'camera'],
                sourceType: [type],
                success: res => {
                  const paths = res.tempFiles?.map(n => n.path)
                  let url = `${this.data.giftWebDomain}${getApp().globalData.mallId}/topic/choosetopic?relation=${JSON.stringify({
                    circle: { name: circleInfo?.Name || '', id: circleInfo?.ID || '' },
                    topic: { name: topic?.Name || '', id: topic?.ID || '' },
                  })}&img=${encodeURIComponent(JSON.stringify(paths))}`
                  common.goRoutePage(url, '', false, true)
                  this.setData({
                    popupShow: false,
                  })
                },
              })
            } else {
              common.goAuthPage(encodeURIComponent(this.pageUrl))
              return
            }
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    closeHandler() {
      this.setData({
        popupShow: false,
      })
    },
  },
})
