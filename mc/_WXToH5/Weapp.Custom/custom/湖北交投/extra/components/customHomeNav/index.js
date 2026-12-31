import commonBehavior from '../commonBehavior.js'
import { getCachedLocation } from '../../extraUtils/getLocation'
import { location } from '../../apis/hbjt.js'
import { frontBaseUrl } from '../../apis/apiConfig.js'

// 定位失败时的兜底城市
const defaultCityInfo = {
  province: '湖北省',
  city: '武汉市',
  adcode: 420100,
}

Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer (val) {
        const conf = val && val.homeNav
        if (!conf) {
          return
        }
        const { brandName, posIcon, logoIcon } = conf
        this.setData({
          brandName: brandName || this.data.brandName,
          posIcon: posIcon || this.data.posIcon,
          logoIcon: logoIcon || this.data.logoIcon,
        })
      },
    },
  },
  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      // 获取微信胶囊按钮位置，计算导航栏上下居中对齐
      let navMarginTop = 7 // 兜底：状态栏与胶囊间距
      let navHeight = 32 // 兜底：胶囊高度
      try {
        const menuBtn = wx.getMenuButtonBoundingClientRect()
        if (menuBtn && menuBtn.top) {
          navMarginTop = menuBtn.top - statusBarHeight
          navHeight = menuBtn.height
        }
      } catch (e) {}
      return {
        statusBarHeight,
        navMarginTop,
        navHeight,
        cityInfo: defaultCityInfo,
      }
    })(),
    // 品牌名
    brandName: '楚小驿',
    // 默认素材（配置中心可覆盖）
    posIcon: 'https://i1.chudy.cn/sp_mall/8eddf51d-561f-40ba-bc71-790866ea3850.png',
    logoIcon: 'https://i1.chudy.cn/sp_mall/8dd3f1ac-4db6-4616-b49d-2afc3c2988f0.png',
  },
  ready () {
    this.getLocation()
  },
  methods: {
    setCity (cityInfo) {
      this.setData({
        cityInfo: cityInfo || defaultCityInfo,
      })
      this.triggerEvent('cityInfo', cityInfo || defaultCityInfo)
    },
    getLocation () {
      getCachedLocation().then(res => {
        const { latitude: lat, longitude: lng } = res
        location({ lat, lng }).then(res => {
          if (res.d.bizCode !== 1) {
            this.setCity()
            return
          }
          const { data } = res.d
          this.setCity(data.province !== '湖北省' ? null : { ...data, lat, lng })
        }).catch(() => {
          this.setCity()
        })
      }).catch(() => {
        this.setCity()
      })
    },
    onCityTap () {
      const { domain, mallId } = getApp().globalData
      const { lat, lng } = this.data.cityInfo
      wx.navigateTo({
        url: `/views/web/index?url=${encodeURIComponent(`${domain}${frontBaseUrl}/routerPlanner/serviceList?code=service&mallId=${mallId}&lat=${lat || ''}&lng=${lng || ''}`)}`,
      })
    },
  },
})
