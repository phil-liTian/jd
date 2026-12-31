const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,

      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: !newVal ? '-100%' : '0px',
        })
      },
    },
    cardinfo: {
      type: Object,
      value: {},

      observer: function (newVal) {
        this.setData({
          cardinfo: newVal,
        })
      },
    },
  },

  observers: {},

  pageLifetimes: {
    show () {
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-100%',
    isdisabled: true,
    isSet: true,
    active1: false,
    active2: false,
    lasttime: 3,
  },
  ready () { },
  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭弹框
    closepal () {
      // 只关闭弹框，因为我也不知道有没有登记成功
      this.setData({
        _isShow: false,
        _bottom: '-100%',
      })
      clearInterval(this.data.interval)
      this.triggerEvent('closeCB')
    },

    // 我知道了
    knowtap () {
      // 此时应关闭弹框并且要自动拉起充值
      this.setData({
        _isShow: false,
        _bottom: '-100%',
      })
      clearInterval(this.data.interval)
      console.log('registercode', this.data.registercode)
      this.triggerEvent('gocharge', this.data.registercode)
    },

    // 监听输入
    handleinput (e) {
      let text = e.detail.value
      let type = e.currentTarget.dataset.type
      if (type == 1) {
        this.setData({
          input1: text,
          active1: text.length > 0 ? true : false,
        })
      } else {
        // 校验输入的手机号
        if (!common.isMobile(text)) {
          wx.showToast({
            title: '请填写正确的手机号',
            icon: 'none',
            duration: 2000,
          })
        } else {
          this.setData({
            input2: text,
            active2: true,
          })
        }
      }
      if (this.data.active1 && this.data.active2) {
        this.setData({
          isdisabled: false,
        })
      } else {
        this.setData({
          isdisabled: true,
        })
      }
    },

    // 登记确认
    confirmset () {
      if (this.data.isdisabled) return

      let postData = {}
      let cardinfo = this.data.cardinfo
      if (cardinfo) {
        postData = {
          MallID: getApp().globalData.mallId,
          registeredMobile: this.data.input2,
          registeredName: this.data.input1,
          cardActivityID: cardinfo.cardActivityID,
          cardNo: cardinfo.cardNo,
          num: cardinfo.num,
        }
      } else {
        postData = {
          MallID: getApp().globalData.mallId,
          registeredMobile: this.data.input2,
          registeredName: this.data.input1,
        }
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CardNameRegistration`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            this.setData({
              isSet: false,
              registercode: res.d.data,
            })
            this.timeInterval()
          }
        },
      })
    },
    // 处理倒计时
    timeInterval () {
      let lasttime = this.data.lasttime
      var interval = setInterval(() => {
        if (lasttime > 1) {
          lasttime--
          this.setData({
            lasttime,
            interval,
          })
          console.log('lasttime', lasttime)
        } else {
          // 倒计时结束关闭弹框
          clearInterval(interval)
          this.closepal()
          // this.triggerEvent('gocharge', this.data.registercode)
        }
      }, 1000)
    },
  },
})
