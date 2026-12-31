const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    data: {
      // TARGET_URL: 'https://sanlitun.koikreative.com/main/',
      TARGET_URL: `https://sanlitun.koikreative.com/231215/agent.html?t=${new Date().getTime()}`,
      
      shareData: {},
    },
    onLoad: function() {
      this.gethomedata()
      console.log('TARGET_URL', this.data.TARGET_URL)
    },
    onShow: function() {
      this.onLoad()
    },

    // 获取data
    gethomedata() {
      let self = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let gethomedata = new Promise(function(resolve, reject) {
        common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/GetHomeConfig`, postData, {
          isShowLoading: true,
          successCallback: function(res) {
            let result = res.d
            let shareData = self.data.shareData
            shareData.Title = result.UserShareContent.Title
            shareData.Photo = common.formatImgUrl(result.UserShareContent.Poster, 500, 400, 1)
            self.setData({
              homedata: result,
              shareData,
            })
            resolve()
          },
          errorCallback: function(res) {
            reject(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
          },
        })
      })
      return gethomedata
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : '三里屯太古里首页'
      let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
      return {
        title: title,
        path: shareUrl,
        imageUrl: photo,
      }
    },
  }),
)
