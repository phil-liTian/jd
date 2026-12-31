// components/mc-popad/mc-popad.js
import common from '../../../utils/common.js'
const app = getApp()
const baseBehavior = require('../../../utils/behavior/baseBehavior.js')
Component({
  behaviors: [baseBehavior],
  properties: {
    IsGrayTheme: {
      type: String,
      value: '',
    },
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
    api () {
      var host = getApp().globalData.domain,
        index = host.replace('mallcoo.cn', '').indexOf('.m')
      if (index > -1) {
        host = host.substring(index + 1)
      }
      this.setData({
        domain: new RegExp('m-?[tp]?.mallcoo.cn').exec(host)[0],
      })
      return `https://${this.data.domain}/api/content/`
    },
    gotoPage: function (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    // 页面加载时候的检查
    check (retry) {
      console.log('******', 'check')
      var that = this,
        area = this.data.currentArea,
        controller = this.data.currentControl,
        action = this.data.currentAction
      // settings不在从cookies去读取，而是每次新开小程序从context中读取
      // if (this.data.setting == null) {
      //   try {

      //     var value = common.getCookie(this.data.settingStorage);
      //     if (value) {
      //       that.setData({
      //         setting: JSON.parse(value)
      //       })
      //     }
      //   } catch (e) {}
      // }
      console.log(`action:${action}`)
      console.log(this.data.setting, '*******checkSetting')
      if (this.data.setting != null && this.data.setting.Enable) {
        for (var i = 0, len = this.data.setting.List.length; i < len; i++) {
          if ((`${(area != '' ? '/' : '') + area}/${controller}/${action}`).toLowerCase() == this.data.setting.List[i].url.toLowerCase()) {
            this.showAD(this.data.setting.List[i].id)
            break
          }
        }
      } else {
        if (retry) {
          this.getADSetting(this.check)
        }
      }
    },
    // 获取遮罩广告的设置
    getADSetting (cb) {
      var that = this,
        cookie,
        $mid = app.globalData.mallId
      try {
        // var cookie = common.getCookie(this.data.settingStorage);
        var settings = this.data.setting
        if (settings == '' || !settings) {
          var postData = {
            mid: $mid,
          }
          common.invokeAPI(`${this.api()}AdsMask/GetPageLocationList`, postData, {
            successCallback: function (res) {
              that.setData({
                setting: res.d,
              })
              // common.setCookieMinute(that.data.settingStorage, JSON.stringify(that.data.setting), 5);
              if (typeof cb === 'function') {
                cb.call(that, false)
              }
            },
            errorCallback: function (res) {
              console.log(`errorCallback = ${JSON.stringify(res)}`)
            },
          })
        } else {
          // empty
        }
      } catch (e) {}
    },
    // 显示具体的广告
    showAD (pid) {
      var that = this,
        uid = 0,
        $mid = getApp().globalData.mallId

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
        common.invokeAPI(`${this.api()}AdsMask/AdsMaskShow`, postData, {
          successCallback: function (res) {
            if (res.e == null) {
              var records = [],
                isShow = true // 是否展示遮罩
              try {
                if (uid != null && uid > 0) {
                  let locationKey = `homeShade${$mid}${uid}`
                  let value = common.getCookie(locationKey)
                  if (value) {
                    records = JSON.parse(value)
                  }
                }
                if (records.length < 1) {
                  let locationKey2 = `homeShade${$mid}`
                  let value2 = common.getCookie(locationKey2)
                  if (value2) {
                    records = JSON.parse(value2)
                  }
                }

                for (var i = 0; i < records.length; i++) {
                  var rec = records[i]
                  if (rec.pid == res.d.pid && rec.id == res.d.id) { // 判断是否隐藏遮罩
                    if ((res.d.tt == 1) || (res.d.ug == 2 && uid != null && uid >0) || (res.d.ug == 3 && (uid == null || uid == 0))) {
                      isShow = false
                    }
                  }
                }

                if (isShow) {
                  var name = res.d.t || '',
                    imgUrl = common.formatImgUrl(res.d.p, 750, 800, 3, 100, 'png'),
                    linkUrl = res.d.rurl || ''
                  var imgList = res.d.spl && res.d.spl.length ? res.d.spl.map(m=> {return {imgUrl: common.formatImgUrl(m.p, 750, 800, 3, 100, '_row'),linkUrl: m.rurl,name: m.t}}) : []
                  that.setData({
                    hasShowMaskAD: true,
                    name: name,
                    imgUrl: imgUrl,
                    linkUrl: linkUrl,
                    imgList: imgList,
                    crrentIndex: 0,
                  })
                } else {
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
                  let locationKey = `homeShade${$mid}${uid}`
                  common.setCookieMinute(locationKey, JSON.stringify(records))
                  common.removeCookie(`homeShade${$mid}`)
                } else {
                  let locationKey = `homeShade${$mid}`
                  common.setCookieMinute(locationKey, JSON.stringify(records))
                }
              } catch (e) {}
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } catch (e) {
        console.log(e)
      }
    },
    stopPageScroll () {
      return
    },
    maskADClose () {
      this.setData({
        hasShowMaskAD: false,
      })
    },
    // 修改自定义setting集团商场
    setSetting () {
      this.data.setting = null
    },
    getHomeAD () {
      var that = this
      let data = { Mallid: getApp().globalData.mallId }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/XCGroupHomeADConfig`, data, {
        successCallback: res => {
          if (res && res.m === 1) {
            if (res.d && res.d.AdIcons && res.d.AdIcons.length > 0) {
              that.setData({
                hasShowMaskAD: true,
                imgList: res.d?.AdIcons?.map(n => ({
                  linkUrl: n.JumpUrl,
                  imgUrl: common.formatImgUrl(n.ImageUrl, 750, 800, 3, 100, 'png'),
                })),
              })
              return
            }
          }
          that.check(true)
        },
        errorCallback () {
          that.check(true)
        },
      })
    },
    handleSwiper (e) {
      this.setData({
        crrentIndex: e.detail.current,
      })
    },
  },
  ready () {
    this.getHomeAD()
    // this.check(true)
  },
})
