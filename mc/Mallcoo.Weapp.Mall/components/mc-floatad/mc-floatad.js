// components/mc-floatad/mc-floatad.js
import common from '../../utils/common.js'
const baseBehavior = require('../../utils/behavior/baseBehavior.js')

Component({

  properties: {
    //域
    currentArea: {
      type: String,
      value: ''
    },
    //控制器
    currentControl: {
      type: String,
      value: ''
    },
    //域
    currentAction: {
      type: String,
      value: ''
    },
    /**
     * 如果浮动广告居底且当前页面为首页，若首页底部也有浮动元素，则优先显示该浮动元素，
     * 浮动广告向上偏移
     */
    bottom: {
      type: Number,
      value: 0
    },
    //黑白主题
    IsGrayTheme: {
      type: String,
      value: ''
    }
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

  data: {
    name: '',
    imgUrl: '',
    linkUrl: '',
    floatadClass: '',
    floatadStyle: '',
    hasCloseBtn: false,
    hasShowFloatAD: false,
    isTop: false,
    recordStorage: "_floatADR",
    cacheFloatAdInfo: {},
    setting: null,
  },
  methods: {
    gotoPage: function (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    stopPageScroll() {
      return
    },
    //关闭浮动广告
    closeFloatAd: function () {
      let found = []
      let records = []

      if (!this.data.isTop) {
        this.triggerEvent('floatadevent', { 'h': 0 })
      }

      this.setData({
        hasShowFloatAD: false
      })

      let date = new Date()
      let { pid, id, tt } = this.data.cacheFloatAdInfo

      let recordValue = common.getCookie(this.data.recordStorage)
      if (recordValue) {
        records = JSON.parse(recordValue)
        found = records.filter((item) => item.pid == pid && item.id == id)
      }

      if (found.length) {
        found[0].closedTime = date.getTime()
      } else {
        records.push({ pid, id, tt, showDate: date.toLocaleDateString(), closedTime: date.getTime() })
      }

      if (records.length) {
        common.setCookie(this.data.recordStorage, JSON.stringify(records))
      }
    },
    //页面加载时候的检查
    check(refresh = false) {
      this.getADSetting(refresh)
    },
    getADData() {
      const url = (this.data.currentArea != "" ? "/" : "") + this.data.currentArea + "/" + this.data.currentControl + "/" + this.data.currentAction
      const item = this.data.setting.List.find(item => item.url.toLowerCase() == url.toLowerCase())
      if (item) {
        this.showAD(item.id)
      }
    },
    //获取遮罩广告的设置
    getADSetting(refresh = false) {
      if (this.data.setting != null && this.data.setting.Enable && !refresh) {
        this.getADData()
      } else {
        this.getPageLocationList()
      }
    },
    //显示具体的广告
    showAD(pid) {
      let uid = common.getUid() || 0
      let uuid = 0
      let uuidValue = wx.getStorageSync('_uuid'), arr = [];
      if (uuidValue != null) {
        arr = uuidValue.split('|');
        if (arr.length > 1) {
          uuid = arr[0];
        }
      }

      let postData = {
        mallid: getApp().globalData.mallId,
        pid: pid,
        uid,
        uuid,
      }

      common.invokeAPI(getApp().globalData.domain + 'api/content/AdsFloat/AdsFloatShow', postData, {
        successCallback: (res) => {
          if (res.e == null) {
            // 环境判断
            if (res.d.env.indexOf("1") < 0) return

            let records = []
            let found = []
            let now = new Date()

            let value = common.getCookie(this.data.recordStorage)
            if (value) {
              records = JSON.parse(value)
            }

            found = records.filter(item => item.pid == res.d.pid && item.id == res.d.id)

            if (found.length) {
              //首次进入
              if (res.d.tt == 1) {
                return
              }

              //每日一次
              if (res.d.tt == 3 && found[0].showDate == now.toLocaleDateString()) {
                return
              }

              //每次进入但是已关闭了,关闭间隔小于2小时
              if (res.d.tt == 2 && now.getTime() - found[0].closedTime < 72e5) {
                return
              }

              //要求非登录，但已登录
              if (res.d.ug == 2 && uid != 0) {
                return
              }

              //要求登录，但未登录
              if (res.d.ug == 3 && uid == 0) {
                return
              }

              found[0].showDate = now.toLocaleDateString()

            } else {
              records.push({ pid: res.d.pid, id: res.d.id, tt: res.d.tt, showDate: now.toLocaleDateString() })
            }

            if (records.length) {
              common.setCookie(this.data.recordStorage, JSON.stringify(records))
            }

            this.setData({
              name: res.d.t,
              imgUrl: common.formatImgUrl(res.d.p, 750, 800, 3, 100, 'png'),
              linkUrl: res.d.rurl,
              isTop: res.d.fp == 1,
              floatadClass: res.d.fp == 1 ? 'top-fixed' : 'bottom-fixed',
              hasCloseBtn: res.d.hcb,
              hasShowFloatAD: true,
              cacheFloatAdInfo: {
                pid: res.d.pid,
                id: res.d.id,
                tt: res.d.tt
              }
            })
          }
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res))
        }
      })
    },
    //获取浮动广告配置数据
    getPageLocationList() {
      let postData = {
        mid: getApp().globalData.mallId,
        mallid: getApp().globalData.mallId // 备用
      }
      common.invokeAPI(getApp().globalData.domain + 'api/content/AdsFloat/GetPageLocationList', postData, {
        successCallback: (res) => {
          this.data.setting = res.d
          if(this.data.setting != null && this.data.setting.Enable) {
            this.getADData()
          }
        },
        errorCallback: function (res) {
          console.log("errorCallback = " + JSON.stringify(res))
        }
      })
    },
    floatAdLoad(e) {
      let floatadStyle = ''
      let picHeight = (e.detail.height * getApp().globalData.windowWidth / e.detail.width) * 2

      if (this.data.isTop) {
        floatadStyle = `height: ${picHeight}rpx;top: ${getApp().globalData.statusBarHeight + 44}px;`
      } else {
        floatadStyle = `height: ${picHeight}rpx;bottom: ${this.data.bottom}px;`
        this.triggerEvent('floatadevent', { 'h': picHeight })
      }

      this.setData({
        floatadStyle,
      })
    }
  },
  ready() {
    this.check()
  }
})
