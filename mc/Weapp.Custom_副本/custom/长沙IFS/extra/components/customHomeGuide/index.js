// components/mc-popad/mc-popad.js
import common from '../../../utils/common.js'

const baseBehavior = require('../../../utils/behavior/baseBehavior.js')
const app = getApp()

Component({

  properties: {
    // 域
    currentArea: {
      type: String,
      value: '',
    },
    // 控制器
    currentControl: {
      type: String,
      value: '',
    },
    // 域
    currentAction: {
      type: String,
      value: '',
    },
    // 黑白主题
    IsGrayTheme: {
      type: String,
      value: '',
    },
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

  data: {
    name: '',
    imgUrl: '',
    linkUrl: '',
    settingStorage: '_maskADS',
    recordStorage: '_maskADR',
    setting: null,
    hasShowMaskAD: false,
    domain: '',
    imgList: [],
    crrentIndex: 0,
    activeStep: 1,
  },
  methods: {
    stopPageScroll () {
      return
    },
    maskADClose () {
      this.setData({
        hasShowMaskAD: false,
      })
    },

    stepBtn () {
      wx.setStorageSync('userGuideMask', 1)
      if (this.data.activeStep === 4) return
      this.setData({
        activeStep: this.data.activeStep + 1,
      })
    },
  },
  ready () {
    if (!wx.getStorageSync('userGuideMask')) {
      this.setData({
        hasShowMaskAD: true,
      })
    }
  },
})
