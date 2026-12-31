import commonBehavior from '../../commonBehavior'
import { FOLLOW_LIST, FOLLOW_QRCODE } from '../../../config/homeConstants'

Component({
  behaviors: [commonBehavior],

  data: {
    show: true,
    list: FOLLOW_LIST,
    popShow: false,
    popTitle: '',
    qrcode: FOLLOW_QRCODE,
  },

  methods: {
    onItemTap (e) {
      const { idx } = e.currentTarget.dataset
      const item = this.data.list[idx]
      if (!item) return
      if (item.actionType === 'officialAccount') {
        this.openFollowPop(item)
        return
      }
      if (item.actionType === 'miniProgram' && item.appId) {
        this.openMiniProgram(item)
        return
      }
      if (item.actionType === 'link' && item.contentUrl) {
        this.gotoPage({ currentTarget: { dataset: { url: item.contentUrl } } })
      }
    },

    /* 跳转第三方小程序（西岸中環汇），appId 已在 ext.json 白名单 */
    openMiniProgram (item) {
      const { appId, path } = item
      wx.navigateToMiniProgram({
        appId,
        path,
        envVersion: 'release',
        fail: error => {
          if (!/cancel/i.test((error && error.errMsg) || '')) {
            wx.showToast({ title: '小程序暂时无法打开', icon: 'none' })
          }
        },
      })
    },

    /* 打开关注公众号弹窗：标题取列表项 title + subTitle */
    openFollowPop (item) {
      const title = `${item.title || ''}${item.subTitle || ''}`
      this.setData({ popShow: true, popTitle: title })
    },

    onClose () {
      this.setData({ popShow: false })
    },

    noop () {},
  },
})
