import { getCurrentApartmentIdentity } from '../../../../extra/apis/officeIdentity'

const master = require('../../../../utils/app/master')
const common = require('../../../../utils/common')

// Figma 25735:64879 / 25735:64915 固定素材（在线管家图标）
const BUTLER_ICON = 'https://i1.mallcoo.cn/sp_mall/8bfevb6a-e64d-4b2d-ba63-21d13e945455.png'

// 两种展示状态由 apartmentResident/getIdentity 返回的 relations[0].butlerPageEnabled 决定
const BUTLER_DESCRIPTION = {
  enabled: '我们为客人提供在线管家服务。如有需要，请联系前台',
  disabled: '该功能目前属于试运营阶段，暂未开放。',
}

Page(master.build({
  data: {
    butlerIcon: BUTLER_ICON,
    description: '',
  },

  onLoad () {
    const { domain, mallId } = getApp().globalData
    this.pageUrl = `${domain}a/custom/${mallId}/service/butler`
  },

  onShow () {
    // 每次回到页面重新读取：登录返回、身份变化后都能拿到最新状态
    return this.loadIdentity()
  },

  onHide () {
    this.requestSeq = (this.requestSeq || 0) + 1
  },

  onUnload () {
    this.disposed = true
    this.requestSeq = (this.requestSeq || 0) + 1
  },

  async loadIdentity () {
    const requestSeq = this.requestSeq = (this.requestSeq || 0) + 1
    const session = common.getAuthToken()
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    try {
      const identity = await getCurrentApartmentIdentity()
      // 页面已隐藏 / 卸载，或登录态已变化（切号）时丢弃过期结果
      if (this.disposed || requestSeq !== this.requestSeq || session !== common.getAuthToken()) return
      this.setData({
        description: identity.butlerPageEnabled ? BUTLER_DESCRIPTION.enabled : BUTLER_DESCRIPTION.disabled,
      })
    } catch (error) {
      if (this.disposed || requestSeq !== this.requestSeq || session !== common.getAuthToken()) return
      // Case3：非授权用户（接口返回业务错误）点击后报错，提示后端返回的信息
      wx.showToast({ title: error.message || '请求失败，请重试', icon: 'none' })
    }
  },
}))
