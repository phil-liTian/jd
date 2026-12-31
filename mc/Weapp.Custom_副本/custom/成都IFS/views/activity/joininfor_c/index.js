// views/activity/joininfor/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const site = require('../utils/site')

import initAreaPicker, { getAreaData, showAreaPicker } from '../../../template/AreaPicker/index'

let initAddr = ''
let initAddrCode = ''
import rmb2PointsConfig from '../../../extra/extraUtils/rmb2PointsConfig'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pointDiscountParams: {},
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      promotionID: -1,
      sessionID: -1,
      signInfoList: [],
      isMultiSession: false,
      freeOrScore: '',
      freeOrScoreDec: '',
      scoreUnit: 'none',
      scoreUnitDec: '积分+ ',
      price: 'none',
      priceDec: '',
      priceUnit: 'none',
      signUpDec: '立即报名',
      signUpStyle: '',
      isPayShow: false,
      signUpTitle: '提交成功',
      isMulti: false, // 是否多场次
      areaPicker: { address: '', codes: '' },
      authApplyId: '', // 消息订阅通知返回的业务id
      numbers: 1,
      isFree: false,
      showOrderInfo: false,
      showSignInfo: false,
      bonus: 0,
    },
    // 取消按钮
    cancel: function () {
      this.setData({
        hiddenmodalput: true,
      })
    },
    // 确认
    confirm: function () {
      this.setData({
        hiddenmodalput: true,
      })
    },
    // 弹框
    poparch () {
      this.setData({
        hiddenmodalput: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */

    onLoad: async function (options) {
      let promotionID = options.id
      let isMulti = options.isMulti
      let sessionID = ''
      if (options.sessionid) {
        sessionID = options.sessionid
      }
      let isWriteRI = options.isWriteRI
      let isAudit = options.isAudit
      this.setData({
        jifen: getApp().globalData.jifen,
        scoreUnitDec: `${getApp().globalData.jifen}+ `,
        promotionID: promotionID,
        authApplyId: options.authApplyId ? options.authApplyId : '',
        sessionID: sessionID,
        isAudit: isAudit,
        isWriteRI: isWriteRI,
        isMulti,
      })
      this.data.rmb2PointsRatio = await rmb2PointsConfig()
      this.getActivityInfoConfirm()
      this.getUserAndMallCard()
      if (isWriteRI == 'true') {
        this.getSignUpInfo()
        this.setData({
          showSignInfo: true,
        })
      } else {
        this.setData({
          showOrderInfo: true,
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.popPay = this.selectComponent('#popPay')
      initAreaPicker({
        // hideDistrict: true, // 是否隐藏区县选择栏，默认显示
      })
    },

    getActivityInfoConfirm: function () {
      let promotionID = this.data.promotionID
      let sessionID = this.data.sessionID
      let activityInfo = this.data.activityInfo
      let promotionStartTime = this.data.promotionStartTime
      let freeOrScore = this.data.freeOrScore
      let freeOrScoreDec = this.data.freeOrScoreDec
      let scoreUnit = this.data.scoreUnit
      let price = this.data.price
      let priceUnit = this.data.priceUnit
      let payType = this.data.payType
      let priceDec = this.data.priceDec
      let scoreUnitDec = this.data.scoreUnitDec
      let isMulti = this.data.isMulti
      let numbers = this.data.numbers
      let isFree = this.data.isFree
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
      }
      if (isMulti) {
        postData.ChoiseSessionList = common.getCookie(site.Cookie_ActivitySessionList)
      } else {
        postData.SessionID = sessionID
      }
      let that = this
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}ActivityInfoConfirm`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            activityInfo = res.d
            promotionStartTime = res.d.StartTime
            payType = res.d.PayType
            var weekDay = ['星期天', '星期一', '星期二', '星期三', '星期四', '星期五', '星期六']
            var sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd')
            var week = new Date(Date.parse(sessionDate.replace(/-/g, '/')))
            var w = weekDay[week.getDay()]
            sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日')
            var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm')
            var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm')
            activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 256, 256, 1, 100, '_raw')
            activityInfo.times = `${sessionDate} ${w} ${sessionStartTime}-${sessionEndTime}`
            let sessionType = res.d.SessionType
            if (sessionType == 3) {
              let start = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm')
              let end = common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm')
              activityInfo.times = `${start} 至 ${end}`
            }
            let _bonus = res.d.DeductionBonus
            let _price = res.d.PayAmount
            if (payType == 0) {
              freeOrScoreDec = '免费参与'
              isFree = true
            } else if (payType == 1) {
              // 积分支付
              freeOrScoreDec = _bonus
              scoreUnit = 'display'
              scoreUnitDec = getApp().globalData.jifen
            } else if (payType == 2) {
              // 金额支付
              freeOrScore = 'none'
              price = 'display'
              priceUnit = 'display'
              priceDec = _price
            } else if (payType == 3) {
              // 混合支付
              scoreUnit = 'display'
              price = 'display'
              priceUnit = 'display'
              freeOrScoreDec = _bonus
              priceDec = _price
            }
            let sessionComfirmList = activityInfo.SessionComfirmList
            if (sessionComfirmList && sessionComfirmList.length > 0) {
              numbers = sessionComfirmList.length
              sessionComfirmList.forEach(item => {
                item.enterTimes = that.getSessionTimeInfo(item.EnterStartTime, item.EnterEndTime)
                item.sessionTimes = that.getSessionTimeInfo(item.SessionStartTime, item.SessionEndTime)
              })
            }
            freeOrScoreDec = Math.floor(_bonus + that.data.rmb2PointsRatio * _price )
            that.data.discountAmount = Math.floor(_price * that.data.rmb2PointsRatio)
            that.setData({
              payType: payType,
              promotionStartTime: promotionStartTime,
              activityInfo: activityInfo,
              freeOrScore: freeOrScore,
              freeOrScoreDec: freeOrScoreDec,
              scoreUnit: scoreUnit,
              price: price,
              priceUnit: priceUnit,
              priceDec: priceDec,
              scoreUnitDec: scoreUnitDec,
              numbers,
              isFree,
              pointDiscountParams: {
                BusiType: 3,
                ExtendFields: JSON.stringify({PromotionID: res.d.PromotionID}),
              },
            })
          }
        },
        errorCallback: function (res) {
          wx.showModal({
            content: res.e,
            success: function (res) {
              if (res.confirm) {
                // 这里是点击了确定以后
                let promotion = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`
                common.goRoutePage(promotion)
              }
            },
          })
        },
      })
    },

    getUserAndMallCard: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            that.setData({
              bonus: res.d.Bonus,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    getSessionTimeInfo: function (start, end) {
      let weekDay = ['星期天', '星期一', '星期二', '星期三', '星期四', '星期五', '星期六']
      let sDate = common.dateFormat(start, 'yyyy-MM-dd')
      let day = new Date(Date.parse(sDate.replace(/-/g, '/')))
      let week = weekDay[day.getDay()]
      let date = common.dateFormat(start, 'yyyy年MM月dd日')
      let time = `${common.dateFormat(start, 'HH:mm')} - ${common.dateFormat(end, 'HH:mm')}`
      return `${date} ${week} ${time}`
    },

    getSignUpInfo: function () {
      let signInfoList = this.data.signInfoList
      let promotionID = this.data.promotionID
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSignUpInfo`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            signInfoList = res.d.SignInfoList
            for (var i in signInfoList) {
              let type = signInfoList[i].Type
              if (type == 4 || type == 5 || type == 14) {
                let modID = signInfoList[i].ID
                for (var n in signInfoList[i].OptionsRelationsCModel) {
                  signInfoList[i].OptionsRelationsCModel[n].modID = modID
                }
              }
              if (type == 8) {
                getAreaData()
              }
            }
            that.setData({
              signInfoList: signInfoList,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    bindKeyInput (e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 1:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindNumberInput (e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 9:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindTextareaInput (e) {
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 2:
            if (id == signInfoList[i].ID) {
              signInfoList[i].inputValue = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    bindDropDownChange (e) {
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 7:
            if (id == signInfoList[i].ID) {
              signInfoList[i].index = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    bindDateChange (e) {
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 6:
            if (id == signInfoList[i].ID) {
              signInfoList[i].date = e.detail.value
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    /**
     * 点击选择地区
     */
    getSelecedData: function (e) {
      if (this.data.areaPicker._bottom == '0px') {
        return
      }
      var id = e.currentTarget.dataset.id
      showAreaPicker({
        defaultValue: this.data.areaPicker.address,
        defaultCodes: this.data.areaPicker.codes,
      })
      this.data.areaPicker._bottom = '0px'
      this.setData({
        areaPicker: this.data.areaPicker,
        areaPickerID: id,
      })
    },

    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function () {
      initAddr = this.data.areaPicker.address.replace(/ /g, ',')
      initAddrCode = this.data.areaPicker.codes.replace(/ /g, ',')
      this.setData({
        initAddr,
        'areaPicker._bottom': '-100%',
      })
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 8:
            if (this.data.areaPickerID == signInfoList[i].ID) {
              signInfoList[i].location = initAddr
              signInfoList[i].codes = initAddrCode
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function () {
      this.setData({
        'areaPicker._bottom': '-100%',
        'areaPicker.address': initAddr.replace(/,/g, ' '),
        'areaPicker.codes': initAddrCode.replace(/,/g, ' '),
      })
    },

    bindRegionChange: function (e) {
      var id = e.currentTarget.dataset.id
      // console.log(e.detail);
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 8:
            if (id == signInfoList[i].ID) {
              signInfoList[i].location = `${e.detail.value[0]},${e.detail.value[1]},${e.detail.value[2]}`
              signInfoList[i].codes = `${e.detail.code[0]},${e.detail.code[1]},${e.detail.code[2]}`
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },

    multiSelect (e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 5:
            if (id == signInfoList[i].ID) {
              if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
              } else {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    checkBox (e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 14:
            if (id == signInfoList[i].ID) {
              if (signInfoList[i].OptionsRelationsCModel[index].ischecked) {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = ''
              } else {
                signInfoList[i].OptionsRelationsCModel[index].ischecked = 'checked'
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    // radio{
    checkedRadio: function (e) {
      var index = e.currentTarget.dataset.index
      var id = e.currentTarget.dataset.id
      let signInfoList = this.data.signInfoList
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 4:
            if (id == signInfoList[i].ID) {
              for (var n in signInfoList[i].OptionsRelationsCModel) {
                if (index == n) {
                  signInfoList[i].OptionsRelationsCModel[n].ischecked = 'selecked'
                } else {
                  signInfoList[i].OptionsRelationsCModel[n].ischecked = ''
                }
              }
            }
        }
      }
      this.setData({
        signInfoList: signInfoList,
      })
    },
    uploadimg (e) {
      var that = this
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 10:
            if (id == signInfoList[i].ID) {
              wx.chooseImage({
                count: 1,
                sizeType: ['original', 'compressed'],
                sourceType: ['album', 'camera'],
                success (res) {
                  // tempFilePath可以作为img标签的src属性显示图片
                  var tempFilePath = res.tempFilePaths[0]
                  wx.getFileSystemManager().readFile({
                    filePath: tempFilePath, // 选择图片返回的相对路径
                    encoding: 'base64', // 编码格式
                    success: function (res) {
                      var base64 = res.data
                      signInfoList[i].imgsrc = `data:image/jpg;base64,${base64}`
                      common.uploadBase64(null, 'sp_mall', `data:image/jpg;base64,${base64}`, {
                        successCallback: function (res) {
                          let imgUrl = `sp_mall/${res.filePath}`
                          signInfoList[i].imgUrl = imgUrl
                          that.setData({
                            signInfoList: signInfoList,
                          })
                        },
                        errorCallback: function (res) {
                          console.log(res)
                        },
                      })
                    },
                  })
                },
              })
              return
            }
        }
      }
    },
    clearimg (e) {
      let that = this
      let signInfoList = this.data.signInfoList
      var id = e.currentTarget.dataset.id
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        switch (signInfoList[i].Type) {
          case 10:
            if (id == signInfoList[i].ID) {
              signInfoList[i].imgsrc = ''
              ;(signInfoList[i].imgUrl = ''),
                that.setData({
                  signInfoList: signInfoList,
                })
              return
            }
        }
      }
    },
    checkSignInfo: function () {
      let isWriteRI = this.data.isWriteRI
      var signInfo = this.getReturnString()
      if (isWriteRI == 'true' && !common.isNullOrEmpty(signInfo) && !signInfo) {
        return false
      }
      this.setData({
        showOrderInfo: true,
        showSignInfo: false,
      })
    },
    submitSignUp () {
      if (this.data.signUpStyle === 'disabled') {
        return
      }
      const {bonus,discountAmount, payBonus} = this.data
      if(bonus < payBonus - discountAmount) {
        common.showToast('您的积分不足')
        return
      }


      let isWriteRI = this.data.isWriteRI
      let signUpDec = this.data.signUpDec
      let signUpStyle = this.data.signUpStyle
      let payType = this.data.payType
      var signInfo = this.getReturnString()
      let that = this

      signUpDec = '提交中...'
      signUpStyle = 'disabled'
      this.setData({
        signUpDec: signUpDec,
        signUpStyle: signUpStyle,
      })
      var url = `${api.ApiRootUrl_Hui_Activity}SignUp`
      // var postData = {
      //   MallID: app.globalData.mallId,
      //   PromotionID: this.data.promotionID,
      //   PromotionName: this.data.activityInfo.PromotionName,
      //   PromotionStartTime: this.data.promotionStartTime,
      //   SessionID: this.data.sessionID
      // };
      let isMulti = this.data.isMulti
      let authApplyId = this.data.authApplyId
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        PromotionName: this.data.activityInfo.PromotionName,
        PromotionStartTime: this.data.promotionStartTime,
        RightsList: that.data.discountPointRights,
      }
      if (authApplyId) {
        postData.AuthApplyId = authApplyId
      }
      if (isMulti) {
        postData.ChoiseSessionList = common.getCookie(site.Cookie_ActivitySessionList)
      } else {
        postData.SessionID = this.data.sessionID
      }
      if (isWriteRI == 'true') {
        postData.SignUpInfo = signInfo
        url = `${api.ApiRootUrl_Hui_Activity}ActivitySignUpWithSignInfo`
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res && res.d && res.d.SignResult) {
            // common.goRoutePage(signUpResult);
            let isPayShow = false
            if ((+payType === 2 || +payType === 3 ) && res.d.IsNeedFee) {
              // 金额支付 混合支付
              let parUrl = res.d.PayUrl
              isPayShow = true
              let id = that.getQueryString(parUrl, 'id')
              that.popPay.accquireOrderInfo(id)
            } else {
              let result = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/payresult?pid=${that.data.promotionID}`
              common.goRoutePage(result)
              return
            }
            let signUpDetail = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${that.data.promotionID}&oid=${
              res.d.OrderID
            }&sessionid=${res.d.SessionID}`
            that.setData({
              signUpDetail: signUpDetail,
              isPayShow: isPayShow,
            })
          } else {
            that.setData({
              signUpDec: '立即报名',
              // signUpStyle: '',
            })
            that.showFail(res)
          }
        },
        errorCallback: function (res) {
          that.setData({
            signUpDec: '立即报名',
            // signUpStyle: '',
          })
          if (res.m == 329) {
            wx.showModal({
              content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
              success: function (res) {
                if (res.confirm) {
                  // 这里是点击了确定以后
                  let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                  let Bindmobile = `${that.domain}a/user/${getApp().globalData.mallId}/bindmobile?redirectUrl=${redirectUrl}`
                  common.goRoutePage(Bindmobile)
                }
              },
            })
          } else if (res.m == 403) {
            wx.showModal({
              content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
              success: function (res) {
                if (res.confirm) {
                  // 这里是点击了确定以后
                  let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                  let Obc = `${that.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${redirectUrl}`
                  common.goRoutePage(Obc)
                }
              },
            })
          } else {
            that.showFail(res)
          }
        },
      })
    },
    getQueryString: function (parUrl, name) {
      var reg = new RegExp(`(^|&)${name}=([^&]*)(&|$)`, 'i')
      var num = parUrl.indexOf('?')
      parUrl = parUrl.substr(num + 1).match(reg)
      if (parUrl != null) return unescape(parUrl[2])
      return null
    },

    closepay: function () {
      this.setData({
        isShow: false,
      })
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },

    checkDetail: function () {
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },
    showFail: function (res) {
      if (res.m == 505 || res.m == 508 || res.m == 520 || res.m == 523) {
        let result = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/payresult?m=${res.m}`
        common.goRoutePage(result)
      } else {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      }
    },
    getReturnString: function () {
      let signInfoList = this.data.signInfoList
      let settings = []
      if (signInfoList.length <= 0) {
        return
      }
      for (var i in signInfoList) {
        if (signInfoList[i].IsMust) {
          let type = signInfoList[i].Type
          if (type == 1 || type == 2 || type == 9) {
            let inputValue = signInfoList[i].inputValue
            if (common.isNullOrEmpty(inputValue)) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请输入${signInfoList[i].Desc}` })
              return false
            }
            if (!(signInfoList[i].MaxLength == 0 && signInfoList[i].MinLength == 0)) {
              if (inputValue.length < signInfoList[i].MinLength || inputValue.length > signInfoList[i].MaxLength) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: `请输入${signInfoList[i].Desc}的指定长度为${signInfoList[i].MinLength}至${signInfoList[i].MaxLength}`,
                })
                return false
              }
            }
          } else if (type == 4 || type == 5 || type == 14) {
            let isHaveChecked = false
            for (var n in signInfoList[i].OptionsRelationsCModel) {
              if (!common.isNullOrEmpty(signInfoList[i].OptionsRelationsCModel[n].ischecked)) {
                isHaveChecked = true
              }
            }
            if (!isHaveChecked) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请选择${signInfoList[i].Desc}` })
              return false
            }
          } else if (type == 6) {
            let date = signInfoList[i].date
            if (common.isNullOrEmpty(date)) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请选择${signInfoList[i].Desc}` })
              return false
            }
          } else if (type == 8) {
            let location = signInfoList[i].location
            if (common.isNullOrEmpty(location)) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请选择${signInfoList[i].Desc}` })
              return false
            }
          } else if (type == 7) {
            let index = signInfoList[i].index
            if (common.isNullOrEmpty(index)) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请选择${signInfoList[i].Desc}` })
              return false
            }
          } else if (type == 10) {
            let imgsrc = signInfoList[i].imgsrc
            if (common.isNullOrEmpty(imgsrc)) {
              wx.showToast({ icon: 'none', duration: 2000, title: `请选择${signInfoList[i].Desc}` })
              return false
            }
          }
        }
        let each = {}
        each.ID = signInfoList[i].ID
        each.Name = signInfoList[i].Name
        each.PromotionSignFieldType = signInfoList[i].PromotionSignFieldType
        each.Desc = signInfoList[i].Desc
        each.Key = this.getKey(signInfoList[i])
        each.Value = this.getValue(signInfoList[i])
        settings.push(each)
      }
      return JSON.stringify(settings)
    },
    getKey: function (field) {
      let type = field.Type
      if (type == 1 || type == 2 || type == 6 || type == 7 || type == 9 || type == 10) {
        return ''
      } else if (type == 4) {
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
            return field.OptionsRelationsCModel[i].ID
          }
        }
      } else if (type == 5 || type == 14) {
        var arr = []
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
            arr.push(field.OptionsRelationsCModel[i].ID)
          }
        }
        return arr.join()
      } else if (type == 8) {
        return field.codes || ''
      }
    },
    getValue: function (field) {
      let type = field.Type
      if (type == 1 || type == 2 || type == 9) {
        return field.inputValue
      } else if (type == 4) {
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'selecked') {
            return field.OptionsRelationsCModel[i].Name
          }
        }
      } else if (type == 5 || type == 14) {
        var arr = []
        for (var i in field.OptionsRelationsCModel) {
          if (field.OptionsRelationsCModel[i].ischecked == 'checked') {
            arr.push(field.OptionsRelationsCModel[i].Name)
          }
        }
        return arr.join()
      } else if (type == 6) {
        return field.date || ''
      } else if (type == 7) {
        if (field.index) {
          return field.OptionsRelationsCModel[field.index].Name
        } else {
          return ''
        }
      } else if (type == 8) {
        return field.location || ''
      } else if (type == 10) {
        return field.imgUrl || ''
      }
    },
    getDiscountPoint (e) {
      const {RightsList, discountAmount} = e.detail
      this.data.discountPointRights = [{
        ...RightsList[0],
        Amount: this.data.discountAmount,
      }]
      this.setData({
        discountValue: discountAmount,
      })
    },
  })
)
