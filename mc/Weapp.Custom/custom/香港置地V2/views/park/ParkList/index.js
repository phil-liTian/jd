import master from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { getParkExtendList } from '../../../extra/apis/park.js'

const util = require('../utils/util.js')

Page(
  master.build({
    data: {
      headTitle: '车场列表',
      parkList: [],
      loading: false,
      loaded: false,
      parkName: '',
      // eslint-disable-next-line camelcase
      _st_data: {
        _cp: 'park/list',
        _tit: '车场列表',
      },
    },

    onLoad (options) {
      this.setData({
        parkName: options.ParkName ? decodeURIComponent(options.ParkName) : '',
      })
      this.loadParkList()
    },

    onPullDownRefresh () {
      this.loadParkList(true)
    },

    normalizeCount (value) {
      return value === null || value === undefined ? '--' : value
    },

    normalizePark (item, indexMap) {
      let remainCount = item.RemainCount

      // GetParkExtendList 的剩余车位为 0 时，用 IndexList 的实时剩余车位补偿（按 ParkCode 匹配）
      if (indexMap && this.isRemainZero(item.RemainCount)) {
        const indexItem = indexMap[this.trimKey(item.ParkCode)]
        if (indexItem && indexItem.RemainCount !== null && indexItem.RemainCount !== undefined) {
          remainCount = indexItem.RemainCount
        }
      }

      return {
        ...item,
        RemainCount: remainCount,
        TotalCountText: this.normalizeCount(item.TotalCount),
        RemainCountText: this.normalizeCount(remainCount),
        isFull: remainCount !== null && remainCount !== undefined && Number(remainCount) <= 0,
      }
    },

    isRemainZero (value) {
      return value !== null && value !== undefined && Number(value) === 0
    },

    trimKey (value) {
      return value === null || value === undefined ? '' : String(value).trim()
    },

    buildIndexMap (indexList) {
      const map = {}
      const list = Array.isArray(indexList) ? indexList : []
      list.forEach(item => {
        const key = this.trimKey(item && item.ParkCode)
        if (key && !map[key]) map[key] = item
      })
      return map
    },

    getIndexList () {
      return util
        .invokeAPI_Util(util.apiPrefix('/Park/IndexList'), {
          mallID: getApp().globalData.mallId,
        })
        .then(res => {
          if (res === null || res === undefined || res.m !== 1 || !Array.isArray(res.d)) return []
          return res.d
        })
        .catch(() => [])
    },

    async loadParkList (isRefresh = false) {
      if (this.data.loading) return

      const { parkName } = this.data
      const postData = parkName ? { ParkName: parkName } : {}
      this.setData({ loading: true })

      try {
        const [res, indexList] = await Promise.all([
          getParkExtendList(postData),
          this.getIndexList(),
        ])
        const bizResult = res && res.d ? res.d : res
        const list = Array.isArray(bizResult && bizResult.data)
          ? bizResult.data
          : Array.isArray(bizResult)
            ? bizResult
            : []

        // GetParkExtendList 的剩余车位存在 0 时，用 IndexList 的实时剩余车位补偿
        const hasRemainZero = list.some(item => this.isRemainZero(item.RemainCount))
        const indexMap = hasRemainZero ? this.buildIndexMap(indexList) : null

        this.setData({
          parkList: list.map(item => this.normalizePark(item, indexMap)),
          loaded: true,
        })
      } catch (error) {
        this.setData({ loaded: true })
        wx.showToast({
          title: error && (error.e || error.message || error.errMsg) || '停车场列表加载失败',
          icon: 'none',
        })
      } finally {
        this.setData({ loading: false })
        if (isRefresh) wx.stopPullDownRefresh()
      }
    },

    /**
     * 点击车场卡片：返回停车缴费主页面，并由主页面 onShow 按 pid 切换到该车场
     * pid 须为主页面 IndexList 使用的车场 ID（非 ParkCode）
     */
    handleGoParkHome (e) {
      const item = e.currentTarget.dataset.item || {}
      const pid = item.ParkCode
      const pages = getCurrentPages()
      const prevPage = pages[pages.length - 2]

      if (prevPage && `${prevPage.route || ''}`.indexOf('park/index') > -1) {
        if (pid) prevPage.setData({ pid })
        wx.navigateBack()
        return
      }

      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/parking/${mallId}${pid ? `?pid=${pid}` : ''}`
      common.goRoutePage(url, 'redirectTo')
    },

    handleNavigate (e) {
      const { item } = e.currentTarget.dataset
      const latitude = Number(item.Latitude)
      const longitude = Number(item.Longitude)

      if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) {
        wx.showToast({
          title: '该停车场暂未配置导航位置',
          icon: 'none',
        })
        return
      }

      // 使用 gcj02 国测局坐标系
      wx.openLocation({
        latitude,
        longitude,
        name: item.ParkName || '停车场',
        address: item.Address || '',
        scale: 18,
      })
    },
  })
)
