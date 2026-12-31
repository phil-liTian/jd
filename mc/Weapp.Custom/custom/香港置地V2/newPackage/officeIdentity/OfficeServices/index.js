import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getOfficeFacilities } from '../../../extra/apis/officeIdentity'
import { assets } from './index.config'

Page(master.build({
  data: {
    assets,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    facilities: [],
    identitySummary: '',
    loadState: 'loading',
    errorMessage: '',
    showDetail: false,
    detail: {},
    richTagStyle: {
      img: 'max-width:100%;height:auto;',
      p: 'margin:0 0 24rpx;',
    },
  },

  onLoad () {
    this._unloaded = false
  },

  onShow () {
    if (this._unloaded) return
    if (!common.isLogin()) {
      const { servicesUrl } = getPageUrl([{ name: 'services', pre: 'custom', next: 'officeIdentity/officeServices' }])
      common.goAuthPage(servicesUrl)
      return
    }
    return this.loadFacilities()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadFacilities () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    const session = common.getAuthToken()
    this.setData({ loadState: 'loading', errorMessage: '', facilities: [], identitySummary: '', showDetail: false, detail: {} })
    try {
      const data = await getOfficeFacilities()
      if (this._unloaded || version !== this._loadVersion || session !== common.getAuthToken()) return
      if (!data.verified) {
        this.setData({ loadState: 'unauthorized', errorMessage: '当前账号暂无有效办公身份，请先完成办公认证。' })
        return
      }
      if (!data.officeBuildingId && !data.officeBuildingName && !data.facilities.length) {
        this.setData({ loadState: 'mappingPending', errorMessage: '办公身份已认证，楼栋信息尚未完成配置，请稍后查看。' })
        return
      }
      this._loadedSession = session
      const facilities = data.facilities.map((item, index) => ({ ...item, key: `facility-${index}` }))
      this.setData({ facilities, identitySummary: data.officeBuildingName, loadState: facilities.length ? 'ready' : 'empty' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      if (error.code === 'LOGIN_REQUIRED') {
        this._loadedSession = null
        const { servicesUrl } = getPageUrl([{ name: 'services', pre: 'custom', next: 'officeIdentity/officeServices' }])
        common.goAuthPage(servicesUrl)
        return
      }
      this.setData({ loadState: 'error', errorMessage: error.message || '办公可用设施加载失败，请重试' })
    }
  },

  onFacilityTap (event) {
    const item = this.data.facilities[event.currentTarget.dataset.index]
    if (this.data.loadState !== 'ready' || !item) return
    this.setData({ showDetail: true, detail: item })
  },

  closeDetail () {
    this.setData({ showDetail: false, detail: {} })
  },

  stopPropagation () {
    return false
  },

  onIdentityTap () {
    this._loadedSession = null
    const { identityUrl } = getPageUrl([{ name: 'identity', pre: 'custom', next: 'officeIdentity/index' }])
    common.goRoutePage(identityUrl)
  },

  onRichLinkTap (event) {
    if (this._unloaded) return
    const { href } = event.detail || {}
    if (href) common.goRoutePage(href)
  },

  onShareAppMessage () {
    return { title: '办公服务和权益', path: this.shareUrl }
  },
}))
