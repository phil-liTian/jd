import { getH5Url } from '../../utils/webview'

Page({
  onShareAppMessage() {
    return ({
      title: '图片导览',
      path: '/aibee-vr/pages/image-guide/index',
      success: function (res) {
        wx.showToast({
          title: '分享成功'
        });
      },
      fail: function (res) {
        wx.showToast({
          title: '分享失败'
        });
      }
    })
  },
  data: {
    webviewUrl: ''
  },
  async onLoad(query) {
    this.setData({
      webviewUrl: await getH5Url("image-guide", {...query, qid_source: "2"})
    })
  }
});