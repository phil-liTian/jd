
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    windowHeight:
      getApp().globalData.windowHeight -
      getApp().globalData.statusBarHeight -
      44,
    Gender: -1,
    sexIndex: '',
    marryIndex: '',
    sexData: [{
      name: "男",
      type: 1
    }, {
      name: "女",
      type: 2
    }],
    Marital: -1,   //婚姻
    marrydata: [{
      name: "未婚",
      type: 0
    }, {
      name: "已婚",
      type: 1
    }, {
      name: "保密",
      type: 2
    }],
    bitrh: '',
    Birthday: '',
    UserName: '',
    Remark4: '',   //银行卡号
    checkResult: -1,
    birthEnd: '2005-01-01',
    startYear: '',
    showBirthDay: true,
    imgHeiht: ''
  },
  bindName(e) {
    this.setData({
      UserName: e.detail.value
    })
  },
  bindCardNo(e) {
    this.setData({
      Remark4: e.detail.value
    })
  },
  pickSex(e) {
    const index = e.detail.value;
    this.setData({
      Gender: this.data.sexData[index].type,
    })
  },
  pickBirth(e) {
    console.log(e)
    this.setData({
      Birthday: e.detail.value,
      bitrh: e.detail.value + ' ' + '00:00:00'
    })
  },
  pickMarry(e) {
    const index = e.detail.value;
    this.setData({
      Marital: this.data.marrydata[index].type
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
  },
  //转化手机号
  transMobile(mobile) {
    const firstFive = mobile.substr(0, 5)
    const lastFive = mobile.substr(-5)
    const ranStr = this.makeRandomStr()
    const sixNum = mobile[5]
    const needMobile = `${lastFive}${ranStr}${sixNum}${firstFive}`
    return needMobile
  },
  makeRandomStr() {
    var text = "";
    var possible = "abcdefghijklmnopqrstuvwxyz0123456789";

    for (var i = 0; i < 3; i++)
      text += possible.charAt(Math.floor(Math.random() * possible.length));

    return text;
  },
  subData: common.throttle(function () {

    const self = this;
    const UserName = this.data.UserName
    const Gender = this.data.Gender
    const Birthday = this.data.bitrh
    const Marital = this.data.Marital
    const Remark4 = this.data.Remark4
    const params = {
      UserName,
      Gender,
      Birthday,
      Marital,
      Remark4,
      Mallid: getApp().globalData.mallId,
    }
    if (!UserName) {
      common.showToast('请填写姓名')
      return
    } else if (Gender == -1) {
      common.showToast('请选择性别')
      return
    } else if (!Birthday) {
      common.showToast('请选择出生日期')
      return
    } else if (Marital == -1) {
      common.showToast('请选择婚姻状况')
      return
    } else if (!Remark4) {
      common.showToast('请填写银行卡号后六位')
      return
    } else if (Remark4.length != 6) {
      common.showToast('请填写银行卡号后六位')
      return
    }
    var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile);
    var openId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName);
    const userMobile = this.transMobile(cookieMobile)
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/UpdateBankMember`, params, {
      successCallback: (res) => {
        common.showToast('提交成功')
        console.log(`/pages/home/home?iopenid=${openId}&uskey=${userMobile}&source=ITDXCX`, "跳转链接")
        wx.navigateToMiniProgram({
          appId: 'wx7caef7c53b14fe7a',
          path: `/pages/home/home?iopenid=${openId}&uskey=${userMobile}&source=ITDXCX`,
          // envVersion:'trial',
          success(res) {
            // 打开成功
          }
        })
      },
      errorCallback: (err) => {
        common.showToast(err.e)
      }
    })
  }, 1500),

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    const params = {
      Mallid: getApp().globalData.mallId,
    }
    var showOptions = wx.getEnterOptionsSync();
    console.log("==========================建行=============================")
    console.log(showOptions)
    console.log("==========================建行=============================")
    if (showOptions.scene == 1038) {
      var referrerInfo = showOptions.referrerInfo || {}
      if (referrerInfo.appId == "wx7caef7c53b14fe7a") {
        var extraData = referrerInfo.extraData || {}
        if (extraData.iopenid) {
          if (extraData.checkResult == 0) {
            wx.showModal({
              title: "",
              content: "验证成功",
              showCancel: false,
              confirmText: "首页",
              success: function (res) {
                if (res.confirm) {
                  common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`)
                } else {
                  console.log('用户点击取消')
                }
              }
            })
          } else {
            common.showToast('验证失败')
          }
          params.Source = 'ITDXCX'
          params.MiniOpenID = extraData.iopenid || ""
          params.VerifyStatus = extraData.checkResult
        } else {
          common.showToast('验证失败')
        }
      }
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetBankMember`, params, {
      successCallback: (res) => {
        if (res.d) {
          if (res.d.VerifyStatus == 0) {
            if (res.d.UserName) {
              this.setData({
                UserName: res.d.UserName
              })
            }
            if (res.d.Birthday) {
              const dat = res.d.Birthday.substr(0, 10)
              this.setData({
                Birthday: dat,
                bitrh: res.d.Birthday,
              })
            } else {
              const CurDate = new Date()
              const nearYear = CurDate.getFullYear() - 25
              this.setData({
                Birthday: `${nearYear}-01-01`,
                showBirthDay: false
              })
            }
            if (res.d.Gender != null && res.d.Gender != 0) {
              const sexIndex = this.data.sexData.findIndex((item, index) => res.d.Gender == index + 1)
              console.log('sexIndex', sexIndex)
              this.setData({
                sexIndex,
                Gender: res.d.Gender
              })
            }
            if (res.d.Marital != null) {
              const marryIndex = this.data.marrydata.findIndex((item, index) => res.d.Marital == index)

              this.setData({
                Marital: res.d.Marital,
                marryIndex
              })
            }
            if (res.d.Remark4) {
              this.setData({
                Remark4: res.d.Remark4
              })
            }
          }
          this.setData({
            checkResult: res.d.VerifyStatus
          })
        }
      },
      errorCallback: (err) => {
        common.showToast(err.e)
      }
    })
  },
}))