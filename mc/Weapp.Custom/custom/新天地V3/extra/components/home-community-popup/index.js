import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getCommunityMapConfig } from '../../apis/config'

// 配置中心存 commercialItems/residentialItems/officeItems 三个固定字段，
// C端读取后通过 buildGroups 转为 groups 渲染格式
function buildGroups (c) {
  return [
    { type: '商业', items: c.commercialItems || [] },
    { type: '住宅', items: c.residentialItems || [] },
    { type: '办公', items: c.officeItems || [] },
  ]
}

// 读取状态栏 + 微信胶囊位置，用于让弹窗标题与胶囊上下居中
function getMenuInfo () {
  const app = getApp && getApp()
  const statusBarHeight = (app && app.globalData && app.globalData.statusBarHeight) || 0
  let menuTop = 0
  let menuHeight = 32 // 兜底 px
  if (typeof wx !== 'undefined' && wx.getMenuButtonBoundingClientRect) {
    const info = wx.getMenuButtonBoundingClientRect()
    if (info && info.height) {
      menuTop = info.top
      menuHeight = info.height
    }
  }
  return { statusBarHeight, menuTop, menuHeight }
}

Component({
  behaviors: [commonBehavior],
  properties: {
    // 由父级 page 控制显示
    show: {
      type: Boolean,
      value: false,
    },
    // 由父级传入 location 图标
    locationIcon: { type: String, value: '' },
    // 当前选中的商场名（用于卡片「目前您在 XXX」）
    locationName: { type: String, value: '' },
  },
  data: {
    currentCityId: '',
    currentCityName: '',
    // 商场列表数据（从配置中心读取）
    communityList: [],
    statusBarHeight: 0,
    menuTop: 0,
    menuHeight: 32,
  },
  lifetimes: {
    attached () {
      this.applyMenuInfo()
    },
  },
  observers: {
    'show' (val) {
      if (val) {
        this.applyMenuInfo()
        // 弹窗打开时，若 app 中无经纬度则主动获取
        const app = getApp && getApp()
        const loc = app && app.globalData && app.globalData.location
        if (!loc || !loc.latitude || !loc.longitude) {
          common.getLocation({
            type: 'wgs84',
            compFunc: (res) => {
              if (res.errMsg === 'getLocation:ok') {
                app.globalData.location = app.globalData.location || {}
                app.globalData.location.latitude = res.latitude
                app.globalData.location.longitude = res.longitude
              }
              this._fetchCommunityMap()
            },
          })
        } else {
          this._fetchCommunityMap()
        }
      }
    },
  },
  methods: {
    applyMenuInfo () {
      const menu = getMenuInfo()
      this.setData({ ...menu })
    },
    /**
     * 从配置中心读取社区地图数据，构建 communityList
     * 配置中心数据格式：{ communityList: [{ name, mallId, decoImg, latitude, longitude, commercialItems, residentialItems, officeItems }] }
     * 降级策略：请求失败时 communityList 为空，弹窗显示空态
     */
    _fetchCommunityMap () {
      getCommunityMapConfig().then(result => {
        const rawList = result && result.communityList
        if (!rawList || !rawList.length) return

        const app = getApp && getApp().globalData
        const currentMallId = String(app.mallId)
        const userLoc = (app && app.location) || {}

        // 将配置中心 communityList 数组转为渲染格式（同时计算距离、匹配当前商场）
        let currentCity = null
        const communityList = rawList.map(item => {
          const groups = buildGroups(item)
          const c = {
            id: String(item.mallId),
            name: item.name || '',
            mallId: item.mallId,
            decoImg: item.decoImg || '',
            latitude: item.latitude,
            longitude: item.longitude,
            groups: groups.map(g => ({ type: g.type, first: (g.items[0] || {}).name || '' })),
            fullGroups: groups,
          }
          if (userLoc.latitude && userLoc.longitude) {
            c._distance = common.getDistance(userLoc.latitude, userLoc.longitude, c.latitude, c.longitude)
          }
          if (String(c.mallId) === currentMallId) {
            currentCity = c
          }
          return c
        })

        // 按离用户距离从近到远排序
        if (userLoc.latitude && userLoc.longitude) {
          communityList.sort((a, b) => (a._distance || 0) - (b._distance || 0))
        }
        this.setData({
          currentCityId: currentMallId,
          currentCityName: this.properties.locationName || (currentCity && currentCity.name) || '',
          communityList,
        })
      }).catch(() => { /* 降级：communityList 为空 */ })
    },
    onClose () {
      this.triggerEvent('close')
    },

    onSelectMall (e) {
      const { mallId } = e.currentTarget.dataset || {}
      if (!mallId) return
      const currentMallId = getApp && getApp().globalData && getApp().globalData.mallId
      // 若点击的是当前商场，仅关闭弹窗
      if (String(mallId) === String(currentMallId)) {
        this.triggerEvent('close')
        return
      }
      // 切换商场：setMallId → switchMall → 回到首页
      getApp().setMallId(mallId)
      common.switchMall.call(this, () => {
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      }, getApp().globalData.homePageUrl)
      common.setCookie('selectMallId', mallId)
    },
    // 禁止弹窗内 touchmove 透传页面滚动 / 阻止冒泡到 mask
    onNoop () {
      // no-op
    },
  },
})