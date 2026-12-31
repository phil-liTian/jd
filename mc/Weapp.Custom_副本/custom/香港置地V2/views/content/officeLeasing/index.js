const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getOfficeLeasingList } = require('../../../extra/apis/officeLeasing')

// Figma 27179:60281 背景及 27179:60294 完整箭头画布已导出、上传验证。
const BACKGROUND_IMAGE = 'https://i1.mallcoo.cn/sp_mall/8febx746-972a-4852-a7db-8c9a11b9f698.png'
const BUILDING_ARROW = 'https://i1.mallcoo.cn/sp_mall/89e8x834-09f5-49d6-8ded-255e6439bfd7.svg'

Page(master.build({
  data: {
    backgroundImage: BACKGROUND_IMAGE,
    buildingArrow: BUILDING_ARROW,
    rows: [],
    loading: false,
    message: '',
    canRetry: false,
  },

  onLoad () {
    // 仅首次进入加载楼栋，从详情返回时保留列表和滚动位置。
    this.loadBuildings()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
  },

  onPullDownRefresh () {
    return this.loadBuildings().then(() => wx.stopPullDownRefresh())
  },

  async loadBuildings () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    // 刷新（下拉/重试）时保留已展示的列表，不进入 loading 态，避免楼栋区域闪动
    const hasRendered = this.data.rows.length > 0
    const refreshPatch = { canRetry: false }
    if (!hasRendered) {
      refreshPatch.loading = true
      refreshPatch.message = ''
    }
    this.setData(refreshPatch)
    try {
      const res = await getOfficeLeasingList()
      if (this._disposed || requestId !== this._requestId) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        this.applyLoadError(hasRendered, (detail && detail.msg) || (res && res.e) || '办公租赁加载失败，请重试')
        return
      }
      const list = detail.data
      // 接口固定顺序对应图上 1–12；每行 3 栋，不按名称重新排序。
      // nameEn 由后台配置，未配置时不翻译、不回退中文。
      const buildings = list.map((item, index) => ({
        ...item,
        nameEn: typeof item.nameEn === 'string' ? item.nameEn : '',
        number: index + 1,
      }))
      const rows = []
      for (let index = 0; index < buildings.length; index += 3) {
        rows.push(buildings.slice(index, index + 3))
      }
      const message = list.length ? '' : '暂无办公租赁信息'
      // 数据未变化时不 setData，避免列表无意义重渲染
      const patch = {}
      if (JSON.stringify(rows) !== JSON.stringify(this.data.rows)) patch.rows = rows
      if (message !== this.data.message) patch.message = message
      if (Object.keys(patch).length) this.setData(patch)
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      const detail = error && error.d
      this.applyLoadError(hasRendered, (error && error.message) || (detail && detail.msg) || (error && error.e) || '办公租赁加载失败，请重试')
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  // 首屏无数据时展示错误文案与重试按钮；已有列表时仅提示，不清空页面
  applyLoadError (hasRendered, message) {
    if (hasRendered) {
      common.showToast(message)
      return
    }
    this.setData({ message, canRetry: true })
  },

  openBuilding (event) {
    const { column, row } = event.currentTarget.dataset
    const item = (this.data.rows[row] || [])[column]
    // 关闭项可能保留历史链接，不能用 URL 判断是否开放。
    if (!item || item.enabled !== true) return
    const url = item.url.trim()
    if (!url) {
      common.showToast('该楼栋暂未配置链接')
      return
    }
    const showError = () => common.showToast('页面打开失败，请重试')
    if (/^\/(?:pages|views|custom|newPackage)\//.test(url)) {
      wx.navigateTo({ url, fail: showError })
      return
    }
    try {
      const result = common.goRoutePage(url, 'navigateTo', false, false)
      if (result && typeof result.catch === 'function') result.catch(showError)
    } catch (error) {
      showError()
    }
  },
}))
