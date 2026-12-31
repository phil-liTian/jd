import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getHomeConfig, HOME_KEYS } from '../../../apis/homeConfig'
import { EXPLORE_ICONS } from '../../../config/homeConstants'

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  data: {
    show: false,
    list: [],
    icons: EXPLORE_ICONS,
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  methods: {
    /* 配置驱动渲染；首次 attached 与下拉刷新广播（homeRefreshBehavior）共用 */
    load () {
      return getHomeConfig()
        .then(config => {
          const c = config[HOME_KEYS.explore] || {}
          const list = [
            this.buildItem(c.office),
            this.buildItem(c.apartment),
          ].filter(Boolean)

          if (!list.length) return // 两个入口都没素材：整块不渲染
          this.setData({ show: true, list })
        })
        .catch(() => {})
    },
    /* 没有图片视为素材不完整，该入口不渲染 */
    buildItem (group) {
      const g = group || {}
      if (!g.image) return null
      return {
        image: g.image,
        title: g.title || '',
        subTitle: g.subTitle || '',
        url: g.contentUrl?.Url || '',
      }
    },
  },
})
