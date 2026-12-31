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
      value: 1,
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
    targetArea: parseInt(((SystemInfo.screenWidth)/750)*56),
    backgroundImage: '',
    link: '',
    timeStamp: 0,
  },
  methods: {
    loadfuc: function () {
      this.setData({
        movex: this.data.systemInfo.safeArea.right-this.data.targetArea - 10,
        movey: this.data.systemInfo.safeArea.bottom-100-this.data.targetArea-60 * this.data.index,
      })
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    startMove (e) {
      this.setData({
        timeStamp: e.timeStamp,
      })
    },
    endMove (e) {
      let _this = this
      if(e.timeStamp - this.data.timeStamp < 200 && !this.data.isService) {
        common.saAddEventArg({
          eventarg: this.data.eventarg,
          iconname: '浮标',
          iconurl: _this.data.backgroundImage,
        })
        common.goRoutePage(_this.data.link)
      }
    },
    moving (e) {
      let _targetArea = this.data.targetArea
      let _movex = e.changedTouches[0].clientX-_targetArea/2
      let _movey = e.changedTouches[0].clientY-_targetArea/2
      let safeArea = SystemInfo.safeArea
      if(_movex <= (safeArea.left)) {
        _movex = safeArea.left
      }
      if(_movex >= safeArea.right-_targetArea) {
        _movex = safeArea.right-_targetArea
      }
      if(_movey <= safeArea.top+44) {
        _movey = safeArea.top+44
      }
      if(_movey >= safeArea.bottom-44-_targetArea) {
        _movey = safeArea.bottom-44-_targetArea
      }
      this.setData({
        movex: Math.max(1 ,_movex),
        movey: _movey,
      })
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
