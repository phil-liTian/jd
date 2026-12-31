// components/mc-popad/mc-popad.js
import common from '../../../utils/common.js'
const app = getApp()
const mallid = 0
Component({
  properties: {
    //域
    currentArea: {
      type: String,
      value: '',
    },
    //控制器
    currentControl: {
      type: String,
      value: '',
    },
    //域
    currentAction: {
      type: String,
      value: '',
    },
    popShow: {
      type: Boolean,
      value: false,
      observer: function(newValue) {
        if (newValue) {
          //true
          this.check()
        }
      },
    },
    select: {
      type: Boolean,
      value: true,
    },
  },

  data: {
    imgUrl: '',
    linkUrl: '',
    settingStorage: '_maskADS',
    recordStorage: '_maskADR',
    setting: null,
    hasShowMaskAD: false,
    domain: '',
  },
  methods: {
    api() {
      var host = getApp().globalData.domain,
        index = host.replace('mallcoo.cn', '').indexOf('.m')
      if (index > -1) {
        host = host.substring(index + 1)
      }
      this.setData({
        domain: new RegExp('m-?[tp]?.mallcoo.cn').exec(host)[0],
      })
      return 'https://' + this.data.domain + '/api/content/'
    },
    gotoPage: function(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    //页面加载时候的检查
    check() {
      var that = this,
        area = this.data.currentArea,
        controller = this.data.currentControl,
        action = this.data.currentAction
      try {
        var value = common.getCookie(this.data.settingStorage)
        if (!value) {
          that.data.setting = null
        } else {
          that.data.setting = JSON.parse(value)
        }
      } catch (e) {}
      console.log('action:' + action)

      if (this.data.setting != null && this.data.setting.Enable) {
        for (var i = 0, len = this.data.setting.List.length; i < len; i++) {
          if (((area != '' ? '/' : '') + area + '/' + controller + '/' + action).toLowerCase() == this.data.setting.List[i].url.toLowerCase()) {
            this.showAD(this.data.setting.List[i].id)
            break
          }
        }
      } else if (this.data.setting != null && !this.data.setting.Enable) {
        this.maskADClose()
      } else {
        this.getADSetting(this.check)
      }
    },
    //获取遮罩广告的设置
    getADSetting(cb) {
      // debugger;
      var that = this,
        cookie,
        $mid = app.globalData.mallId
      try {
        var cookie = common.getCookie(this.data.settingStorage)
        if (!cookie) {
          var postData = {
            mid: $mid,
          }

          common.invokeAPI(this.api() + 'AdsMask/GetPageLocationList', postData, {
            successCallback: function(res) {
              that.data.setting = res.d
              common.setCookieMinute(that.data.settingStorage, JSON.stringify(that.data.setting), 5 * 60)
              if (typeof cb === 'function') {
                cb.call(that)
              }
            },
            errorCallback: function(res) {
              console.log('errorCallback = ' + JSON.stringify(res))
            },
          })
        } else {
          that.data.setting = JSON.parse(cookie)
        }
      } catch (e) {}
    },
    //显示具体的广告
    showAD(pid) {
      var that = this,
        uid = 0,
        $mid = app.globalData.mallId

      try {
        var uidValue = wx.getStorageSync('_uid'),
          arr = []
        if (uidValue != null) {
          arr = uidValue.split('|')
          if (arr.length > 1) {
            uid = arr[0]
          }
        }

        var postData = {
          mid: $mid,
          pid: pid,
          uid: uid,
        }

        common.invokeAPI(this.api() + 'AdsMask/AdsMaskShow', postData, {
          successCallback: function(res) {
            if (res.e == null) {
              var records = [],
                isShow = true //是否展示遮罩
              try {
                if (uid != null && uid > 0) {
                  let locationKey = 'homeShade' + $mid + '' + uid
                  let value = common.getCookie(locationKey)
                  if (value) {
                    records = JSON.parse(value)
                  } else {
                    let locationKey2 = 'homeShade' + $mid
                    let value2 = common.getCookie(locationKey2)
                    if (value2) {
                      records = JSON.parse(value2)
                    }
                  }
                }

                for (var i = 0; i < records.length; i++) {
                  var rec = records[i]
                  if (rec.pid == res.d.pid && rec.id == res.d.id) {
                    //判断是否隐藏遮罩
                    if (res.d.tt == 1 || (res.d.ug == 2 && uid != null) || (res.d.ug == 3 && uid == null)) {
                      isShow = false
                    }
                  }
                }

                if (isShow) {
                  var imgUrl = common.formatImgUrl(res.d.p, 750, 800, 3, 100, '_raw'),
                    linkUrl = res.d.rurl || ''
                  that.triggerEvent('statusChange', true)
                  that.setData({
                    hasShowMaskAD: true,
                    imgUrl: imgUrl,
                    linkUrl: linkUrl,
                  })
                } else {
                  that.triggerEvent('statusChange', false)
                  that.setData({
                    hasShowMaskAD: false,
                  })
                  return
                }

                var index = -1
                for (var i = 0; i < records.length; i++) {
                  if (records[i].pid == res.d.pid && records[i].id == res.d.id) index = i
                }

                if (index == -1)
                  records.push({
                    pid: res.d.pid,
                    id: res.d.id,
                    tt: res.d.tt,
                  })

                if (uid != null && uid != 0) {
                  let locationKey = 'homeShade' + $mid + '' + uid
                  common.setCookieMinute(locationKey, JSON.stringify(records), 5 * 30)
                  common.removeCookie('homeShade' + $mid)
                } else {
                  let locationKey = 'homeShade' + $mid
                  common.setCookieMinute(locationKey, JSON.stringify(records), 5 * 30)
                }
              } catch (e) {}
            } else {
              that.maskADClose()
            }
          },
          errorCallback: function(res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      } catch (e) {
        console.log(e)
      }
    },
    stopPageScroll() {
      return
    },
    maskADClose() {
      this.triggerEvent('statusChange', false)
      this.setData({
        hasShowMaskAD: false,
      })
    },
  },
  ready() {
    this.check()
  },
})
