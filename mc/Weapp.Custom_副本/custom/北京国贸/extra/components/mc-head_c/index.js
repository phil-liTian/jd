/**
 * @describe: 北京国贸定制导航头部
 * @user: Holmes
 * @date: 2026/11/23 16:59:49
 */
import { goRoutePage } from '../../../utils/common.js'

const { statusBarHeight, homePageUrl } = getApp().globalData

Component({
  options: {
    styleIsolation: 'isolated',
  },
  externalClasses: ['extra-class', 'my-class'],
  properties: {
    title: {
      type: String,
      value: '',
    },
    backgroundValue: {
      type: String,
      value: '',
      observer (value) {
        const match = value.match(/(\d\.\d+)/)
        this.setData({ navBarOpacity: match && match[0] })
      },
    },
    transparentHeader: {
      type: Boolean,
      value: false,
    },
    capsuletype: {
      type: String,
      value: 'dark',
    },
    homeurl: {
      type: String,
      value: '',
    },
    backdelta: {
      type: Number,
      value: '',
    },
    backurl: {
      type: String,
      value: '',
    },
    // 只显示返回键，点击时通知调用方处理
    backshow: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    statusBarHeight,
    navigationBarHeight: statusBarHeight + 44,
    homeUrl: homePageUrl,
  },

  lifetimes: {
    attached () {
      this.setData({ homeUrl: getApp().globalData.homePageUrl })
    },
  },

  pageLifetimes: {
    show () {
      this.setData({ homeUrl: getApp().globalData.homePageUrl })
    },
  },

  methods: {
    backHome () {
      goRoutePage(this.data.homeUrl, 'reLaunch')
    },

    back () {
      const { backshow, backurl, backdelta, homeUrl } = this.data
      if (backshow) {
        this.triggerEvent('headBackEvent')
        return
      }
      if (backurl) {
        goRoutePage(backurl, 'reLaunch')
        return
      }
      if (!backdelta) return
      // 当前页是页面栈首屏时，返回首页
      if (getCurrentPages().length === 1) {
        goRoutePage(homeUrl, 'reLaunch')
        return
      }
      wx.navigateBack({ delta: backdelta })
    },

    stopPageScroll () {},
  },
})
