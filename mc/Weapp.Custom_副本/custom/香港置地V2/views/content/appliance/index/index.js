const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { getApplianceBrands } = require('../../../../extra/apis/appliance')

Page(master.build({
  data: {
    brands: [],
    loading: false,
    message: '',
    canRetry: false,
  },

  onLoad () {
    this.loadBrands()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  onPullDownRefresh () {
    return this.loadBrands().then(() => wx.stopPullDownRefresh())
  },

  async loadBrands () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    this.setData({ loading: true, brands: [], message: '', canRetry: false })
    try {
      const res = await getApplianceBrands()
      if (this._disposed || requestId !== this._requestId) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        throw new Error((detail && detail.msg) || (res && res.e) || '公寓加载失败，请重试')
      }
      const brands = detail.data.filter(item => item.entryImage)
      this.setData({ brands, message: brands.length ? '' : '暂无公寓电器入口' })
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      this.setData({
        message: error.message || (error.d && error.d.msg) || error.e || '公寓加载失败，请重试',
        canRetry: true,
      })
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  openBrand (event) {
    const item = this.data.brands[event.currentTarget.dataset.index]
    if (!item) return
    wx.navigateTo({
      url: `/views/content/appliance/list/index?apartmentBrandId=${encodeURIComponent(item.apartmentBrandId)}`,
      fail () { common.showToast('页面打开失败，请重试') },
    })
  },
}))
