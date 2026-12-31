import commonBehavior from '../../commonBehavior'
import { getCenterConfig, CENTER_KEYS } from '../../../apis/centerConfig'
import { getUserIdentity, refreshUserIdentity } from '../../../apis/userIdentity'
import {
  toArray,
  filterByOnlineTime,
  sortBySort,
  extractLinkUrl,
} from '../../../extraUtils/customComponentConfig'
import { SERVICE_VISIBLE_BY_IDENTITY } from '../../../config/homeConstants'
import { SERVICE_VISIBLE, CENTER_TEXTS } from '../../../config/centerConstants'

const common = require('../../../../utils/common.js')

Component({
  behaviors: [commonBehavior],

  data: {
    show: false,
    title: CENTER_TEXTS.serviceTitle,
    list: [],
  },

  lifetimes: {
    attached () {
      this.load()
    },
  },

  /* 从子页面返回时身份可能已变（刚登录 / 刚完成办公或公寓认证），重新算一次。
   * refreshUserIdentity 保证同一 tick 内多个组件只触发一次请求。 */
  pageLifetimes: {
    show () {
      this.load(refreshUserIdentity())
    },
  },

  methods: {
    load (identityPromise) {
      return Promise.all([getCenterConfig(), identityPromise || getUserIdentity()])
        .then(arr => {
          const c = arr[0][CENTER_KEYS.service] || {}
          const list = this.buildList(c.services, arr[1].key)
          this.setData({
            show: !!list.length,
            title: c.title || CENTER_TEXTS.serviceTitle,
            list,
          })
        })
        .catch(() => {})
    },

    /**
     * 入口清单完全由 B 端配置驱动，配置为空则不渲染（无兜底清单）。
     * 只按身份过滤：visibleTo 不在当前身份可见集合内则不渲染。
     * url 为空也保留渲染（占位），点击时由 gotoPage 兜底提示「功能即将上线」。
     */
    buildList (services, identityKey) {
      const allowed = SERVICE_VISIBLE_BY_IDENTITY[identityKey] || SERVICE_VISIBLE_BY_IDENTITY.guest
      const list = this.normalizeConfigured(services)
      return list.filter(item => allowed.indexOf(item.visibleTo) > -1)
    },

    /* B 端配置项：list 可能是 null / 单对象 / 数组，统一经 toArray 再按上下架时间与 sort 处理 */
    normalizeConfigured (services) {
      return sortBySort(filterByOnlineTime(toArray(services)))
        .map((item, idx) => ({
          key: `svc-${idx}`,
          icon: item.icon || '',
          text: item.text || '',
          url: extractLinkUrl(item.link),
          // select 类型后台返回的就是字符串（与首页 banner 的 displayPosition 一致）
          visibleTo: item.visibleTo || SERVICE_VISIBLE.ALL,
        }))
        .filter(item => item.text)
    },

    /**
     * 覆写 commonBehavior.gotoPage：url 为空时提示「功能即将上线」。
     * 避免占位入口点击无反馈被当作 bug。非空时复用 common.goRoutePage。
     */
    gotoPage (e) {
      const { url, type, routeType, routetype } = e.currentTarget.dataset
      if (!url) {
        wx.showToast({ title: '功能即将上线', icon: 'none' })
        return
      }
      common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
    },
  },
})
