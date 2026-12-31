import master from '../../utils/app/master'
import common from '../../utils/common'

Page(
  master.build({
    data: {
      h5Url: '',
    },

    onLoad (options) {
      const { url: h5Url } = options
      if (!h5Url) {
        common.showToast('参数错误')
        setTimeout(() => {
          common.goHomePage()
        }, 1500)
        return
      }
      const decodedUrl = decodeURIComponent(h5Url)
      this.setData({ h5Url: decodedUrl })
      this._isFirstShow = true
      this.jumpToH5(decodedUrl)
    },

    onShow () {
      // 首次进入时跳过，从 H5 页面返回时才重定向到首页
      if (this._isFirstShow) {
        this._isFirstShow = false
        return
      }
      if (this.data.h5Url) {
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      }
    },

    // 原生跳转到 webview 容器页面，将 H5 url 透传给 webview 渲染
    jumpToH5 (url) {
      const encoded = encodeURIComponent(url)
      wx.navigateTo({
        url: `/newPackage/webview/index?url=${encoded}`,
      })
    },
  })
)