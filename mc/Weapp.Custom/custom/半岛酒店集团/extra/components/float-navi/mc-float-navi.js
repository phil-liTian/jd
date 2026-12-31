// const { lastRun } = require('gulp');
const baseBehavior = require('../../../utils/behavior/baseBehavior.js')
const common = require('../../../utils/common.js')
var SystemInfo = wx.getSystemInfoSync()

Component({
  properties: {
    isService: {
      type: Boolean,
    },
    userInfo: {
      type: Object,
    },index: {
      number: Object,
      value: 0,
    },
    buoy: {
      type: Object,
      value: {},
      observer: function (val) {
        if(!val) {
          return
        }
        this.setData({
          backgroundImage: val.Photo || common.formatImgUrl(val.icon),
          link: val.Url || val.url,
        })
      },
    },
    ua_page: {
      type: String,
      value: '',
    },
    eventarg: {
      type: String,
      value: 0,
    },
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],
  
  data: {
    systemInfo: SystemInfo,
    isMoving: false,
    movex: 0,
    movey: 0,
    targetArea: parseInt(((SystemInfo.screenWidth) / 750) * 106),
    backgroundImage: '',
    link: '',
    timeStamp: 0,
  },
  methods: {
    loadfuc: function () {
      this.setData({
        movex: this.data.systemInfo.safeArea.right - this.data.targetArea - 16,
        movey: this.data.systemInfo.safeArea.bottom - 100 - this.data.targetArea - 60 * this.data.index,
      })
    },
    // 处理普通导航点击
    handleNaviTap () {
      if(this.data.eventarg){
        common.saAddEventArg({
          eventarg: this.data.eventarg,
          iconname: '浮标',
          iconurl: this.data.backgroundImage,
        })
      }
      common.goRoutePage(this.data.link)
    },
    stopTouchMove () {
      wx.stopPullDownRefresh()
      return false
    },
  },
  lifetimes: {
    ready () {
      this.loadfuc()
    },
  },
})
