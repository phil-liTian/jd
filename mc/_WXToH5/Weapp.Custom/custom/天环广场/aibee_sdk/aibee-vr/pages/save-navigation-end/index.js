// aibee-vr/pages/save-navigation-end/index.js
import { getH5Url } from '../../utils/webview'
import config from '../../utils/config'

Page({
  onShareAppMessage() {
    return ({
      title: '首页',
      path: '/aibee-vr/pages/guide/save-navigation-end',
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
    if (query.project_id) {
      config.project_id = query.project_id;
    }
    this.setData({
      webviewUrl: await getH5Url("navigation-end-plugin/set-navigation-end", query)
    })
  }
});