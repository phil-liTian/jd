const capsulePresets = {
  dark: {
    iconColor: '#000',
    backgroundColor: 'rgba(255,255,255,0.5)',
    dividerColor: 'rgba(0,0,0,0.2)',
  },
  tint: {
    iconColor: '#000',
    backgroundColor: 'rgba(255,255,255,0.6)',
    dividerColor: 'rgba(0,0,0,0.2)',
  },
  light: {
    iconColor: '#fff',
    backgroundColor: 'rgba(0,0,0,0.2)',
    dividerColor: 'rgba(255,255,255,0.35)',
    border: '0.5px solid rgba(255,255,255,0.25)',
  },
}

const hasOwn = (object, key) => Object.prototype.hasOwnProperty.call(object, key)

Component({
  options: {
    addGlobalClass: true,
    multipleSlots: true,
  },
  externalClasses: ['my-class'],
  properties: {
    title: {
      type: String,
      value: '',
    },
    titleColor: {
      type: String,
      value: '',
    },
    backgroundValue: {
      type: String,
      value: '',
      observer (value) {
        const navBarOpacity = value.match(/(\d\.\d+)/)
        this.setData({
          backgroundValue: value,
          navBarOpacity: navBarOpacity && navBarOpacity[0],
        })
      },
    },
    capsuletype: {
      type: String,
      value: 'dark',
    },
    iconColor: {
      type: String,
      value: '',
    },
    iconBackground: {
      type: String,
      value: '',
    },
    dividerColor: {
      type: String,
      value: '',
    },
    capsuleConfig: {
      type: Object,
      value: null,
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
    backshow: {
      type: Boolean,
      value: false,
    },
    hideBack: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    homeUrl: getApp().globalData.homePageUrl,
    capsuleIconStyle: '',
    capsuleBackgroundStyle: '',
    capsuleDividerStyle: '',
    capsuleBorderStyle: '',
  },

  observers: {
    'capsuleConfig, iconColor, iconBackground, dividerColor' () {
      this.updateCapsuleStyle()
    },
  },

  lifetimes: {
    attached () {
      this.updateCapsuleStyle()
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
    },
  },

  pageLifetimes: {
    show () {
      this.setData({
        homeUrl: getApp().globalData.homePageUrl,
      })
    },
  },

  methods: {
    updateCapsuleStyle () {
      const config = this.data.capsuleConfig || {}
      const preset = capsulePresets[config.preset] || {}
      const iconColor = hasOwn(config, 'iconColor') ? config.iconColor : preset.iconColor || this.data.iconColor
      const backgroundColor = hasOwn(config, 'backgroundColor') ? config.backgroundColor : preset.backgroundColor || this.data.iconBackground
      const dividerColor = hasOwn(config, 'dividerColor') ? config.dividerColor : preset.dividerColor || this.data.dividerColor
      const border = hasOwn(config, 'border') ? config.border : preset.border || ''

      // 每段样式带结尾分号，便于在 wxml 中安全拼接
      this.setData({
        capsuleIconStyle: iconColor ? `color:${iconColor};` : '',
        capsuleBackgroundStyle: backgroundColor ? `background:${backgroundColor};` : '',
        capsuleDividerStyle: dividerColor ? `background:${dividerColor};` : '',
        capsuleBorderStyle: border ? `border:${border};` : '',
      })
    },

    backHome () {
      const common = require('../../utils/common.js')
      common.goRoutePage(this.data.homeUrl, 'reLaunch')
    },

    back () {
      if (this.data.backshow) {
        this.triggerEvent('headBackEvent')
        return
      }

      const common = require('../../utils/common.js')
      if (this.data.backurl) {
        common.goRoutePage(this.data.backurl, 'reLaunch')
        return
      }

      if (this.data.backdelta) {
        if (getCurrentPages().length === 1) {
          common.goRoutePage(this.data.homeUrl, 'reLaunch')
        } else {
          wx.navigateBack({
            delta: this.data.backdelta,
          })
        }
      }
    },

    stopPageScroll () {
      return false
    },
  },
})
