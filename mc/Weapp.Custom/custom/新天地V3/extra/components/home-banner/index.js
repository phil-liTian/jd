import commonBehavior from '../commonBehavior'
import { getHomeConfig } from '../../apis/config'

// 业态 key 到配置字段的映射
const TAB_CONFIG_KEY_MAP = {
  social: 'socialImages',
  office: 'officeImages',
  life:   'lifeImages',
}

Component({
  behaviors: [commonBehavior],
  properties: {
    // 业态类型：social | office | life
    // 对应"新·社交"|"新·办公"|"新·生活"
    tabType: {
      type: String,
      value: 'social',
    },
   
  },
  data: {
    images: [],
    currentIndex: 0,
    dotActiveMap: {},
  },
  observers: {
    // tabType 变化时重新从配置中心拉取
    tabType (tabType) {
      this._loadImages(tabType)
    },
    // images 或 currentIndex 变化时重算 dotActiveMap
    'images, currentIndex' (images, currentIndex) {
      const map = {}
      images.forEach((_, i) => {
        map[String(i)] = i === currentIndex
      })
      this.setData({ dotActiveMap: map })
    },
  },
  lifetimes: {
    attached () {
      this._loadImages(this.properties.tabType)
    },
  },
  methods: {
    _loadImages (tabType) {
      const cfgKey = TAB_CONFIG_KEY_MAP[tabType] || 'socialImages'

      getHomeConfig()
        .then(cfg => {
          const cfgImages = cfg[cfgKey]
          // 配置中心有数据，使用配置数据
          this.setData({ images: cfgImages || [], currentIndex: 0 })
        })
        .catch(err => {
          console.warn('[home-banner] 配置读取失败，使用降级数据', err)
        })
    },

    onSwiperChange (e) {
      this.setData({ currentIndex: e.detail.current })
    },

  
  },
})