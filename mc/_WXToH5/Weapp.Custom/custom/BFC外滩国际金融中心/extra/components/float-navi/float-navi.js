//const { lastRun } = require('gulp');
const baseBehavior = require('../../../utils/behavior/baseBehavior.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');
const _domain = `${getApp().globalData.domain}`;
var SystemInfo = wx.getSystemInfoSync()

Component({
  properties: {
    buoy: {
      type: Object,
      value: {},
      observer: function(val) {
        this.setData({
          backgroundImage: val.Photo,
          link: val.Url
        })
      },
    },
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    },
    count: {
      type: Number,
      value: 0,
      observer: function (val) {
        this.setData({
          num: val > 99 ? '99+' : val,
        })
      },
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
    targetArea: parseInt(((SystemInfo.screenWidth)/750)*106),
    backgroundImage: '',
    link: '',
    timeStamp: 0,
  },
  methods: {
    loadfuc: function() {
      this.setData({
        movex: this.data.systemInfo.safeArea.right-this.data.targetArea,
        movey: this.data.systemInfo.safeArea.bottom-250-this.data.targetArea
      })
    },
    gotoPage(e) {
      // common.goRoutePage(e.currentTarget.dataset.url)
        common.goRoutePage(this.data.link)
    },
    startMove(e) {
      this.setData({
        timeStamp: e.timeStamp
      })
    },
    endMove(e) {
      let _this = this
        console.log(this.data.link,'linklinklink')

      if(this.data.link==='') return
      if(e.timeStamp - this.data.timeStamp < 200) {
        // common.saAddEventArg({
        //   eventarg: _this.properties.ua_page + '_114_' + _this.properties.idx,
        //   iconname: '浮标',
        //   iconurl: _this.data.backgroundImage,
        //   ua_type: '2'
        // });
        common.goRoutePage(_this.data.link)
      }
    },
    moving(e) {
      let _targetArea = this.data.targetArea
      let _movex = e.changedTouches[0].clientX-_targetArea/2
      let _movey = e.changedTouches[0].clientY-_targetArea/2
      let safeArea = SystemInfo.safeArea
      if(_movex <= safeArea.left) {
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
        movex: _movex,
        movey: _movey
      })
    },
    stopTouchMove() {
      wx.stopPullDownRefresh()
      return false
    }
  },
  lifetimes: {
    ready() {
      this.loadfuc();
    },
  },
})