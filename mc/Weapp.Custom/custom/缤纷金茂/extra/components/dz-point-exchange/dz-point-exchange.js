const common = require('../../../utils/common.js')
var SystemInfo = wx.getSystemInfoSync()
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        if (newVal) {
        } else {
        }
      },
    },
    ptoken: {
      type: String,
      value: '',
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    //是否可转化积分
    _isShow: false,
    //配置数据
    configData: {},
    showcontent: true,
    showresult: false,
    result_s: true,

    systemInfo: SystemInfo,
    isMoving: false,
    movex: 0,
    movey: 200,
    targetArea: parseInt((SystemInfo.screenWidth / 750) * 106),
  },
  observers: {
    'ptoken': function (ptoken) {
      if (ptoken) {
        this.getPoinData()
      }
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    //点击悬浮图标显示弹框
    pointTap() {
      this.setData({
        _isShow: true,
      })
    },

    //获取配置
    getPoinData() {
      let self = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let url = `${getApp().globalData.domain}api/customv3/JM/getUserCanConvert`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.d.bizCode == 1 && !common.isNullOrEmpty(res.d.data)) {
            let result = res.d.data
            result.icon = result.icon
              ? common.formatImgUrl(result.icon, 160, 160, 1, 80, '_raw')
              : 'https://i1.mallcoo.cn/sp_mall/7d6ft480-a448-44f8-ab8e-1ce76f3c477d.png'
            result.backGroundImg = result.backGroundImg
              ? common.formatImgUrl(result.backGroundImg, 690, 1069, 1, 80, '_raw')
              : 'https://i1.mallcoo.cn/sp_mall/7462tfcf-c2a8-4adc-ab52-6be8ac00a585.png'
            self.setData({
              configData: result,
            })

            //设置图标初始位置
            self.loadfuc()
          }
        },
        errorCallback: function (res) { },
      })
    },
    //关闭弹框
    closepanel() {
      this.setData({
        _isShow: false,
      })
    },
    knowtap() {
      this.setData({
        _isShow: false,
      })
      this.getPoinData()
    },
    //确认转化积分
    startTransfer() {
      let self = this
      let result_s = self.data.result_s
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let url = `${getApp().globalData.domain}api/customv3/JM/bonusConvert`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.d.bizCode == 1 && res.d.data) {
            result_s = true
          } else {
            result_s = false
          }
          self.setData({
            showcontent: false,
            showresult: true,
            result_s,
          })
        },
      })
    },
    loadfuc: function () {
      this.setData({
        movex: this.data.systemInfo.safeArea.right - 35 - this.data.targetArea,
        movey: this.data.systemInfo.safeArea.bottom - 100 - this.data.targetArea,
      })
    },
    startMove(e) {
      this.setData({
        timeStamp: e.timeStamp,
      })
    },
    endMove(e) {
      let _this = this
      if (e.timeStamp - this.data.timeStamp < 200) {
        common.goRoutePage(_this.data.link)
      }
    },
    moving(e) {
      let _targetArea = this.data.targetArea
      let _movex = e.changedTouches[0].clientX - _targetArea / 2
      let _movey = e.changedTouches[0].clientY - _targetArea / 2
      let safeArea = SystemInfo.safeArea
      if (_movex <= safeArea.left) {
        _movex = safeArea.left
      }
      if (_movex >= safeArea.right - _targetArea - 28) {
        _movex = safeArea.right - _targetArea - 28
      }
      if (_movey <= safeArea.top + 44) {
        _movey = safeArea.top + 44
      }
      if (_movey >= safeArea.bottom - 44 - _targetArea) {
        _movey = safeArea.bottom - 44 - _targetArea
      }
      this.setData({
        movex: _movex,
        movey: _movey,
      })
    },
    stopTouchMove() {
      wx.stopPullDownRefresh()
      return false
    },
  },
})
