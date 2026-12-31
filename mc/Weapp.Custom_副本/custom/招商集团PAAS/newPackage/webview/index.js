import master from '../../utils/app/master'
import common from '../../utils/common'

Page(
  master.build({
    data: {
      h5Url: '',
      shareData: null,
    },

    onLoad (options) {
      const { url } = options
      if (!url) {
        common.showToast('参数错误')
        setTimeout(() => {
          common.goHomePage()
        }, 1500)
        return
      }
      wx.hideShareMenu()
      const decodedUrl = decodeURIComponent(url)
      this.setData({ h5Url: decodedUrl })
      if (options.title) {
        wx.setNavigationBarTitle({
          title: decodeURIComponent(options.title),
        })
      }
    },

    onWebviewLoad () {
      wx.showShareMenu({ withShareTicket: true })
    },

    shareMessage (e) {
      const list = (e.detail && e.detail.data) || []
      const data = list
        .filter(item => item && item.type === 'EQS_CREATION_SHARE')
        .sort((a, b) => (b.shareData?.timesTamp || 0) - (a.shareData?.timesTamp || 0))[0]
      if (!data) return
      const { shareData } = data
      console.log('webview 分享信息', shareData)
      this.shareData = shareData
      this.setData({ shareData })
      if (shareData && shareData.shareCallback && shareData.replaceLink) {
        this._replaceLink = shareData.replaceLink
      }
    },

    onShareAppMessage () {
      const shareData = this.shareData || this.data.shareData || {}
      if (this._replaceLink) {
        setTimeout(() => {
          this.setData({ h5Url: this._replaceLink })
          this._replaceLink = ''
        }, 300)
      }
      return {
        title: shareData.title || '',
        path: this._buildSharePath(shareData.link || this.data.h5Url),
        imageUrl: shareData.imgUrl || '',
      }
    },

    _removeTicketParam (link) {
      if (!link) return link
      return link.replace(/([?？&])Ticket=[^&]*(&|$)/, (_, prefix, suffix) => {
        return suffix ? prefix : ''
      })
    },

    _buildSharePath (link) {
      if (!link) return ''
      link = this._removeTicketParam(link)
      const encoded = encodeURIComponent(link)
      const url = `https://m-bms.cmsk1979.com/a/custom/${getApp().globalData.mallId}/h5redirect?url=${encoded}`
      return `/pages/index/index?url=${encodeURIComponent(url)}`
    },
  })
)
