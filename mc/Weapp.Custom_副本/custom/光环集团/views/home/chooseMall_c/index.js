import master from '../../../utils/app/master'
import common from '../../../utils/common'
import getDataByTemplate2 from '../../../extra/extraUtils/getDataByTemplate2'
const { requireScope } = require('../../../utils/app/permissionGuard.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')

Page(master.build({
  data: {
    hasLocationAuth: false,
    isForceMode: false,
  },
  onLoad (options = {}) {
    this.setData({ isForceMode: options.force === '1' })
  },
  onShow () {
    this.data.getLocationPromise = null
    this.getConfig()
    // 使用 permissionGuard.requireScope 统一权限守卫
    // checkOnly: 已授权才设 hasLocationAuth=true（距离参与排序），未授权/从未询问都设 false（不获取定位）
    requireScope({
      scene: 'location',
      checkOnly: true,
      action: () => {
        this.setData({ hasLocationAuth: true }, () => {
          this.getMallList()
        })
      },
      deny: () => {
        this.setData({ hasLocationAuth: false }, () => {
          this.getMallList()
        })
      },
    })
  },
  onLocationAuthed (location) {
    this.setData({ hasLocationAuth: true })
    this.data.getLocationPromise = Promise.resolve(location)
    this.getMallList()
  },
  openLocationSetting () {
    // 使用 permissionGuard.requireScope 统一权限守卫
    // 已授权/从未询问→自动获取定位；历史拒绝→弹窗引导去设置页开启
    requireScope({
      scene: 'location',
      action: () => {
        // 获取定位，成功后触发 onLocationAuthed
        // 已授权时 getLocation 直接返回；从未询问时微信自动弹系统首询窗
        getLocationPoint({
          type: 'gcj02',
          isHighAccuracy: true,
          success: (loc) => {
            if (loc && loc.latitude) {
              this.onLocationAuthed(loc)
            }
          },
        })
      },
    })
  },
  getConfig () {
    getDataByTemplate2('chooseMallConfig', 'defaultConfig', ['bg', 'key', 'referer']).then(res => {
      this.setData({
        baseConfig: res?.list?.[0],
      })
    })
  },
  getLocation () {
    if (!this.data.getLocationPromise) {
      this.data.getLocationPromise = new Promise((resolve) => {
        getLocationPoint({
          type: 'gcj02',
          isHighAccuracy: true,
          success (res) {
            resolve(res)
          },
          fail () {
            resolve({})
          },
        })
      })
    }
    return this.data.getLocationPromise
  },
  getMallList () {
    // 未授权时不获取地理位置，距离不参与排序
    const locationTask = this.data.hasLocationAuth ? this.getLocation() : Promise.resolve({})
    Promise.all([getDataByTemplate2('chooseMallConfig', 'cityConfig', ['pinyin', 'latitude', 'longitude']), getDataByTemplate2('chooseMallConfig', 'mallListConfig', ['mallId', 'phone', 'city', 'latitude', 'longitude']), locationTask]).then(([cityListRes,mallListRes, location = {}]) => {
      const cityList = cityListRes.list
      const mallList = mallListRes.list
      mallList.forEach(n => {
        const item = cityList.find(m => n.city === m.name)
        n.mallId = +n.mallId
        n.distance = location.latitude != null && location.longitude != null ? common.getDistance(location.latitude, location.longitude, n.latitude, n.longitude) : 0
        item.children = item.children ? [...item.children, n] : [n]
      })
      cityList.forEach(n => {
        n.distance = location.latitude != null && location.longitude != null ? common.getDistance(location.latitude, location.longitude, n.latitude, n.longitude) : 0
        n.children = n.children.sort((a, b) => a.distance - b.distance)
      })
      const cityListData = cityList.sort((a, b) => a.distance - b.distance)
      const {mallId} = getApp().globalData
      const currentMall = mallList.find(n => n.mallId === mallId )
      this.setData({
        cityList: cityListData,
        cityListData,
        currentMall,
      })
    })

  },
  callTelephone ({currentTarget: {dataset: {item}}}) {
    wx.makePhoneCall({
      phoneNumber: item.phone, 
    })
    
  },
  inputKey (e) {
    this.searchCity(e)
  },
  searchCity ({detail: {value}}) {
    this.setData({
      cityList: this.data.cityListData.filter(n => n.name.includes(value)),
    })
  },
  gcj02ToWGS84 (lng, lat) {
    const x = lng - 0.0065
    const y = lat - 0.006
    const z = Math.sqrt(x * x + y * y) - 0.00002 * Math.sin(y * Math.PI / 180)
    const theta = Math.atan2(y, x) - 0.000003 * Math.cos(x * Math.PI / 180)
    const wgs84Lng = z * Math.cos(theta)
    const wgs84Lat = z * Math.sin(theta)
    return {
      latitude: wgs84Lat,
      longitude: wgs84Lng,
    }
  },
  gotoMall ({currentTarget: {dataset: {item}}}) {
    const location = this.gcj02ToWGS84(item.longitude, item.latitude)
    let endPoint = JSON.stringify({  // 终点
      name: item.name,
      latitude: location.latitude,
      longitude: location.longitude,
    })
    const {key, referer} = this.data.baseConfig
    wx.navigateTo({
      url: `plugin://routePlan/index?key=${key}&referer=${referer}&endPoint=${endPoint}`,
    })
  },
  chooseMall (e) {
    const { mallId} = e.currentTarget.dataset.item
    getApp().globalData.setMallStatus = 1
    getApp().setMallId(mallId)
    common.switchMall(function () {
      const homeUrl = `${getApp().globalData.domain}a/home/${mallId}`
      common.goRoutePage(homeUrl, 'reLaunch') // 跳转回首页
    })
    common.setCookie('selectMallId', mallId)
  },
}))
