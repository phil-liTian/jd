import commonBehavior from '../commonBehavior'
import { getCustomComponentConfig } from '../../apis/config'
import { getCurrentPosition, filterByOnlineTime, normalizeImageItem, toRpx } from '../../extraUtils/customComponentConfig'

Component({
  behaviors: [commonBehavior],
  properties: {
    /* home 首页 / mall 电商页 / center 个人中心，留空则按当前页面自动识别 */
    position: {
      type: String,
      value: '',
    },
  },
  data: {
    show: false,
    list: [],
    current: 0,
    boxStyle: '',
  },
  lifetimes: {
    attached () {
      this.loadConfig()
    },
  },
  methods: {
    loadConfig () {
      const position = this.data.position || getCurrentPosition()
      if (!position) return
      getCustomComponentConfig()
        .then(cfg => {
          const group = cfg[`${position}Banner`] || {}
          const list = filterByOnlineTime(Array.isArray(group.list) ? group.list : [])
            .map(normalizeImageItem)
            .filter(item => item.src)
          if (!list.length) return
          const width = toRpx(group.width, 686)
          const height = toRpx(group.height, 736)
          this.setData({
            show: true,
            list,
            boxStyle: `width:${width};height:${height};`,
          })
        })
        .catch(err => console.warn('[mc-custom-banner] 配置读取失败', err))
    },
    onSwiperChange (e) {
      this.setData({ current: e.detail.current })
    },
  },
})
