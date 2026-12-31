const master = require('../../../../utils/app/master')
const common = require('../../../../utils/common')
const { getServiceConfig } = require('../../../../extra/apis/config')

const SERVICE_TYPES = {
  nursingRoom: { title: '母婴室', contentKey: 'nursingRoomContent' },
  itinerary: { title: '行程规划', contentKey: 'itineraryContent' },
  contactUs: { title: '联系我们', contentKey: 'contactUsContent' },
  serviceDesk: { title: '服务台', contentKey: 'serviceDeskContent' },
}

const asText = value => typeof value === 'string' ? value.trim() : ''

Page(master.build({
  data: {
    title: '服务详情',
    serviceType: '',
    content: '',
    imageOnly: false,
    phoneNumber: '',
    mapUrl: '',
    loading: false,
    message: '',
    richTextStyle: 'font-family:PingFang SC,sans-serif;font-size:26.72rpx;line-height:41.98rpx;color:rgba(0,0,0,0.8);overflow-wrap:anywhere;',
    imageOnlyStyle: 'margin:0;padding:0;line-height:0;font-size:0;',
    // mp-html 会合并共享标签样式；零行高仅放在上面的实例容器中。
    imageOnlyTags: {
      p: 'margin:0;padding:0;',
      div: 'margin:0;padding:0;',
      img: 'display:block;width:100%;max-width:100%;height:auto;margin:0;padding:0;',
    },
    richTextTags: {
      p: 'margin:0 0 22.90rpx;',
      img: 'max-width:100%;height:auto;',
    },
  },

  onLoad (options) {
    const type = options.type
    if (!Object.prototype.hasOwnProperty.call(SERVICE_TYPES, type)) {
      this.setData({ message: '暂无此服务' })
      return
    }
    this.setData({ serviceType: type, title: SERVICE_TYPES[type].title })
    this.loadContent()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  async loadContent () {
    const type = this.data.serviceType
    if (!type || this.data.loading) return
    const requestId = this._requestId = (this._requestId || 0) + 1
    this.setData({ loading: true, message: '' })
    try {
      const config = await getServiceConfig(getApp().globalData.mallId)
      if (this._disposed || requestId !== this._requestId) return
      const content = asText(config[SERVICE_TYPES[type].contentKey])
      // 行程规划纯图片正文铺满内容区，移除 Quill 段落产生的默认间距。
      const imageOnly = type === 'itinerary' && /<img\b/i.test(content) &&
        !/<(?:video|audio|iframe)\b/i.test(content) &&
        !content.replace(/<!--[\s\S]*?-->/g, '').replace(/<[^>]*>/g, '').replace(/&nbsp;|&#160;|&#x0*a0;|\s/gi, '')
      const phoneNumber = type === 'contactUs' ? asText(config.phoneNumber) : ''
      const mapUrl = type === 'serviceDesk' ? asText(config.mapUrl) : ''
      const hasConfig = Object.keys(config).length > 0
      this.setData({
        content,
        imageOnly,
        phoneNumber,
        mapUrl,
        message: hasConfig ? (content || phoneNumber || mapUrl ? '' : '内容暂未配置') : '内容暂时无法获取，请重试',
      })
    } catch (error) {
      if (!this._disposed && requestId === this._requestId) {
        this.setData({ content: '', phoneNumber: '', mapUrl: '', message: '内容暂时无法获取，请重试' })
      }
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  callPhone () {
    if (this.data.phoneNumber) this.makePhoneCall(this.data.phoneNumber)
  },

  makePhoneCall (phoneNumber) {
    // 展示保留后台格式，拨号去掉空格、括号及分隔横线。
    const dialNumber = phoneNumber.replace(/[\s()（）-]/g, '')
    if (!dialNumber) return
    wx.makePhoneCall({
      phoneNumber: dialNumber,
      fail (error) {
        if (!/cancel/i.test(error.errMsg || '')) common.showToast('暂时无法拨打电话')
      },
    })
  },

  openMap () {
    if (this.data.mapUrl) common.goRoutePage(this.data.mapUrl)
  },

  onRichTextLinkTap (e) {
    const href = asText(e.detail.href)
    if (/^tel:/i.test(href)) {
      this.makePhoneCall(href.replace(/^tel:/i, ''))
    } else if (/^https?:\/\//i.test(href)) {
      common.goRoutePage(href)
    }
    // 页内锚点和小程序相对路径由 mp-html 原有逻辑处理。
  },
}))
