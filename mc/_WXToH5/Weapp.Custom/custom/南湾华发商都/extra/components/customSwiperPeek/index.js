import commonBehavior from '../commonBehavior'
import { getSwiperPeekConfig } from '../../apis/config'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
    },
    ua_page: {
      type: String,
    },
  },
  data: {
    list: [],
    current: 0,
    showCurrent: 0,
    bgImage: '',
  },
  lifetimes: {
    attached () {
      this.loadConfig()
    },
  },
  methods: {
    swiperChange (e) {
      this.setData({
        showCurrent: e.detail.current,
        current: e.detail.current,
      })
    },
    loadConfig () {
      getSwiperPeekConfig().then(cfg => {
        const sourceList = this.data.ua_page === 'home' ? cfg.homeSwiperList : cfg.swiperList
        const rawList = Array.isArray(sourceList) ? sourceList : []
      
        const list = rawList.map(item => ({
          ...item,
          url: item.photoLink?.Url,
          imageUrl: item.photo || item.imageUrl || '',
        }))
        this.setData({
          list,
          bgImage: this.data.ua_page === 'home' ?  cfg.homeSwiperBgImage  : cfg.swiperBgImage || '',
        })
      }).catch(err => {
        console.warn('[customSwiperPeek] 配置读取失败', err)
      })
    },
  },
})
