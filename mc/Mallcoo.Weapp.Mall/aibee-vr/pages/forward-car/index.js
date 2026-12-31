import { getH5Url } from '../../utils/webview'
import config from '../../utils/config'

Page({
  onShareAppMessage() {
    return ({
      title: '推荐车位',
      path: '/aibee-vr/pages/forward/index?project_id='+config.project_id,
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
      webviewUrl: await getH5Url("forward-car", query)
    })
  }
});