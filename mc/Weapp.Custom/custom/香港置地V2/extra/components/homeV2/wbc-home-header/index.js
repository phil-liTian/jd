import homeRefreshBehavior from '../homeRefreshBehavior'
import { goRoutePage } from '../../../../utils/route/route.js'
import { getUnreadMsgCount } from '../../../apis/user'
import { isLogin } from '../../../../utils/common.js'

Component({
  behaviors: [homeRefreshBehavior],
  properties: {
    /* 商场名固定，默认"西岸中環"，可通过属性覆盖 */
    mallName: {
      type: String,
      value: '西岸中環',
    },
  },

  data: {
    /* 状态栏高度（px），从 globalData 读取 */
    statusBarHeight: 0,
    /* 导航栏高度（px）= (胶囊top - statusBar) * 2 + 胶囊height */
    navBarHeight: 44,
    /* 内容区 top（px）= 胶囊 top，保证与微信胶囊上下居中 */
    contentTop: 0,
    /* 内容区高度（px）= 胶囊 height */
    contentHeight: 32,
    /* 整体 header 高度（px）= statusBarHeight + navBarHeight */
    headerHeight: 0,
    /* 未读消息数（>0 时铃铛显示红点角标） */
    unreadCount: 0,
    /* 是否已登录：未登录隐藏铃铛（消息中心需登录后进入） */
    isLogin: false,
  },

  lifetimes: {
    attached () {
      this.initLayout()
    },
  },

  pageLifetimes: {
    /* 页面每次显示时刷新未读数（含首次进入与从消息中心返回） */
    show () {
      this.loadUnreadCount()
    },
  },

  methods: {
    /* 下拉刷新广播（homeRefreshBehavior）入口：重拉未读数。
     * 布局尺寸来自胶囊常量，无需刷新 */
    load () {
      return this.loadUnreadCount()
    },

    /* 读取状态栏 + 微信胶囊位置，计算导航栏高度和内容垂直居中位置 */
    initLayout () {
      const { globalData } = getApp()
      const statusBarHeight = (globalData && globalData.statusBarHeight) || 20
      let menuTop = statusBarHeight + 6
      let menuHeight = 32

      if (wx.getMenuButtonBoundingClientRect) {
        const rect = wx.getMenuButtonBoundingClientRect()
        if (rect && rect.height) {
          menuTop = rect.top
          menuHeight = rect.height
        }
      }

      /* 导航栏高度 = 胶囊上下间距对称，保证内容与胶囊垂直居中 */
      const navBarHeight = (menuTop - statusBarHeight) * 2 + menuHeight
      const headerHeight = statusBarHeight + navBarHeight

      this.setData({
        statusBarHeight,
        navBarHeight,
        contentTop: menuTop,
        contentHeight: menuHeight,
        headerHeight,
      })
    },

    /* 消息中心2.0未读数：铃铛角标数据源（同标准版 initPageData.getUnreadMsg）。
     * 未登录隐藏铃铛、不发请求，且清零角标，避免登出后残留旧未读数；
     * 登录态随页面 show / 下拉刷新在此同步 */
    loadUnreadCount () {
      if (!isLogin()) {
        this.setData({ isLogin: false, unreadCount: 0 })
        return
      }
      this.setData({ isLogin: true })
      getUnreadMsgCount()
        .then(res => {
          const d = res && res.d
          const count = Number(d && d.count) || 0
          this.setData({ unreadCount: count })
        })
        .catch(() => {})
    },

    /* 铃铛点击 → 消息中心 */
    onBellTap () {
      const { domain, mallId } = getApp().globalData
      goRoutePage(`${domain}a/user/${mallId}/Notice/List`, 'navigateTo')
    },
  },
})
