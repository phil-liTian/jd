// 侧边浮标项（停车/积分/客服），数据由配置中心 floatList 驱动
import { getHomeConfig } from '../../apis/config'
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  data: {
    items: [],
  },
  lifetimes: {
    attached () {
      this._initFloatList()
    },
  },
  methods: {
    _initFloatList () {
      getHomeConfig()
        .then(cfg => {
          const list = (cfg && cfg.floatList) || []
          if (!Array.isArray(list) || list.length === 0) return
          const items = list
            .filter(it => it && it.icon && it.label)
            .map(it => ({
              label: it.label,
              icon: it.icon,
              link: (it.link && it.link.Url) || null,
            }))

          if (items.length > 0) {
            this.setData({ items })
          }
        })
        .catch(err => {
          // 读取失败：不渲染浮标，不报错、不白屏
          console.warn('[home-float] floatList 读取失败', err)
        })
    },

    // 重写 gotoPage，支持 #photo 触发拨打电话
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (!url) return

      // url 包含 #photo 时触发微信拨打电话
      if (url.indexOf('#photo') !== -1) {
        const phoneNumber = url.replace('#photo', '').replace(/[^0-9]/g, '')
        if (phoneNumber) {
          wx.makePhoneCall({ phoneNumber })
        }
        return
      }

      // 普通链接走基座路由跳转
      const { type, routeType, routetype } = e.currentTarget.dataset
      common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
    },
  },
})