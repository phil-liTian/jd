// views/activity/detail/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    promotionID: -1,
    activityInfo: {}, // 活动详情
    promotionStartTime: '', // 活动开始时间
    isshowfir: true, // 默认显示第一页
    pickIsShow: false,
    pickchoicelist: [],
    pickIndex: '',
    actiinfo: { actiname: '', actitel: '' }, // 报名信息
    isshowreserve: false,// 默认不展示弹框

    div_signUpInfo: 'none', // 报名说明是否隐藏
    p_DeductionBonusInfo: 'none', // 报名要求是否隐藏
    p_AuditInfo: 'none', // 审核要求是否隐藏
    p_ConditionInfo: 'none', // 报名条件是否隐藏
    span_DeductionBonus: 'display',
    span_DeductionBonusUnit: 'none',
    span_DeductionPrice: 'none',
    span_DeductionPriceUnit: 'none',
    span_DeductionBonus2: 'none',
    btnStart: 'none',
    freeOrScore: '',
    scoreUnit: 'none',
    price: 'none',
    priceUnit: 'none',
    btnStartStyle: '',
    scoreUnitDec: ' 积分',
    freeOrScoreDec: '免费参与',
    btnStartDec: '立即预约',
    spanSignUp: '报名需扣减',
    span_DeductionBonus2Dec: '，若未通过审核，则会返还积分',
    span_DeductionBonusUnitDec: '积分+',
    onlyScore: false,
    sessionID: -1,
    isWriteRI: false,
    signUpDec: '立即报名',
    pickItem: {}, // 当前选中场次
    beginShare: false,
    userInfo: '',// 用户信息
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let promotionID = options.id
    this.setData({
      jifen: getApp().globalData.jifen,
      promotionID: promotionID,
    })
    this.getActivityInfo()
    this.getChoiceList() // 获取场次信息
    this.getPersonInfo() // 获取个人信息
    console.log(',,,,,,,', getCurrentPages())
  },

  // 获取活动详情
  getActivityInfo () {
    let div_signUpInfo = this.data.div_signUpInfo
    let p_AuditInfo = this.data.p_AuditInfo
    let p_DeductionBonusInfo = this.data.p_DeductionBonusInfo
    let p_ConditionInfo = this.data.p_ConditionInfo
    let span_DeductionBonus = this.data.span_DeductionBonus
    let span_DeductionBonusUnit = this.data.span_DeductionBonusUnit
    let span_DeductionPrice = this.data.span_DeductionPrice
    let span_DeductionPriceUnit = this.data.span_DeductionPriceUnit
    let span_DeductionBonus2 = this.data.span_DeductionBonus2
    let span_DeductionBonus2Dec = this.data.span_DeductionBonus2Dec
    let span_DeductionBonusUnitDec = this.data.span_DeductionBonusUnitDec
    let spanSignUp = this.data.spanSignUp
    let btnStart = this.data.btnStart
    let btnStartStyle = this.data.btnStartStyle
    let btnStartDec = this.data.btnStartDec
    let freeOrScore = this.data.freeOrScore
    let scoreUnit = this.data.scoreUnit
    let price = this.data.price
    let priceUnit = this.data.priceUnit
    let scoreUnitDec = this.data.scoreUnitDec
    let freeOrScoreDec = this.data.freeOrScoreDec

    var that = this
    wx.removeStorageSync('SignInfo')
    var postData = {
      MallID: app.globalData.mallId,
      PromotionID: this.data.promotionID,
      UserToken: common.getAuthToken(),
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivityInfo`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var promo = res.d
          // 头图
          promo.Photo = common.formatImgUrl(promo.Photo, 750, 340, 1, 100)
          let dtime = `${common.dateFormat(promo.StartTime, 'yyyy.MM.dd')} ~ ${common.dateFormat(promo.EndTime, 'yyyy.MM.dd')}`
          let stime = `${common.dateFormat(promo.StartTime, 'HH:mm')} ~ ${common.dateFormat(promo.EndTime, 'HH:mm')}`
          promo.dtime = dtime
          promo.stime = stime
          let promotionStartTime = promo.StartTime
          if (promo.IsNeedSignUp) {
            let actNumber = ''
            if (promo.IsAudit) {
              actNumber = `限${promo.TotalCountLimit}人`
            } else {
              if (promo.TotalCountLimit) {
                actNumber = `剩余${promo.TotalCountLimit - promo.SignCount}人`
              }
              if (promo.IsFulled) { // 报名是否已经报满(True：已满；False：未满)
                actNumber = '已满额'
              }
            }
            if (promo.IsSessionSignFull) {
              actNumber = '活动名额已满'
            }
            promo.actNumber = actNumber
          }
          // 活动说明
          if (promo.IsNeedSignUp && (promo.IsNeedCardType || promo.IsBindMobile || promo.IsDeductionBonus || promo.IsAudit || promo.IsNeedFee)) {
            div_signUpInfo = 'display'
            // 报名条件
            let conditionDesc = ''
            // 绑定手机号
            if (promo.IsBindMobile) {
              p_ConditionInfo = 'display'
              conditionDesc = '报名时需提供手机号'
            }
            // 付费会员
            if (promo.IsIncludeVipCard) {
              conditionDesc += `限${promo.VipCardName}`
            }
            // 会员等级
            if (promo.IsNeedCardType) {
              p_ConditionInfo = 'display'
              if (conditionDesc.length > 0) {
                conditionDesc += '，'
              }
              if (promo.IsIncludeVipCard) {
                if (promo.IsAllCardType) {
                  conditionDesc += '且为会员可参与'
                } else {
                  conditionDesc += `且类型为:${promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1)}的会员参与。` // 报名要求
                }
              } else {
                if (promo.IsAllCardType) {
                  conditionDesc += '限会员参与'
                } else {
                  conditionDesc += `限${promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1)}会员参与。` // 报名要求
                }
              }
            }
            promo.conditionDesc = conditionDesc

            // 审核要求
            if (promo.IsAudit) {
              p_AuditInfo = 'display'
            }

            if (promo.IsDeductionBonus && promo.IsNeedFee) {
              p_DeductionBonusInfo = 'display'
              span_DeductionBonusUnit = 'display'
              span_DeductionPrice = 'display'
              span_DeductionPriceUnit = 'display'
              // 审核要求
              if (promo.IsAudit) {
                // 需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分跟支付金额。”这段话
                span_DeductionBonus2 = 'display'
                span_DeductionBonus2Dec = `，若未通过审核，则会返还${that.data.jifen}和金额`
              }
            } else {
              if (promo.IsDeductionBonus) {
                p_DeductionBonusInfo = 'display'
                span_DeductionBonusUnit = 'display'
                span_DeductionBonusUnitDec = that.data.jifen
                // 审核要求
                if (promo.IsAudit) {
                  // 需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                  span_DeductionBonus2 = 'display'
                  span_DeductionBonus2Dec = `，若未通过审核，则会返还${that.data.jifen}`
                }
              }
              if (promo.IsNeedFee) {
                p_DeductionBonusInfo = 'display'
                span_DeductionBonus = 'none'
                span_DeductionPrice = 'display'
                span_DeductionPriceUnit = 'display'
                spanSignUp = '报名需支付'
                // 审核要求
                if (promo.IsAudit) {
                  // 需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还支付金额。”这段话
                  span_DeductionBonus2 = 'display'
                  span_DeductionBonus2Dec = '，若未通过审核，则会返还金额'
                }
              }
            }
          }

          // 报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
          var btnStartDec = '立即预约',
            btnStartStyle = ''
          if (promo.Status == 3) {
            btnStartDec = '活动结束'
            btnStartStyle = 'disabled'
            btnStart = ''
          } else {
            if (promo.IsNeedSignUp) {
              btnStart = 'display'
              if (promo.IsSignUp) { // 是否已报名
                if (promo.IsMultiSession) {
                  // 多场次
                  btnStartDec = '立即预约'
                  btnStartStyle = ''
                  if (promo.IsDeductionBonus || promo.IsNeedFee) {
                    if (promo.IsDeductionBonus && (promo.Bonus < promo.DeductionBonus) && that.data.isLogin) {
                      btnStartDec = `账户剩余${promo.Bonus}${that.data.jifen}，您的${that.data.jifen}不足以预约本次活动`
                      btnStartStyle = 'disabled'
                    }
                  }
                } else {
                  if (promo.IsAudit) { // 需要审核
                    if (promo.AuditStatus == 1) { // 待审核
                      btnStartDec = '立即预约'
                    } else if (promo.AuditStatus == 2) { // 审核通过
                      btnStartDec = '查看券详情'
                    } else if (promo.AuditStatus == 3) { // 审核不通过
                      btnStartDec = '立即预约'
                    }
                  } else { // 不需要审核
                    if (promo.IsPayMent) {
                      btnStartDec = '查看券详情'
                    } else {
                      btnStartDec = '立即预约'
                    }

                  }
                  btnStartStyle = ''
                }

              } else { // 未报名，即将开始，报名结束
                if (promo.IsFulled) { // 报名是否已经报满(True：已满；False：未满)
                  btnStartDec = '已报满'
                  btnStartStyle = 'disabled'
                } else {
                  var startTime = new Date(promo.SignStartTime.replace('-', '/').replace('-', '/'))
                  var endTime = new Date(promo.SignEndTime.replace('-', '/').replace('-', '/'))
                  var nowTime = new Date()
                  if (startTime > nowTime) // 如果开始时间大于当前时间，即将开始
                  {
                    btnStartDec = '报名即将开始'
                    btnStartStyle = 'disabled'
                  } else if (startTime <= nowTime && endTime >= nowTime) { // 如果开始时间小于等于当前时间并且结束时间大于等于当前时间，报名
                    btnStartDec = '立即预约'
                    btnStartStyle = ''

                  } else if (endTime < nowTime) { // 如果结束时间小于当前时间，活动结束
                    btnStartDec = '已结束'
                    btnStartStyle = 'disabled'
                  }
                }
                if (promo.IsDeductionBonus || promo.IsNeedFee) {
                  if (promo.IsDeductionBonus && (promo.Bonus < promo.DeductionBonus) && that.data.isLogin) {
                    btnStartDec = `账户剩余${promo.Bonus}${that.data.jifen}，您的${that.data.jifen}不足以预约本次活动`
                    btnStartStyle = 'disabled'
                  }
                }
                if (promo.IsSessionSignFull) {
                  btnStartDec = '已报满'
                  btnStartStyle = 'disabled'
                }
                if (promo.IsSessionTimeEnd) {
                  btnStartDec = '已结束'
                  btnStartStyle = 'disabled'
                }
              }
              console.log()
              if (promo.IsMultiSession && btnStartDec == '立即预约' && promo.IsUserSignLimit) {
                btnStartStyle = 'disabled'
                promo.isShowUserSignLimit = true
              }
            } else {
              btnStart = 'none'
            }
          }

          if (promo.IsDeductionBonus && promo.IsNeedFee) {
            scoreUnit = 'display'
            price = 'display'
            priceUnit = 'display'
            freeOrScoreDec = promo.DeductionBonus
          } else {
            if (promo.IsDeductionBonus) {
              freeOrScoreDec = promo.DeductionBonus
              scoreUnit = 'display'
              scoreUnitDec = ` ${that.data.jifen}`
              if (!promo.IsMultiSession && !promo.IsWriteRI) {
                that.setData({
                  onlyScore: true,
                })
              }
            }
            if (promo.IsNeedFee) {
              freeOrScore = 'none'
              price = 'display'
              priceUnit = 'display'
            }
          }

          that.setData({
            promotionStartTime: promotionStartTime,
            div_signUpInfo: div_signUpInfo,
            p_AuditInfo: p_AuditInfo,
            p_DeductionBonusInfo: p_DeductionBonusInfo,
            p_ConditionInfo: p_ConditionInfo,
            span_DeductionBonus: span_DeductionBonus,
            span_DeductionBonusUnit: span_DeductionBonusUnit,
            span_DeductionPrice: span_DeductionPrice,
            span_DeductionPriceUnit: span_DeductionPriceUnit,
            span_DeductionBonus2: span_DeductionBonus2,
            span_DeductionBonus2Dec: span_DeductionBonus2Dec,
            span_DeductionBonusUnitDec: span_DeductionBonusUnitDec,
            spanSignUp: spanSignUp,
            btnStart: btnStart,
            btnStartStyle: btnStartStyle,
            btnStartDec: btnStartDec,
            freeOrScore: freeOrScore,
            freeOrScoreDec: freeOrScoreDec,
            scoreUnit: scoreUnit,
            price: price,
            priceUnit: priceUnit,
            scoreUnitDec: scoreUnitDec,
            activityInfo: promo,
            isCanSignUp: true,
            isWriteRI: promo.IsWriteRI,
          })
        }
      },
      errorCallback: function (res) {
        that.setData({
          isCanSignUp: true,
        })
        wx.showModal({
          content: res.e,
          showCancel: false,
          success: function (res) {
            if (res.confirm) { // 这里是点击了确定以后
              wx.navigateBack({
                delta: 1,
              })
            } else { }
          },
        })
      },
    })
  },

  // 点击立即预约
  startTap: function () {
    let btnStartDec = this.data.btnStartDec
    switch (btnStartDec) {
      case '立即预约':
        if (this.data.btnStartStyle != 'disabled') {
          this.signUp()
        }
        break
      case '查看券详情':
        common.goRoutePage(`${this.domain}a/coupon/${app.globalData.mallId}/MyCoupon/Details?couponID=${this.data.activityInfo.CouponID}`)
        break
    }
  },
  signUp: function () {
    let isLogin = this.data.isLogin
    let isCanSignUp = this.data.isCanSignUp
    if (!isCanSignUp) { return }
    if (!isLogin) {
      let url = this.pageUrl
      common.goAuthPage(url)
      return
    }
    let promo = this.data.activityInfo
    let SignUpRecord = `${this.domain}a/hui/${app.globalData.mallId}/activity/SignUpRecord`
    if (promo.IsSignUp) { // 是否已报名
      if (promo.IsMultiSession) { // 多场次    
        wx.showModal({
          content: '您所有场次均已报名，请前往我的活动查看',
          success: function (res) {
            if (res.confirm) { // 这里是点击了确定以后
              common.goRoutePage(SignUpRecord)
            } else { }
          },
        })
        return
      } else {
        if (!promo.IsPayMent) {
          wx.showModal({
            content: '您已报名该场次，请前往我的活动查看',
            success: function (res) {
              if (res.confirm) { // 这里是点击了确定以后
                common.goRoutePage(SignUpRecord)
              } else { }
            },
          })
          return
        }
        if (promo.IsAudit) { // 需要审核
          if (promo.AuditStatus == 1) { // 待审核
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '您已报名，请耐心等待审核结果',
            })
            return
          }
        }
      }
    }
    // 有会员等级限制且当前用户还不是会员
    if (promo && promo.IsNeedCardType) {
      if (!promo.IsMallCard) {
        let that = this
        wx.showModal({
          content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
          success: function (res) {
            if (res.confirm) { // 这里是点击了确定以后
              let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
              let Obc = `${that.domain}a/user/${app.globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirectUrl)}`
              common.goRoutePage(Obc)
            } else { }
          },
        })
        return
      } else {
        var that = this
        var postData = { MallID: app.globalData.mallId }
        common.invokeAPI(`${api.ApiRootUrl_User}MallCard/Get`, postData, {
          successCallback: function (res) {
            if (promo.IsAllCardType) {
              // 不需要判断会员卡等级
              that.checkOnlyScore()
            } else {
              // 需要判断会员卡等级
              if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
                that.checkOnlyScore()
              } else {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '对不起，您的会员卡等级不符合报名条件',
                })
                return
              }
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '对不起，获取会员卡信息失败',
            })
            return
          },
        })
      }
    } else {
      this.checkOnlyScore()
    }
  },
  checkOnlyScore: function () {
    let onlyScore = this.data.onlyScore
    // if (!onlyScore){
    this.DeductionBonus()
    // }
  },
  DeductionBonus: function () {
    let promo = this.data.activityInfo
    let that = this
    // 是否需要扣减积分
    if (promo && (promo.IsDeductionBonus || promo.IsNeedFee)) {
      if (promo.IsDeductionBonus && (promo.Bonus < promo.DeductionBonus)) {
        // 积分不够
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: `您的${that.data.jifen}不足，无法报名`,
        })
        return
      } else {
        // 积分足够
        if (promo.IsMultiSession) {
          // 多场次
          if (promo.IsSessionTimeEnd) {
            // 报名结束
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '来晚了一步，所有场次报名时间已结束',
            })
            return
          } else {
            if (promo.IsSessionSignFull) {
              // 场次已爆满
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '太火爆了，所有场次均已报满',
              })
              return
            }
            if (promo.IsUserNotSign) {
              // 用户未报完所有场次，跳转场次选择
              that.setData({
                isshowreserve: true,
              })
            } else {
              // 用户已报完所有场次
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '所有剩余场次您均已报名参与',
              })
              return
            }
          }
          return
        }

        if (promo) {
          // 跳转到报名信息填写页面（或展示填写报名信息的DIV）
          // var signUpResult = that.domain + "a/hui/" + app.globalData.mallId + '/activity/SignUpResult?id=' + that.data.promotionID + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
          // common.goRoutePage(signUpResult);
          that.setData({
            isshowreserve: true,
          })
          return
        }
      }
    } else {
      if (promo.IsMultiSession) {
        // 多场次
        if (promo.IsSessionTimeEnd) {
          // 报名结束
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '来晚了一步，所有场次报名时间已结束',
          })
          return
        } else {
          if (promo.IsSessionSignFull) {
            // 场次已爆满
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '太火爆了，所有场次均已报满',
            })
            return
          }
          if (promo.IsUserNotSign) {
            // 用户未报完所有场次，跳转场次选择
            // var signUpResult = this.domain + "a/hui/" + app.globalData.mallId + '/activity/signupV2?id=' + this.data.promotionID + "&sessionid=" + sessionID + "&isAudit=" + activityInfo.IsAudit + "&isWriteRI=" + isWriteRI;
            // common.goRoutePage(signUpResult);
            that.setData({
              isshowreserve: true,
            })
          } else {
            // 用户已报完所有场次
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '所有剩余场次您均已报名参与',
            })
            return
          }
        }
        return
      }
      this.submitSignUp()
    }
  },

  // 立即报名
  submitSignUp: function () {
    let isWriteRI = this.data.isWriteRI
    let signUpDec = this.data.signUpDec
    let signUpStyle = this.data.signUpStyle
    let isAudit = this.data.isAudit
    let that = this
    if (isWriteRI == true) {
      common.showToast('当前活动不支持配置报名信息')
      return false
    }
    signUpDec = '提交中...'
    signUpStyle = 'disabled'
    this.setData({
      signUpDec: signUpDec,
      signUpStyle: signUpStyle,
    })
    var url = `${api.ApiRootUrl_Hui_Activity}SignUp`
    var postData = {
      MallID: app.globalData.mallId,
      PromotionID: this.data.promotionID,
      PromotionName: this.data.activityInfo.Name,
      PromotionStartTime: this.data.promotionStartTime,
      // PromotionStartTime: that.data.pickItem.name.substring(0,19).replace(/\./g,'/'),
      // SessionID: that.data.pickItem.sessionID
    }
    if (that.data.pickItem) {
      postData.PromotionStartTime = that.data.pickItem.name ? that.data.pickItem.name.substring(0, 19).replace(/\./g, '/') : postData.PromotionStartTime
      postData.SessionID = that.data.pickItem.sessionID
    }
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res && res.d && res.d.SignResult) {
          let signUpResult = ''

          // 积分支付
          if (isAudit == 'true') {
            // 需要审核
            signUpResult = `请耐心等待审核结果，若未审核成功，系统将自动退还已支付的${getApp().globalData.jifen}`
          } else {
            // 无需审核
            // signUpTitle = "报名成功";
            signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
          }

          // 跳转到报名结果页
          var signUpResulturl = `${that.domain}a/hui/${app.globalData.mallId}/activity/SignUpResult?id=${this.data.PromotionID}&success=true&oid=${res.d.OrderID}&sessionid=${res.d.SessionID}&actiname=${that.data.actiinfo.actiname}&actitel=${that.data.actiinfo.actitel}`
          console.log('signUpResulturl', signUpResulturl)
          wx.removeStorageSync('SignInfo')
          common.goRoutePage(signUpResulturl)
        } else {
          that.showFail(res, '提交失败')
        }
      },
      errorCallback: function (res) {
        if (res.m == 329) {
          wx.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) { // 这里是点击了确定以后
                let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                let Bindmobile = `${that.domain}a/user/${app.globalData.mallId}/bindmobile?redirectUrl=${redirectUrl}`
                common.goRoutePage(Bindmobile)
              } else { }
            },
          })
        }
        else if (res.m == 403) {
          wx.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) { // 这里是点击了确定以后
                let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                let Obc = `${that.domain}a/user/${app.globalData.mallId}/obc?redirectUrl=${redirectUrl}`
                common.goRoutePage(Obc)
              } else { }
            },
          })
        }
        else {
          that.showFail(res)
        }
      },
    })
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
  getQueryString: function (parUrl, name) {
    var reg = new RegExp(`(^|&)${name}=([^&]*)(&|$)`, 'i')
    var num = parUrl.indexOf('?')
    parUrl = parUrl.substr(num + 1).match(reg)
    if (parUrl != null) return unescape(parUrl[2])
    return null
  },
  // 监听输入内容
  bindtext (e) {
    var inpuname = e.detail.value
    this.data.actiinfo.actiname = inpuname
    this.setData({
      actiinfo: this.data.actiinfo,
    })
  },
  bindtel (e) {
    var inputel = e.detail.value
    this.data.actiinfo.actitel = inputel
    this.setData({
      actiinfo: this.data.actiinfo,
    })
  },
  // 下一页
  nextitem () {
    // 验证姓名和联系方式
    if (common.isNullOrEmpty(this.data.pickIndex)) {
      common.showToast('请选择报名场次')
      return false
    }
    // if (common.isNullOrEmpty(this.data.actiinfo.actiname)) {
    //   common.showToast("姓名不能为空");
    //   return false;
    // } else if (this.data.actiinfo.actiname.length > 10) {
    //   common.showToast("姓名不能超过10个字");
    //   return false;
    // }
    // if (common.isNullOrEmpty(this.data.actiinfo.actitel)) {
    //   common.showToast("联系方式不能为空");
    //   return false;
    // }
    // if (!common.isNullOrEmpty(this.data.actiinfo.actitel) && !common.isMobile(this.data.actiinfo.actitel)) {
    //   common.showToast("请输入正确的手机号码");
    //   return false;
    // }
    this.setData({
      isshowfir: false,
    })
  },
  // 返回上一页
  previtem () {
    this.setData({
      isshowfir: true,
    })
  },

  // 点击阴影关闭弹框
  hidereserve () {
    this.setData({
      isshowreserve: false,
    })
  },

  // 报名场次信息
  getChoiceList: function () {
    let self = this
    let promotionID = this.data.promotionID

    let postData = {
      MallID: app.globalData.mallId,
      PromotionID: promotionID,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetChoiseSessionList`, postData, {
      successCallback: function (res) {
        if (res && res.d) {
          let choiceSessionModelList = res.d.ChoiceSessionModelList
          choiceSessionModelList.map(item => {
            item.SessionStartTime = item.SessionStartTime.replace(/\//g, '.')
            item.SessionEndTime = item.SessionEndTime.replace(/\//g, '.')
            item.name = `${item.SessionStartTime} ~ ${item.SessionEndTime}`
            self.data.pickchoicelist.push({ name: item.name, sessionID: item.SessionID })
          })

          self.setData({
            pickchoicelist: self.data.pickchoicelist,
          })
        }
      },
    })
  },
  // 选择场次
  pickTap (e) {
    const curHandle = this
    curHandle.changePickView(!curHandle.data.pickIsShow)
  },
  changePickView (isShow) {
    if (this.data.isPickNow) {
      return
    }
    this.data.isPickNow = true
    this.setData({
      pickIsShow: isShow,
    })
    this.data.isPickNow = false
  },
  // 取消
  clCB (e) {
    this.changePickView(false)
  },
  // 确认
  cfCB (e) {
    const pickItem = e.detail.pickItem, indexVal = e.detail.indexVal, sessionID = e.detail.sessionID
    this.changePickView(false)
    console.log('pickItem', pickItem)

    this.setData({
      pickIndex: indexVal,
      sessionID: sessionID,
      pickItem: pickItem,
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  getPersonInfo () {
    let self = this
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback (res) {
        if (res.d) {
          // let userInfo=self.data.userInfo
          let result = res.d
          if (!common.isNullOrEmpty(result)) {
            self.setData({
              userInfo: result,
            })

          }
        }
      },
    })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let isLogin = common.isLogin()
    this.setData({
      isLogin: isLogin,
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  // 点击分享操作
  shareThis: function () {
    this.setData({
      beginShare: true,
    })
  },

  closepal: function () {
    this.setData({
      beginShare: false,
    })
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    this.closepal()
    let shareUrl = this.shareUrl
    return {
      title: this.data.shareData.ShareTitle,
      path: shareUrl,
      // imageUrl: this.data.shareData.SharePhoto,
    }
  },
}))