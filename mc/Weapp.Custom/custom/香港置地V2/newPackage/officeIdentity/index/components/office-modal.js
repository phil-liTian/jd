import common from '../../../../utils/common'
import { authenticateOfficeIdentity } from '../../../../extra/apis/officeIdentity'
import { clearUserIdentity } from '../../../../extra/apis/userIdentity'

export const officeModal = {
  isCurrentOfficeModal (version, session) {
    return !this._unloaded && this.data.officeModalVisible && version === this._officeModalVersion && session === common.getAuthToken()
  },

  // 弹框尚未展示、正在获取会员资料阶段的校验
  isCurrentOfficePreparing (version, session) {
    return !this._unloaded && version === this._officeModalVersion && session === common.getAuthToken()
  },

  // 复位卡片按钮 loading；若已有更新的打开流程接管，则不覆盖其状态
  stopOfficePreparing (version) {
    if (version === undefined || version === this._officeModalVersion) this.setData({ officePreparing: false })
  },

  async onOfficeTap () {
    const { submitting, loadState, apartmentVerifying, officePreparing, apartmentPreparing } = this.data
    if (this._unloaded || submitting || apartmentVerifying || officePreparing || apartmentPreparing || loadState === 'loading') return
    if (!common.isLogin()) return this.openLogin()
    const session = common.getAuthToken()
    if (this._session !== session || loadState !== 'ready') await this.loadIdentity()
    if (this._unloaded || session !== common.getAuthToken() || this.data.loadState !== 'ready') return
    if (this.data.officeIdentity.authenticated) return this.onOfficeServicesTap()
    if (this.data.officeResult) return
    if (this.data.officeModalVisible && this._officeModalSession === session) return
    if (this.data.apartmentModalVisible || this.data.apartmentResult) this.closeApartmentModal()
    const version = (this._officeModalVersion || 0) + 1
    this._officeModalVersion = version
    this._officeModalSession = session
    // 先拿会员资料再展示弹框：命中页面加载时的预取缓存则立即打开，否则卡片按钮转 loading，拿到后打开
    // 资料获取失败不阻断核验：仍打开弹框并展示错误行（与原行为一致）
    let officeProfile = this.profileCache().get(session)
    let officeModalError = ''
    if (!officeProfile) {
      this.setData({ officePreparing: true })
      try {
        officeProfile = await this.profileCache().load(session)
      } catch (error) {
        if (!this.isCurrentOfficePreparing(version, session)) return this.stopOfficePreparing(version)
        if (this.handleOfficeModalLoginError(error, version, session)) return
        officeProfile = { mobile: '', name: '' }
        officeModalError = error.message || '会员信息获取失败，请重试'
      }
      if (!this.isCurrentOfficePreparing(version, session)) return this.stopOfficePreparing(version)
    }
    this.setData({
      officePreparing: false,
      officeModalVisible: true,
      officeProfile,
      officeModalError,
      officeResult: '',
      officeResultMessage: '',
      errorMessage: '',
    })
  },

  closeOfficeModal () {
    this._officeModalVersion = (this._officeModalVersion || 0) + 1
    this._officeModalSession = null
    if (this.data.submitting) this._requestVersion = (this._requestVersion || 0) + 1
    this.setData({
      officePreparing: false,
      officeModalVisible: false,
      officeProfile: { mobile: '', name: '' },
      officeModalError: '',
      officeResult: '',
      officeResultMessage: '',
      submitting: false,
    })
  },

  handleOfficeModalLoginError (error, version, session) {
    if (error.code !== 'LOGIN_REQUIRED' || this._unloaded || (!this.data.officeModalVisible && !this.data.officePreparing) || version !== this._officeModalVersion) return false
    const currentSession = common.getAuthToken()
    if (currentSession && currentSession !== session) return false
    this.closeOfficeModal()
    this.setData({ loadState: 'loginRequired', officeStatus: '待登录', errorMessage: '' })
    this.openLogin()
    return true
  },

  async onOfficeVerifyTap () {
    const version = this._officeModalVersion
    const session = this._officeModalSession
    const { submitting } = this.data
    if (!this.isCurrentOfficeModal(version, session) || submitting) return
    const requestVersion = (this._requestVersion || 0) + 1
    this._requestVersion = requestVersion
    this._session = session
    this.setData({ submitting: true, officeModalError: '', errorMessage: '' })
    try {
      const officeIdentity = await authenticateOfficeIdentity()
      if (!this.isCurrentOfficeModal(version, session) || !this.isCurrentRequest(requestVersion, session)) return
      clearUserIdentity()
      this.showOfficeResult('success', { officeIdentity, officeStatus: '已认证' })
    } catch (error) {
      if (this.handleOfficeModalLoginError(error, version, session)) return
      if (!this.isCurrentOfficeModal(version, session) || !this.isCurrentRequest(requestVersion, session)) return
      this.showOfficeResult('failure', {
        officeIdentity: { authenticated: false, isAdidasEmployee: false, employeeId: null, name: null },
        officeStatus: '未认证',
        officeResultMessage: error.message || '验证服务暂不可用，请重新认证。',
      })
    }
  },

  showOfficeResult (result, identityData) {
    // 保留本次登录会话用于结果按钮校验，清空表单并使旧资料回调失效
    this._officeModalVersion = (this._officeModalVersion || 0) + 1
    this.setData({
      officeModalVisible: false,
      officeProfile: { mobile: '', name: '' },
      officeModalError: '',
      submitting: false,
      loadState: 'ready',
      officeResult: result,
      officeResultMessage: '',
      ...identityData,
    })
  },

  onOfficeRetryTap () {
    if (this._unloaded || this.data.officeResult !== 'failure') return
    this.closeOfficeModal()
  },

  onOfficeResultHomeTap () {
    if (this._unloaded || !this.data.officeResult) return
    if (this._callbackUrl) {
      common.goRoutePage(this._callbackUrl, 'reLaunch')
      return
    }
    this.closeOfficeModal()
  },

  onOfficeServicesTap () {
    if (this._unloaded || !common.isLogin() || this._session !== common.getAuthToken() || this.data.loadState !== 'ready' || !this.data.officeIdentity.authenticated) return
    return this.goIdentifyBenefits('officeLink')
  },
}
