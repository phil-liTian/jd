// views/activity/joininfor/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const site = require('../../extra/page/site.js')
const {getActivityTicketConfig} = require('../apis/activity')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      bookingsId: '',
      orderIds: [],
      sessionIDList: [],
      isBuyActive: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      promotionID: -1,
      sessionID: -1,
      signInfoList: [],
      isMultiSession: false,
      freeOrScore: '',
      freeOrScoreDec: '免费参与',
      scoreUnit: 'none',
      scoreUnitDec: '积分+ ',
      price: 'none',
      priceDec: '',
      priceUnit: 'none',
      signUpDec: '立即报名',
      signUpStyle: '',
      isShowDiscountMcComfirm: false,
      isPayShow: false,
      signUpTitle: '提交成功',
      isMulti: false, // 是否多场次,
      promotionStartTime: '',
      promotionEndTime: '',
      actStartTime: '',
      ticketLen: 0,
      showPopup: false,
      checkedRule: false,
      modelSelected: [],
      breadTimes: false,
      selectedSessions: [],
      breadenterTimes: false,
      showAgree: true,
      hadWrited: false,
    },
    // 取消按钮
    cancel: function () {
      this.setData({
        hiddenmodalput: true,
      })
    },
    getActivityTicketConfig () {
      this.data.getActivityTicketConfigPromise = new Promise((resolve,reject) => {
        getActivityTicketConfig({
          id: this.options.id,
        }).then(res => {
          if(res?.d?.bizCode === 1) {
            const {data} = res.d
            this.setData({
              isBuyActive: !!data,
              bookingsId: data,
            })
            resolve()
          }else {
            reject()
          }
        }).catch(() => {
          reject()
        })
      })
    },
    readPolicy () {
      this.setData({
        showAgree: false,
        showPopup: false,
      })
    },
    hideAgrree () {
      this.setData({
        showAgree: true,
      })
    },
    checkRule () {
      this.setData({
        checkedRule: !this.data.checkedRule,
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
    breadSessionTimes () {
      this.setData({
        breadTimes: !this.data.breadTimes,
      })
    },
    breadEnterTimes () {
      this.setData({
        breadenterTimes: !this.data.breadenterTimes,
      })
    },
    showFill () {
      this.setData({
        showPopup: true,
      })
    },
    closePopup () {
      this.setData({
        showPopup: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    getGatherServiceId () {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'YDG_Ticket_Agreement',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
        successCallback: res => {
          if (res.m === 1) {
            const data = res.d
            this.getServiceDetailAndArticle(data.ConfigValue)
          }
        },
      })
    },
    getServiceDetailAndArticle (id) {
      const requestData = {
        MallID: getApp().globalData.mallId,
        id: id,
        ir: 1,
        ispreview: null,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, requestData, {
        successCallback: res => {
          this.setData({
            policyContent: res.d.c,
          })
        },
      })
    },

    onLoad (options) {
      this.getActivityTicketConfig()
      this.getGatherServiceId()
      let promotionID = options.id
      let isMulti = options.isMulti
      let sessionID = ''
      if (options.sessionid) {
        sessionID = options.sessionid
      }
      let isWriteRI = options.isWriteRI
      let isAudit = options.isAudit
      let persons = options.persons
      let modelSelected = JSON.parse(options.modelSelected)
      this.setData({
        jifen: getApp().globalData.jifen,
        scoreUnitDec: `${getApp().globalData.jifen}+ `,
        promotionID: promotionID,
        sessionID: sessionID,
        isAudit: isAudit,
        isWriteRI: isWriteRI,
        isMulti,
        modelSelected,
        persons,
        policyContent: '',
      })
      this.getActivityInfoConfirm()

      if (isWriteRI == 'true') {
        this.getSignUpInfo()
        this._getAgreement()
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
    },
    _getAgreement () {
      const postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCardSetting/GetForOpenCard`, postData, {
        successCallback: res => {
          console.log('协议', res)
          this.setData({
            policyContent: res.d.PrivacyAgreementContent,
          })
        },
      })
    },

    getActivityInfoConfirm () {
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
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
      }
      let sessionList = JSON.parse(common.getCookie(site.Cookie_ActivitySessionList))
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
            let promotionEndTime = common.dateFormat(res.d.EndTime, 'yyyy-MM-dd HH:mm')
            let actStartTime = common.dateFormat(res.d.StartTime, 'yyyy-MM-dd HH:mm')
            // let joinTime = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')

            payType = res.d.PayType
            var weekDay = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
            activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 160, 200, 1, 100, '_raw')
            let SessionComfirmList = res.d.SessionComfirmList // 场次数据
            for (let i = 0; i < SessionComfirmList.length; i++) {
              for (let j = 0; j < sessionList.length; j++) {
                if (SessionComfirmList[i].SessionID == sessionList[j].SessionID) {
                  let week = new Date(Date.parse(SessionComfirmList[i].SessionStartTime.replace(/-/g, '/')))
                  let joinWeek = weekDay[week.getDay()]
                  sessionList[j].SessionStartTime = SessionComfirmList[i].SessionStartTime
                  sessionList[j].SessionEndTime = SessionComfirmList[i].SessionEndTime
                  sessionList[j].EnterStartTime = SessionComfirmList[i].EnterStartTime
                  sessionList[j].EnterEndTime = SessionComfirmList[i].EnterEndTime
                  sessionList[j].date = common.dateFormat(SessionComfirmList[i].SessionStartTime, 'yyyy年MM月dd日')
                  sessionList[j].dotDate = common.dateFormat(SessionComfirmList[i].SessionStartTime, 'yyyy.MM.dd')
                  sessionList[j].startTimes = common.dateFormat(SessionComfirmList[i].SessionStartTime, 'HH:mm')
                  sessionList[j].endTimes = common.dateFormat(SessionComfirmList[i].SessionEndTime, 'HH:mm')
                  sessionList[j].enterDate = common.dateFormat(SessionComfirmList[i].EnterStartTime, 'yyyy年MM月dd日')
                  sessionList[j].enterStartTimes = common.dateFormat(SessionComfirmList[i].EnterStartTime, 'HH:mm')
                  sessionList[j].enterEndTimes = common.dateFormat(SessionComfirmList[i].EnterEndTime, 'HH:mm')
                  sessionList[j].joinWeek = joinWeek
                }
              }
            }
            const selectedSessions = sessionList.filter(ele => ele.Count > 0)
            console.log('sessionList', sessionList)
            that.setData({
              selectedSessions,
            })
            let joinTime = {}
            const SessionStartTime = SessionComfirmList[0]?.SessionStartTime
            const SessionEndTime = SessionComfirmList[0]?.SessionEndTime
            let week = new Date(Date.parse(SessionStartTime.replace(/-/g, '/')))
            // 场次时间
            const joinDate = common.dateFormat(SessionStartTime, 'yyyy.MM.dd')
            const joinWeek = weekDay[week.getDay()]
            const joinStartTimes = common.dateFormat(SessionStartTime, 'HH:mm')
            const joinEndTimes = common.dateFormat(SessionEndTime, 'HH:mm')
            const sessionD = common.dateFormat(SessionStartTime, 'yyyy年MM月dd日')

            // 入场时间
            const EnterStartTime = SessionComfirmList[0].EnterStartTime
            const EnterEndTime = SessionComfirmList[0].EnterEndTime

            const entDate = common.dateFormat(EnterStartTime, 'yyyy年MM月dd日')
            const entStartTime = common.dateFormat(EnterStartTime, 'HH:mm')
            const entEndTime = common.dateFormat(EnterEndTime, 'HH:mm')

            joinTime.joinDate = joinDate
            joinTime.joinWeek = joinWeek
            joinTime.joinStartTimes = joinStartTimes
            joinTime.joinEndTimes = joinEndTimes
            joinTime.sessionD = sessionD
            joinTime.entDate = entDate
            joinTime.entStartTime = entStartTime
            joinTime.entEndTime = entEndTime

            // sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日');
            // var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm');
            // var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm');
            // activityInfo.times = sessionDate + " " + w + " " + sessionStartTime + "-" + sessionEndTime;
            // let sessionType = res.d.SessionType;
            // if (sessionType == 3) {
            //   let start = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm');
            //   let end = common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm');
            //   activityInfo.times = start + " 至 " + end;
            // }
            let _bonus = res.d.DeductionBonus
            let _price = res.d.PayAmount
            if (payType == 0) {
              freeOrScoreDec = '免费参与'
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
            that.setData({
              SessionComfirmList,
              joinTime,
              actStartTime,
              payType: payType,
              promotionEndTime,
              promotionStartTime: promotionStartTime,
              activityInfo: activityInfo,
              freeOrScore: freeOrScore,
              freeOrScoreDec: freeOrScoreDec,
              scoreUnit: scoreUnit,
              price: price,
              priceUnit: priceUnit,
              priceDec: priceDec,
              scoreUnitDec: scoreUnitDec,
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
              } else {
              }
            },
          })
        },
      })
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
            if (signInfoList.length <= 0) {
            }
            for (var i in signInfoList) {
              let type = signInfoList[i].Type
              if (type == 4 || type == 5 || type == 14) {
                let modID = signInfoList[i].ID
                for (var n in signInfoList[i].OptionsRelationsCModel) {
                  signInfoList[i].OptionsRelationsCModel[n].modID = modID
                }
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
    _subData () {
      let isWriteRI = this.data.isWriteRI
      var signInfo = this.getReturnString()
      if (isWriteRI == 'true' && !common.isNullOrEmpty(signInfo) && !signInfo) {
        return false
      }
      this.setData({
        hadWrited: true,
        showPopup: false,
      })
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
    async submitSignUp () {
      let isWriteRI = this.data.isWriteRI
      let signUpDec = this.data.signUpDec
      let signUpStyle = this.data.signUpStyle
      let payType = this.data.payType
      let isAudit = this.data.isAudit

      var signInfo = this.getReturnString()
      let that = this
      if (isWriteRI == 'true' && !common.isNullOrEmpty(signInfo) && !signInfo) {
        return false
      }
      const checkedRule = this.data.checkedRule
      if (!checkedRule && isWriteRI == 'true') {
        common.showToast('请先勾选用户隐私条款')
        return
      }
      signUpDec = '提交中...'
      signUpStyle = 'disabled'
      wx.showLoading({
        title: '提交中',
        mask: true,
      })
      this.setData({
        signUpDec: signUpDec,
        signUpStyle: signUpStyle,
      })
      var url = `${api.ApiRootUrl_Hui_Activity}SignUp`
      let isMulti = this.data.isMulti
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        PromotionName: this.data.activityInfo.PromotionName,
        PromotionStartTime: this.data.promotionStartTime,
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
      try{
        await this.data.getActivityTicketConfigPromise
      }catch (e){
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res && res.d && res.d.SignResult) {
            wx.hideLoading()
            //
            const {isBuyActive} = that.data
            let isShowDiscountMcComfirm = true
            let isPayShow = false
            let signUpResult = ''
            let signUpTitle = '提交成功'
            if (payType == 0) {
              // 无积分无金额
              if (isAudit == 'true') {
                // 需要审核
                signUpResult = '请耐心等待审核结果'
              } else {
                if(isBuyActive) {
                  // 无需审核
                  signUpTitle = '预约成功'
                  signUpResult = '已成功预约，请留意入场时间以免错过精彩活动'
                }else {
                  // 无需审核
                  signUpTitle = '购买成功'
                  signUpResult = '已成功购票，请尽快预约参与场次以免错过精彩活动'
                }

              }
            } else if (payType == 1) {
              // 积分支付
              if (isAudit == 'true') {
                // 需要审核
                signUpResult = `请耐心等待审核结果，若未审核成功，系统将自动退还已支付的${getApp().globalData.jifen}`
              } else {
                // 无需审核
                signUpTitle = '报名成功'
                signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
              }
            } else if (payType == 2 || payType == 3) {
              // 金额支付 混合支付
              let parUrl = res.d.PayUrl
              isPayShow = true
              isShowDiscountMcComfirm = false
              let id = that.getQueryString(parUrl, 'id')
              that.popPay.accquireOrderInfo(id)
            }
            let signUpDetail =
              `${that.domain 
              }a/hui/${ 
              getApp().globalData.mallId 
              }/activity/SignUpDetail?id=${ 
              that.data.promotionID 
              }&oid=${ 
              res.d.OrderID 
              }&sessionid=${ 
              res.d.SessionID}`
            that.setData({
              orderIds: res.d.OrderIDList,
              sessionIDList: res.d.SessionIDList,
              signUpTitle: signUpTitle,
              signUpDetail: signUpDetail,
              signUpResult: signUpResult,
              isPayShow: isPayShow,
              isShowDiscountMcComfirm: isShowDiscountMcComfirm,
            })
          } else {
            that.showFail(res, '提交失败')
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          if (res.m == 329) {
            wx.showModal({
              content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
              success: function (res) {
                if (res.confirm) {
                  // 这里是点击了确定以后
                  let redirectUrl = `${that.domain}a/custom/${getApp().globalData.mallId}/ydg/detail?id=${that.data.promotionID}`
                  let Bindmobile = `${that.domain}a/user/${getApp().globalData.mallId}/bindmobile?redirectUrl=${redirectUrl}`
                  common.goRoutePage(Bindmobile)
                } else {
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
                } else {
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
      const {isBuyActive, signUpDetail,bookingsId, orderIds,sessionIDList} = this.data
      if(isBuyActive) {
        const {domain,mallId} = getApp().globalData
        common.goRoutePage(`${domain}a/hui/${mallId}/activity/detailV2?id=${bookingsId}&buyIds=${JSON.stringify(orderIds)}&buySessionId=${JSON.stringify(sessionIDList)}&buyActivityId=${this.options.id}`)
        return
      }
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },
    backToList () {
      const {domain, mallId} = getApp().globalData
      const {orderIds, isBuyActive,sessionIDList} = this.data
      if(!isBuyActive) {
        wx.navigateBack({
          delta: 2,
        })
        return
      }

      if(orderIds?.length === 1){

        common.goRoutePage( `${domain}a/hui/${mallId}/activity/SignUpDetail?id=${this.options.id}&oid=${orderIds[0]}&sessionid=${sessionIDList[0]}`, 'redirectTo')
        return
      }
      let list = `${domain}a/hui/${mallId}/activity/SignUpRecord`
      common.goRoutePage(list, 'redirectTo')
    },
    showFail: function (res, message) {
      if (message) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: message,
        })
      } else {
        if (res.m == 505) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '所有剩余场次您均已报名参与',
          })
        } else if (res.m == 508) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '太火爆了，所有场次均已报满',
          })
        } else if (res.m == 520) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '来晚了一步，所有场次报名时间已结束',
          })
        } else if (res.m == 523) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: `您的${getApp().globalData.jifen}不足，无法报名`,
          })
        } else {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      }
      this.setData({
        signUpDec: '提交失败',
        btnStartStyle: 'disabled',
      })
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
  })
)
