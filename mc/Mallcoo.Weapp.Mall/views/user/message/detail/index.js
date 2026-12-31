const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');

Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 60,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      title: '',
      summary: '',
      content: '',
      coverImg: '',
      messageType: '',
      url: '',
      btmH: ''
    },
    onLoad: function(options) {
      const id = options.id
      this.getDetail(id)
    },
    getDetail(id) {
      if(!id) return
      let self = this
      common.invokeAPI(
        api.ApiRoutUrl_Msg2 +  'notifyMessage/getMessage',
        {
          mallId: getApp().globalData.mallId,
          messageId: id,
        },
        {
          successCallback: function(res) {
            if(res.m === 1 && res.d) {
              const { title, summary, content, coverImg, messageType, url } = res.d
              self.setData({
                title, summary, content, coverImg, messageType, url: decodeURIComponent(url)
              })
              self.setBtm()
            }
          },
        }
      )
    },
    setBtm() {
      wx.createSelectorQuery().in(this).select('#main_btn').boundingClientRect((rect) => {
        this.setData({
          btmH: rect.height+'px'
        })
      }).exec()
    },
  })
)