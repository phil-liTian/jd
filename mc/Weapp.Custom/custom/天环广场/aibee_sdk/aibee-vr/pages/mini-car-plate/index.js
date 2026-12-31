import { getH5Url } from '../../utils/webview'
import config from '../../utils/config'

Page({
  onShareAppMessage() {
    return ({
      title: '反向寻车',
      path: '/aibee-vr/pages/mini-car-plate/index?project_id='+config.project_id,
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
      webviewUrl: await getH5Url("mini-car-plate", query)
    })
  }
});