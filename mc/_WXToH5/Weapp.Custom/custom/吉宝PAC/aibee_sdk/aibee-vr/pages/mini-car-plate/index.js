import { redirectWebViewByUrlAndQuery, getH5Url } from '../../utils/webview'

Page({
  onShareAppMessage() {
    return ({
      title: '反向寻车',
      path: '/aibee-vr/pages/mini-car-plate/index',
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
      webviewUrl: await getH5Url("mini-car-plate", query)
    })
  }
});