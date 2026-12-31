import commonBehavior from '../commonBehavior'
import { getTghHomeConfig } from '../../apis/config'

Component({
  behaviors: [commonBehavior],
  properties: {
    IsGrayTheme: {
      type: String,
    },
  },
  data: {
    show: false,
    topImage: '',
    list: [],
    curTit: '',
    curSubtit: '',
    swiperIndex: 0,
  },
  lifetimes: {
    attached () {
      this.loadConfig()
    },
  },
  methods: {
    /* 读取配置中心配置 */
    loadConfig () {
      getTghHomeConfig()
        .then(cfg => {
          const topImage = cfg.topImage || ''
          const rawList = Array.isArray(cfg.swiperList) ? cfg.swiperList : []
          const list = rawList.map(item => ({
            img: item.img || '',
            title: item.title || '',
            subTit: item.subTitle || item.subtile || '',
            url: (item.link && item.link.Url) || '',
          })).filter(item => item.img)
          if (!topImage && !list.length) return
          const curItem = list[0] || {}
          this.setData({
            show: true,
            topImage,
            list,
            curTit: curItem.title || '',
            curSubtit: curItem.subTit || '',
          })
        })
        .catch(err => console.warn('[tghHomeSwip] 配置读取失败', err))
    },
    /* 轮播切换 */
    swiperChange (e) {
      const index = e.detail.current
      const { list } = this.data
      const curItem = list[index] || {}
      this.setData({
        curTit: curItem.title || '',
        curSubtit: curItem.subTit || '',
        swiperIndex: index,
      })
    },
  },
})
