const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getShuttleDetail } = require('../../../extra/apis/shuttle')
const { getCurrentOfficeIdentity } = require('../../../extra/apis/officeIdentity')

Page(master.build({
  data: {
    imagePath: '',
    boardingCardImagePath: '',
  },

  onLoad (options = {}) {
    this._isOffice = String(options.type || '').toLowerCase() === 'office'
  },

  onShow () {
    this.loadShuttle()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  onPullDownRefresh () {
    return this.loadShuttle().then(() => wx.stopPullDownRefresh())
  },

  async loadShuttle () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    this.setData({ imagePath: '', boardingCardImagePath: '' })
    try {
      const [res, officeIdentity] = await Promise.all([
        getShuttleDetail(),
        this._isOffice && common.isLogin()
          ? getCurrentOfficeIdentity().catch(() => null)
          : Promise.resolve(null),
      ])
      if (this._disposed || requestId !== this._requestId) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        throw new Error((detail && detail.msg) || (res && res.e) || '班车服务加载失败，请重试')
      }
      const data = detail.data || {}
      //办公场景区分adidas用户与其他用户班车服务，公寓场景不区分
      const isAdidasEmployee = !!(this._isOffice && officeIdentity && officeIdentity.isAdidasEmployee)
      this.setData({
        imagePath: isAdidasEmployee ? (data.adidasImagePath || '') : (data.imagePath || ''),
        boardingCardImagePath: isAdidasEmployee
          ? (data.adidasBoardingCardImagePath || '')
          : (data.boardingCardImagePath || ''),
      })
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      common.showToast(error.message || (error.d && error.d.msg) || error.e || '班车服务加载失败，请重试')
    }
  },

  onImageError () {
    common.showToast('图片加载失败，请稍后重新进入')
  },
}))
