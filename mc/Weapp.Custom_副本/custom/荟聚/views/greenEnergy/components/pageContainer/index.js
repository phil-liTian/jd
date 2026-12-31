import styleBehavior from '../../behavirs/style'
Component({
  behaviors: [styleBehavior],
  externalClasses: ['content-class', 'container-class'],
  options: {
    multipleSlots: true,
  },
  properties: {
    energySkinType: {
      type: String,
    },
    hasHeader: {
      type: Boolean,
    },
    background: {
      type: String,
      value: '',
    },
    showContent: {
      type: Boolean,
      value: true,
    },
    showTop: {
      type: Boolean,
      value: true,
    },
  
  },
 
  data: {
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      return {
        navbarHeight: statusBarHeight + 44,
        wrapStyle: `padding-top: ${statusBarHeight + 44}px;`,
      }
    }()),
  },
  pageLifetimes: {
    show () {
      this.getThemeConfig(this.data.energySkinType)
    },
  },
})
