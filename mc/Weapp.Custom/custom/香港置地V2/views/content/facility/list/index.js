const { getFacilities } = require('../../../../extra/apis/facility')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    svitems: [],
    facilityType: 'apartment',
    loading: false,
    message: '',
    canRetry: false,
    needLogin: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options = {}) {
    // 无参数时默认公寓，办公入口显式传 type=office；不读取模拟身份。
    const type = options.type || 'apartment'
    this._disposed = false
    this.setData({ facilityType: type })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    // 从详情返回时保留列表；登录状态或账号变化后重新查询。
    const session = common.isLogin() ? common.getAuthToken() : ''
    if (this._facilitySession !== session) this.getdata()
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {
    return this.getdata().then(() => wx.stopPullDownRefresh())
  },

  async getdata () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    const session = this._facilitySession = common.isLogin() ? common.getAuthToken() : ''
    const type = this.data.facilityType
    this.setData({ svitems: [], loading: false, message: '', canRetry: false, needLogin: false })
    if (type !== 'apartment' && type !== 'office') {
      this.setData({ message: '设施类型不正确，请从对应入口进入' })
      return
    }
    if (!common.isLogin()) {
      this.setData({ message: '请登录后查看可用设施', needLogin: true })
      return
    }
    this.setData({ loading: true })
    try {
      const res = await getFacilities(type)
      if (this._disposed || requestId !== this._requestId || session !== (common.isLogin() ? common.getAuthToken() : '')) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        this.setData({
          message: (detail && detail.msg) || (res && res.e) || '设施加载失败，请重试',
          canRetry: true,
        })
        return
      }
      const data = detail.data
      if (!data.verified) {
        this.setData({ message: type === 'office' ? '当前没有有效的办公身份' : '当前没有有效的公寓入住信息' })
        return
      }
      const list = data.facilities
      this.setData({
        svitems: list,
        message: list.length ? '' : (type === 'office' && !data.officeBuildingId
          ? '暂未匹配到所属办公楼栋，请联系工作人员'
          : '暂无可用设施'),
      })
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      const detail = error && error.d
      this.setData({
        message: (error && error.message) || (detail && detail.msg) || (error && error.e) || '设施加载失败，请重试',
        canRetry: true,
      })
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  login () {
    common.goAuthPage(this.pageUrl || '/views/content/facility/list/index?type=' + this.data.facilityType)
  },

  openFacility (event) {
    const item = this.data.svitems[event.currentTarget.dataset.index]
    if (!item) return
    // 契约未提供稳定设施 ID，通过页面事件通道传递本次接口的完整设施内容。
    // 不把富文本放进 URL，也不使用标准服务 ID 请求错误的详情接口。
    wx.navigateTo({
      url: '/views/content/facility/detail/index?type=' + this.data.facilityType,
      success (res) {
        res.eventChannel.emit('facilityData', item)
      },
      fail () {
        common.showToast('页面打开失败，请重试')
      },
    })
  },

}))
