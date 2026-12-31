import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getCurrentOfficeIdentity, getCurrentApartmentIdentity } from '../../../extra/apis/officeIdentity'
import { getIdentifyBenefitsConfig } from '../../../extra/apis/config'
import { clearUserIdentity } from '../../../extra/apis/userIdentity'
import { assets } from './index.config'
import { officeModal } from './components/office-modal'
import { verifyApartmentIdentity } from './components/apartment-modal'
import { createIdentityProfileCache } from './components/identity-modal'

function formatApartmentRelations (relations) {
  if (!Array.isArray(relations)) return []
  return relations.map((item, index) => {
    const dates = []
    if (item.arrivalDate) dates.push(`入住 ${item.arrivalDate}`)
    if (item.departureDate) dates.push(`离店 ${item.departureDate}`)
    return {
      ...item,
      key: `${item.residentId || item.apartmentBrandId || item.apartmentId || 'relation'}-${index}`,
      title: item.apartmentBrandName || item.apartmentName || '公寓入住关系',
      roomText: item.roomNumber ? `房间 ${item.roomNumber}` : '房间号待补充',
      residentTypeText: item.residentType === 'owner' ? '户主' : (item.residentType === 'companion' ? '同住人' : '住客'),
      dateText: dates.join(' · '),
    }
  })
}

// 会员资料缓存：办公 / 公寓弹框共用，按登录会话隔离
function profileCache () {
  if (!this._profileCache) this._profileCache = createIdentityProfileCache()
  return this._profileCache
}

Page(master.build({
  ...officeModal,
  profileCache,
  data: {
    assets,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    officeIdentity: { authenticated: false, isAdidasEmployee: false, employeeId: null, name: null },
    apartmentIdentity: { verified: false, relations: [] },
    apartmentRelations: [],
    loadState: 'loading',
    apartmentLoadError: false,
    officeStatus: '查询中',
    apartmentStatus: '查询中',
    errorMessage: '',
    submitting: false,
    officeModalVisible: false,
    officeProfile: { mobile: '', name: '' },
    officePreparing: false,
    officeModalError: '',
    officeResult: '',
    officeResultMessage: '',
    apartmentModalVisible: false,
    apartmentProfile: { mobile: '', name: '' },
    apartmentPreparing: false,
    apartmentVerifying: false,
    apartmentResult: '',
    apartmentResultMessage: '',
    apartmentAuthenticated: false,
  },

  onLoad (options = {}) {
    this._unloaded = false
    // 首次进入由 onLoad 加载数据（带 loading）；紧随其后的首次 onShow 不重复请求
    this._skipNextShowLoad = true
    const callbackUrl = typeof options.cb === 'string' ? options.cb : ''
    if (/^(https?:\/\/|\/)/i.test(callbackUrl)) {
      this._callbackUrl = callbackUrl
    } else {
      try {
        this._callbackUrl = callbackUrl ? decodeURIComponent(callbackUrl) : ''
      } catch (error) {
        this._callbackUrl = callbackUrl
      }
    }
    return this.loadIdentity()
  },

  onShow () {
    if ((this.data.officeModalVisible || this.data.officeResult) && this._officeModalSession !== common.getAuthToken()) this.closeOfficeModal()
    if ((this.data.apartmentModalVisible || this.data.apartmentResult) && this._apartmentSession !== common.getAuthToken()) this.closeApartmentModal()
    if (this.data.apartmentAuthenticated && this._apartmentAuthenticatedSession !== common.getAuthToken()) {
      this._apartmentAuthenticatedSession = null
      this.setData({ apartmentAuthenticated: false, apartmentIdentity: { verified: false, relations: [] }, apartmentRelations: [] })
    }
    if (this._skipNextShowLoad) {
      this._skipNextShowLoad = false
      return
    }
    if (this._unloaded || ((this.data.officeModalVisible || this.data.officeResult) && this._officeModalSession === common.getAuthToken()) || (this.data.submitting && this._session === common.getAuthToken())) return
    // 回退/熄屏点亮回到页面：已有数据时静默刷新，不展示 loading；未登录或上次失败时仍走完整加载
    return this.loadIdentity({ silent: this.data.loadState === 'ready' && common.isLogin() })
  },

  onUnload () {
    this.closeOfficeModal()
    this.closeApartmentModal()
    this._unloaded = true
    this._requestVersion = (this._requestVersion || 0) + 1
    this._session = null
  },

  getIdentityPageUrl () {
    return getPageUrl([{ name: 'identity', pre: 'custom', next: 'officeIdentity/index' }]).identityUrl
  },

  openLogin () {
    common.goAuthPage(this.getIdentityPageUrl())
  },

  isCurrentRequest (version, session) {
    return !this._unloaded && version === this._requestVersion && common.getAuthToken() === session
  },

  // silent：静默刷新，保留已展示的身份数据与状态文案，不切换为 loading
  async loadIdentity ({ silent = false } = {}) {
    if (this._unloaded) return
    const version = (this._requestVersion || 0) + 1
    this._requestVersion = version
    const session = common.getAuthToken()
    this._session = session
    const isLogin = common.isLogin()
    silent = silent && isLogin && this.data.loadState === 'ready'
    this.setData({
      officeIdentity: silent ? this.data.officeIdentity : { authenticated: false, isAdidasEmployee: false, employeeId: null, name: null },
      apartmentIdentity: silent ? this.data.apartmentIdentity : { verified: false, relations: [] },
      apartmentRelations: silent ? this.data.apartmentRelations : [],
      loadState: silent ? 'ready' : (isLogin ? 'loading' : 'loginRequired'),
      officeStatus: silent ? this.data.officeStatus : (isLogin ? '查询中' : '待登录'),
      apartmentStatus: silent ? this.data.apartmentStatus : (isLogin ? '查询中' : '待登录'),
      apartmentAuthenticated: silent ? this.data.apartmentAuthenticated : false,
      apartmentLoadError: false,
      errorMessage: '',
      submitting: false,
    })
    if (!isLogin) return this.openLogin()
    // 与身份接口并行预取弹框会员资料；失败不影响页面，弹框打开时会按需重试
    this.profileCache().load(session).catch(() => null)
    const results = await Promise.all([
      getCurrentOfficeIdentity().then(data => ({ data })).catch(error => ({ error })),
      getCurrentApartmentIdentity().then(data => ({ data })).catch(error => ({ error })),
    ])
    if (this._unloaded || version !== this._requestVersion) return
    const loginResult = results.find(item => item.error && item.error.code === 'LOGIN_REQUIRED')
    if (loginResult && !common.isLogin()) {
      this.handleRequestError(loginResult.error, version, session)
      return
    }
    if (!this.isCurrentRequest(version, session)) return
    const officeResult = results[0]
    const apartmentResult = results[1]
    if (officeResult.error && apartmentResult.error) {
      this.handleRequestError(officeResult.error, version, session)
      return
    }
    const officeIdentity = officeResult.data || { authenticated: false, isAdidasEmployee: false, employeeId: null, name: null }
    const apartmentIdentity = apartmentResult.data || { verified: false, relations: [] }
    this._apartmentAuthenticatedSession = apartmentIdentity.verified ? session : null
    const errorMessage = (officeResult.error || apartmentResult.error) ? '部分身份状态查询失败，请稍后重试' : ''
    this.setData({
      officeIdentity,
      apartmentIdentity,
      apartmentRelations: formatApartmentRelations(apartmentIdentity.relations),
      apartmentAuthenticated: apartmentIdentity.verified,
      apartmentLoadError: !!apartmentResult.error,
      loadState: 'ready',
      officeStatus: officeResult.error ? '查询失败' : (officeIdentity.authenticated ? '已认证' : '未认证'),
      apartmentStatus: apartmentResult.error ? '查询失败' : (apartmentIdentity.verified ? '已认证' : '未认证'),
      errorMessage,
    })
    if (errorMessage) common.showToast(errorMessage)
  },

  handleRequestError (error, version, session) {
    if (this._unloaded || version !== this._requestVersion) return
    const currentSession = common.getAuthToken()
    if (currentSession && currentSession !== session) return
    if (error.code === 'LOGIN_REQUIRED') {
      this.setData({ loadState: 'loginRequired', officeStatus: '待登录', apartmentStatus: '待登录', submitting: false, errorMessage: '' })
      this.openLogin()
      return
    }
    if (currentSession !== session) return
    const errorMessage = error.message || '认证失败，请重试'
    this.setData({
      loadState: 'error',
      officeStatus: '待查询',
      apartmentStatus: '待查询',
      submitting: false,
      apartmentLoadError: true,
      errorMessage,
    })
    common.showToast(errorMessage)
  },

  isCurrentApartmentModal (version, session) {
    return !this._unloaded && this.data.apartmentModalVisible && version === this._apartmentVersion && session === common.getAuthToken()
  },

  // 弹框尚未展示、正在获取会员资料阶段的校验
  isCurrentApartmentPreparing (version, session) {
    return !this._unloaded && version === this._apartmentVersion && session === common.getAuthToken()
  },

  // 复位卡片按钮 loading；若已有更新的打开流程接管，则不覆盖其状态
  stopApartmentPreparing (version) {
    if (version === undefined || version === this._apartmentVersion) this.setData({ apartmentPreparing: false })
  },

  async onApartmentTap () {
    const { submitting, loadState, officePreparing, apartmentPreparing } = this.data
    if (this._unloaded || submitting || officePreparing || apartmentPreparing || loadState === 'loading') return
    if (this.data.officeModalVisible || this.data.officeResult) this.closeOfficeModal()
    if (!common.isLogin()) return this.openLogin()
    const session = common.getAuthToken()
    if (this._session !== session || this.data.loadState !== 'ready' || this.data.apartmentLoadError) await this.loadIdentity()
    if (this._unloaded || session !== common.getAuthToken() || this.data.loadState !== 'ready' || this.data.apartmentLoadError) return
    if (this.data.apartmentAuthenticated && this._apartmentAuthenticatedSession === session) return this.onApartmentServicesTap()
    if (this.data.apartmentModalVisible && this._apartmentSession === session) return
    const version = (this._apartmentVersion || 0) + 1
    this._apartmentVersion = version
    this._apartmentSession = session
    // 先拿会员资料再展示弹框：命中页面加载时的预取缓存则立即打开，否则卡片按钮转 loading，拿到后打开
    let apartmentProfile = this.profileCache().get(session)
    if (!apartmentProfile) {
      this.setData({ apartmentPreparing: true })
      try {
        apartmentProfile = await this.profileCache().load(session)
      } catch (error) {
        if (!this.isCurrentApartmentPreparing(version, session)) return this.stopApartmentPreparing(version)
        if (this.handleApartmentLoginError(error, version, session)) return
        // 资料获取失败不阻断核验：toast 后仍打开弹框（字段显示"—"），与原行为一致
        common.showToast(error.message || '会员信息获取失败，请重试')
        apartmentProfile = { mobile: '', name: '' }
      }
      if (!this.isCurrentApartmentPreparing(version, session)) return this.stopApartmentPreparing(version)
    }
    this.setData({
      apartmentPreparing: false,
      apartmentModalVisible: true,
      apartmentProfile,
      apartmentVerifying: false,
      apartmentResult: '',
      apartmentResultMessage: '',
    })
  },

  closeApartmentModal () {
    this._apartmentVersion = (this._apartmentVersion || 0) + 1
    this._apartmentSession = null
    this.setData({
      apartmentPreparing: false,
      apartmentModalVisible: false,
      apartmentProfile: { mobile: '', name: '' },
      apartmentVerifying: false,
      apartmentResult: '',
      apartmentResultMessage: '',
    })
  },

  handleApartmentLoginError (error, version, session) {
    if (error.code !== 'LOGIN_REQUIRED' || this._unloaded || (!this.data.apartmentModalVisible && !this.data.apartmentPreparing) || version !== this._apartmentVersion) return false
    const currentSession = common.getAuthToken()
    if (currentSession && currentSession !== session) return false
    this.closeApartmentModal()
    this.openLogin()
    return true
  },

  requestApartmentVerification () {
    return verifyApartmentIdentity()
  },

  async onApartmentVerifyTap () {
    const version = this._apartmentVersion
    const session = this._apartmentSession
    if (!this.isCurrentApartmentModal(version, session) || this.data.apartmentVerifying) return
    this.setData({ apartmentVerifying: true })
    try {
      const result = await this.requestApartmentVerification()
      if (!this.isCurrentApartmentModal(version, session)) return
      if (!result || typeof result.authenticated !== 'boolean') throw new Error('认证结果返回异常，请重新认证。')
      if (result.authenticated) clearUserIdentity()
      this._apartmentAuthenticatedSession = result.authenticated ? session : null
      this.setData({
        apartmentAuthenticated: result.authenticated,
        apartmentIdentity: { verified: result.authenticated, relations: result.relations || [] },
        apartmentRelations: formatApartmentRelations(result.relations),
        apartmentStatus: result.authenticated ? '已认证' : '未认证',
        apartmentResult: result.authenticated ? 'success' : 'failure',
        apartmentResultMessage: '',
      })
    } catch (error) {
      if (this.handleApartmentLoginError(error, version, session)) return
      if (!this.isCurrentApartmentModal(version, session)) return
      this._apartmentAuthenticatedSession = null
      this.setData({
        apartmentAuthenticated: false,
        apartmentIdentity: { verified: false, relations: [] },
        apartmentRelations: [],
        apartmentStatus: '未认证',
        apartmentResult: 'failure',
        apartmentResultMessage: error.message || '验证服务暂不可用，请重新认证。',
      })
    } finally {
      if (this.isCurrentApartmentModal(version, session)) {
        // 结果弹框替换表单；本次手机号、姓名不保存
        this.setData({
          apartmentModalVisible: false,
          apartmentVerifying: false,
          apartmentProfile: { mobile: '', name: '' },
        })
      }
    }
  },

  onApartmentRetryTap () {
    if (this._unloaded || this.data.apartmentResult !== 'failure') return
    this.closeApartmentModal()
  },

  onApartmentResultHomeTap () {
    if (this._unloaded || !this.data.apartmentResult) return
    if (this._callbackUrl) {
      common.goRoutePage(this._callbackUrl, 'reLaunch')
      return
    }
    this.closeApartmentModal()
  },

  async goIdentifyBenefits (linkKey) {
    if (this._benefitsNavigating) return
    this._benefitsNavigating = true
    try {
      const config = await getIdentifyBenefitsConfig(getApp().globalData.mallId)
      if (this._unloaded) return
      const link = config && config[linkKey]
      if (!link) {
        common.showToast('权益链接暂未配置')
        return
      }
      this.closeApartmentModal()
      this.closeOfficeModal()
      common.goRoutePage(link)
    } finally {
      setTimeout(() => {
        this._benefitsNavigating = false
      }, 1000)
    }
  },

  onApartmentServicesTap () {
    if (this._unloaded || !this.data.apartmentAuthenticated || this._apartmentAuthenticatedSession !== common.getAuthToken()) return
    return this.goIdentifyBenefits('apartmentLink')
  },


  onShareAppMessage () {
    return { title: '身份认证', path: this.shareUrl }
  },
}))
