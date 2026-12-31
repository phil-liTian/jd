// views/activity/detail/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    promotionID: -1,
    promotionStartTime: '', // 活动开始时间
    div_signUpInfo: 'none', // 报名说明是否隐藏
    p_AuditInfo: 'none', // 审核要求是否隐藏
    p_DeductionBonusInfo: 'none', // 报名要求是否隐藏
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
    scoreUnitDec: '积分+ ',
    freeOrScoreDec: '免费参与',
    btnStartDec: '立即报名',
    spanSignUp: '报名需扣减',
    span_DeductionBonus2Dec: '，若未通过审核，则会返还积分',
    span_DeductionBonusUnitDec: '积分+',
    activityInfo: {},
    shareData: {},
    beginShare: false,
    isLogin: false,
    isShowDiscountMcComfirm: false,
    isPayShow: false,
    signUpTitle: '提交成功',
    scorePayPop: false,
    onlyScore: false,
    posterdata: {},// 海报分享数据
    authApplyId: '',
    subscribeMessageConfig: [
      {
        msgkey: 1000,
        template: null,
      },
      {
        msgkey: 1001,
        template: null,
      },
      {
        msgkey: 1002,
        template: null,
      },
    ],
    showCaptchkey: false,
    codeImage: '',
    imageKeyword: '',
    isShowCardPop: false,
    showMemberPriceList: false,
    selectedMemberPrice: null,
    selectedMemberPriceId: '',
    memberPriceOriginText: '',
    originalActivityInfo: null,
    originalMemberPriceDisplay: null,
    originalPosterData: null,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    if (options && options.mallId && options.mallId != getApp().globalData.mallId) {
       getApp().setMallId(options.mallId)
        common.switchMall()
        common.setCookie('selectMallId', options.mallId)
    }
    this.setData({
      jifen: getApp().globalData.jifen,
      scoreUnitDec: `${getApp().globalData.jifen}+`,
      span_DeductionBonus2Dec: `，若未通过审核，则会返还${getApp().globalData.jifen}`,
      span_DeductionBonusUnitDec: `${getApp().globalData.jifen}+`,
    })
    // console.log("options = " + JSON.stringify(options));
    let promotionID = options.id
    // console.log("promotionID = " + promotionID);
    // let isLogin = common.isLogin();
    this.setData({
      promotionID: promotionID,
      // isLogin: isLogin
    })
    // this.getActivityInfo();
  },

  getActivityInfo: function () {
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
    wx.removeStorageSync('SignInfo')
    var that = this
    var postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.promotionID,
      UserToken: common.getAuthToken(),
      Version: 2,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivityInfoV2`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var promo = res.d
          that.getShareData(promo)
          promo.IsSupportAppletShare ? wx.showShareMenu() : wx.hideShareMenu()
          promo.Photo = common.formatImgUrl(promo.Photo, 750, 338, 1, 100, '_raw')
          let promotionStartTime = promo.StartTime
          let time = `${common.dateFormat(promo.StartTime, 'yyyy.MM.dd HH:mm:ss')}-${common.dateFormat(promo.EndTime, 'yyyy.MM.dd HH:mm:ss')}`
          promo.time = time
          if (promo.IsNeedSignUp) {
            let actNumber = ''
            if (promo.IsAudit) {
              actNumber = `限${promo.TotalCountLimit}人`
            } else {
              if (promo.TotalCountLimit) {
                actNumber = promo.TotalSurplusCount > 0 ? `剩余${promo.TotalSurplusCount}人` : ''
              }
              if (promo.IsFulled) { // 报名是否已经报满(True：已满；False：未满)
                actNumber = '已满额'
              }
            }
            if (promo.IsSessionSignFull) {
              actNumber = '活动名额已满'
            }
            if (promo.IsHideActivityQuota) {
              actNumber = '参与名额有限，快来报名吧'
            }
            promo.actNumber = actNumber
          }
          // 活动规则
          // var reg = new RegExp("\r\n", "g");
          // var reg1 = new RegExp("\n", "g");
          // var reg2 = new RegExp(" ", "g");
          // promo.Pact = promo.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />");
          // promo.Article = promo.Article.replace(/\<img/gi, '<img style="width:100%;height:auto;display:block;margin: 0 auto; "');
          if (promo.IsNeedSignUp && (promo.IsNeedCardType || promo.IsIncludeVipCard || promo.IsBindMobile || promo.IsDeductionBonus || promo.IsAudit || promo.IsNeedFee)) {
            div_signUpInfo = 'display'
            // 报名条件 start
            let conditionDesc = ''
            // 绑定手机号
            if (promo.IsBindMobile) {
              p_ConditionInfo = 'display'
              conditionDesc = '报名时需提供手机号'
            }
            // 付费会员
            if (promo.IsIncludeVipCard) {
              p_ConditionInfo = 'display'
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
                  conditionDesc += `且类型为:${promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1)}可参与。` // 报名要求
                }
              } else {
                if (promo.IsAllCardType) {
                  conditionDesc += '限会员参与'
                } else {
                  conditionDesc += `限${promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1)}参与。` // 报名要求
                }
              }
            }
            promo.mallCardTypeNameStr = promo.MallCardTypeName.replace(/,/g, '、').substring(0, promo.MallCardTypeName.length - 1)
            promo.conditionDesc = conditionDesc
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
          if (promo.AvatarList && promo.AvatarList.length > 0) {
            for (var n in promo.AvatarList) {
              if (common.isNullOrEmpty(promo.AvatarList[n])) {
                promo.AvatarList[n] = 'https://i1.mallcoo.cn/sp_mall/770cf7d5-33e7-453c-a0a0-e38660829cbb.png'
              } else {
                if (promo.AvatarList[n].indexOf('http') == -1) {
                  promo.AvatarList[n] = common.formatImgUrl(promo.AvatarList[n], 60, 60, 1, 80)
                }
              }
            }
          }
          // 报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
          var btnStartDec = '立即报名',
            btnStartStyle = ''
          btnStart = 'display'
          switch (promo.AnotherStatus) {
            case 0:
              btnStart = 'none'
              break
            case 1:
              btnStartDec = promo.IsShowSignRemindBtn ? '报名开始提醒' : '报名即将开始'
              btnStartStyle = promo.IsShowSignRemindBtn ? '' : 'disabled'
              break
            case 2:
              btnStartDec = '立即报名'
              break
            case 3:
              btnStartDec = '报名已截止'
              btnStartStyle = 'disabled'
              promo.actNumber = ''
              break
            case 4:
              btnStartDec = '活动结束'
              btnStartStyle = 'disabled'
              btnStart = 'display'
              promo.actNumber = ''
              break
            case 5:
              btnStartDec = '已报满'
              btnStartStyle = 'disabled'
              break
            case 6:
              btnStartStyle = 'disabled'
              promo.isShowUserSignLimit = true
              break
            case 7:
              btnStartDec = '查看券详情'
              break
            case 8:
              btnStartDec = '查看订单列表'
              break
            case 9:
              btnStartDec = '查看订单详情'
              break
            case 10:
              btnStartDec = `${that.data.jifen}不足`
              btnStartStyle = 'disabled'
              break
          }
          freeOrScoreDec = promo.IsHideFeeTip ? '' : freeOrScoreDec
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
          // let miniurl = "/" + getApp().globalData.mallId + "/actv/de?id=" + that.data.promotionID; //跳转链接
          let miniurl = that.pageUrl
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
            posterdata: {
              titType: 5,// 团购 秒杀 拼团 储值卡 活动 优惠
              Bonus: promo.DeductionBonus,
              SkuPrice: promo.PayAmount,
              MarketPrice: 0,
              Name: promo.Name,// 商品名称
              goodsImg: promo.Photo,// 商品图片
              miniQrcode: `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId}&path=${encodeURIComponent(miniurl)}&mallId=${getApp().globalData.mallId}`, // 分享链接地址
              bImg: 'https://i1.mallcoo.cn/sp_mall/750a19e8-07e2-4f6c-a9e0-e141c37d21d4.png',// 爆款图标
            },
            codeImage: promo.CodeImage,
            imageKeyword: promo.ImageKeyword,
          })
          that.setData({
            // 保存接口原价及价格相关展示状态，用于取消会员卡级优惠时完整还原。
            originalActivityInfo: Object.assign({}, that.data.activityInfo, {
              MemberPriceList: (that.data.activityInfo.MemberPriceList || []).map(item => Object.assign({}, item)),
            }),
            originalMemberPriceDisplay: [
              'freeOrScore', 'freeOrScoreDec', 'scoreUnit', 'scoreUnitDec', 'price', 'priceUnit',
              'p_DeductionBonusInfo', 'span_DeductionBonus', 'span_DeductionBonusUnit', 'span_DeductionBonusUnitDec',
              'span_DeductionPrice', 'span_DeductionPriceUnit', 'spanSignUp', 'span_DeductionBonus2', 'span_DeductionBonus2Dec',
              'onlyScore', 'div_signUpInfo',
            ].reduce((display, key) => ({ ...display, [key]: that.data[key] }), {}),
            originalPosterData: Object.assign({}, that.data.posterdata),
          })
          that.initMemberPrice()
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

  initMemberPrice: function () {
    const promo = this.data.activityInfo
    if (!promo.IsOpenMemberPrice || !promo.MemberPriceList || !promo.MemberPriceList.length) {
      this.setData({ selectedMemberPrice: null, selectedMemberPriceId: '', showMemberPriceList: false, memberPriceOriginText: '' })
      return
    }
    const memberPriceList = promo.MemberPriceList.map(item => ({
      ...item,
      Disabled: item.MemberID != promo.MemberTypeID,
    }))
    promo.MemberPriceList = memberPriceList
    // 初始化时同步列表数据，保证首次打开弹层即可渲染禁用项的置灰样式与点击禁用状态。
    this.setData({ 'activityInfo.MemberPriceList': memberPriceList })
    const bonus = Number(promo.DeductionBonus) || 0
    const payAmount = Number(promo.PayAmount) || 0
    const originText = bonus && payAmount ? `${bonus}${this.data.jifen} + ${payAmount}元` : bonus ? `${bonus}${this.data.jifen}` : payAmount ? `${payAmount}元` : '免费报名'
    const selected = memberPriceList.find(item => item.MemberID == promo.MemberTypeID && !item.Disabled)
    this.setData({ memberPriceOriginText: originText })
    if (selected) {
      this.setMemberPrice(selected)
    } else {
      this.setData({ selectedMemberPrice: null, selectedMemberPriceId: '' })
    }
  },

  getMemberPriceDisplay: function (promo, selected) {
    const deductionBonus = Number(selected.DeductionBonus) || 0
    const payAmount = Number(selected.PayAmount) || 0
    const isDeductionBonus = deductionBonus > 0
    const isNeedFee = payAmount > 0
    const isCharge = isDeductionBonus || isNeedFee
    const original = this.data.originalActivityInfo || {}
    let auditRefundText = ''
    if (promo.IsAudit && isCharge) {
      if (isDeductionBonus && isNeedFee) {
        auditRefundText = `，若未通过审核，则会返还${this.data.jifen}和金额`
      } else if (isDeductionBonus) {
        auditRefundText = `，若未通过审核，则会返还${this.data.jifen}`
      } else {
        auditRefundText = '，若未通过审核，则会返还金额'
      }
    }
    return {
      freeOrScore: isNeedFee && !isDeductionBonus ? 'none' : '',
      freeOrScoreDec: promo.IsHideFeeTip ? '' : isDeductionBonus ? deductionBonus : '免费参与',
      scoreUnit: isDeductionBonus ? 'display' : 'none',
      scoreUnitDec: isDeductionBonus && isNeedFee ? `${this.data.jifen}+` : ` ${this.data.jifen}`,
      price: isNeedFee ? 'display' : 'none',
      priceUnit: isNeedFee ? 'display' : 'none',
      p_DeductionBonusInfo: isCharge ? 'display' : 'none',
      span_DeductionBonus: isDeductionBonus ? 'display' : 'none',
      span_DeductionBonusUnit: isDeductionBonus ? 'display' : 'none',
      span_DeductionBonusUnitDec: isDeductionBonus && isNeedFee ? `${this.data.jifen}+` : this.data.jifen,
      span_DeductionPrice: isNeedFee ? 'display' : 'none',
      span_DeductionPriceUnit: isNeedFee ? 'display' : 'none',
      span_DeductionBonus2: promo.IsAudit && isCharge ? 'display' : 'none',
      span_DeductionBonus2Dec: auditRefundText || `，若未通过审核，则会返还${this.data.jifen}`,
      spanSignUp: isDeductionBonus ? '报名需扣减' : isNeedFee ? '报名需支付' : '',
      onlyScore: isDeductionBonus && !isNeedFee && !promo.IsMultiSession && !promo.IsWriteRI,
      div_signUpInfo: isCharge || original.IsNeedCardType || original.IsIncludeVipCard || original.IsBindMobile || original.IsAudit ? 'display' : 'none',
    }
  },

  setMemberPrice: function (selected) {
    if (!selected || selected.Disabled || selected.MemberID != this.data.activityInfo.MemberTypeID) {
      return
    }
    const promo = this.data.activityInfo
    const deductionBonus = Number(selected.DeductionBonus) || 0
    const payAmount = Number(selected.PayAmount) || 0
    // 与标准版一致：只能选中匹配当前会员卡等级的一条优惠，其他均不可选。
    this.setData(Object.assign(this.getMemberPriceDisplay(promo, selected), {
      'activityInfo.DeductionBonus': deductionBonus,
      'activityInfo.PayAmount': payAmount,
      'activityInfo.IsDeductionBonus': deductionBonus > 0,
      'activityInfo.IsNeedFee': payAmount > 0,
      selectedMemberPrice: selected,
      selectedMemberPriceId: selected.MemberID,
      payAmountOrMemberStr: payAmount && deductionBonus ? `${deductionBonus}${this.data.jifen} + ${payAmount}元` : payAmount ? `${payAmount}元` : deductionBonus ? `${deductionBonus}${this.data.jifen}` : '免费报名',
      'posterdata.Bonus': deductionBonus,
      'posterdata.SkuPrice': payAmount,
      showMemberPriceList: false,
    }))
  },

  toggleMemberPriceList: function () {
    this.setData({ showMemberPriceList: !this.data.showMemberPriceList })
  },

  closeMemberPriceList: function () {
    this.setData({ showMemberPriceList: false })
  },

  preventMemberPriceTouch: function () {},

  selectMemberPrice: function (e) {
    const index = e.currentTarget.dataset.index
    const selected = this.data.activityInfo.MemberPriceList[index]
    if (!selected || selected.Disabled) {
      this.closeMemberPriceList()
      return
    }
    // 与标准版一致：再次点击已选会员价，取消优惠并恢复接口原价。
    if (String(selected.MemberID) === String(this.data.selectedMemberPriceId)) {
      this.restoreOriginalMemberPrice()
      return
    }
    this.setMemberPrice(selected)
  },

  restoreOriginalMemberPrice: function () {
    const original = this.data.originalActivityInfo
    if (!original) {
      this.setData({ selectedMemberPrice: null, selectedMemberPriceId: '', showMemberPriceList: false })
      return
    }
    const activityInfo = Object.assign({}, this.data.activityInfo, {
      DeductionBonus: original.DeductionBonus,
      PayAmount: original.PayAmount,
      IsDeductionBonus: original.IsDeductionBonus,
      IsNeedFee: original.IsNeedFee,
    })
    this.setData(Object.assign({
      activityInfo: activityInfo,
      selectedMemberPrice: null,
      selectedMemberPriceId: '',
      showMemberPriceList: false,
      posterdata: Object.assign({}, this.data.posterdata, this.data.originalPosterData || {}),
    }, this.data.originalMemberPriceDisplay || {}, {
      payAmountOrMemberStr: '',
    }))
  },

  signUp: function () {

    let promo = this.data.activityInfo
    let SignUpRecord = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
    if (promo.IsSignUp) { // 是否已报名
      if (promo.IsMultiSession) { // 多场次    
        // wx.showModal({
        //   content: '您所有场次均已报名，请前往我的活动查看',
        //   success: function(res) {
        //     if (res.confirm) { //这里是点击了确定以后
        //       common.goRoutePage(SignUpRecord);
        //     } else {}
        //   }
        // })
        // return;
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
              let Obc = `${that.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirectUrl)}`
              common.goRoutePage(Obc)
            } else { }
          },
        })
        return
      } else {
        var that = this
        var postData = {
          MallID: getApp().globalData.mallId,
        }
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
    const selected = this.data.selectedMemberPrice
    const deductionBonus = Number(selected ? selected.DeductionBonus : this.data.activityInfo.DeductionBonus) || 0
    const payAmount = Number(selected ? selected.PayAmount : this.data.activityInfo.PayAmount) || 0
    const onlyScore = deductionBonus > 0 && payAmount === 0 && !this.data.activityInfo.IsMultiSession && !this.data.activityInfo.IsWriteRI
    if (onlyScore) {
      this.setData({
        scorePayPop: true,
      })
    } else {
      this.DeductionBonus()
    }
  },

  scorePayCancel: function () {
    this.setData({
      scorePayPop: false,
    })
  },

  scorePayConfirm: function () {
    this.setData({
      scorePayPop: false,
    })
    this.DeductionBonus()
  },

  DeductionBonus: function () {
    let promo = this.data.activityInfo
    let that = this
    const memberPrice = this.data.selectedMemberPrice
    promo.DeductionBonus = Number(memberPrice ? memberPrice.DeductionBonus : promo.DeductionBonus) || 0
    promo.PayAmount = Number(memberPrice ? memberPrice.PayAmount : promo.PayAmount) || 0
    promo.IsDeductionBonus = promo.DeductionBonus > 0
    promo.IsNeedFee = promo.PayAmount > 0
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
              let authApplyId = this.data.authApplyId
              const memberPriceQuery = this.data.selectedMemberPriceId !== null && this.data.selectedMemberPriceId !== undefined && this.data.selectedMemberPriceId !== '' ? `&MemberID=${encodeURIComponent(this.data.selectedMemberPriceId)}` : ''
              var signUpResult = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}${memberPriceQuery}`
              signUpResult += authApplyId ? `&authApplyId=${authApplyId}` : ''
              common.goRoutePage(signUpResult)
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
        if (promo && promo.IsWriteRI) {
          // 跳转到报名信息填写页面（或展示填写报名信息的DIV）
          let authApplyId = this.data.authApplyId
          const memberPriceQuery = this.data.selectedMemberPriceId !== null && this.data.selectedMemberPriceId !== undefined && this.data.selectedMemberPriceId !== '' ? `&memberId=${encodeURIComponent(this.data.selectedMemberPriceId)}` : ''
          let ActivitySignUp = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/signupV2?id=${this.data.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${promo.IsWriteRI}${memberPriceQuery}`
          ActivitySignUp += authApplyId ? `&authApplyId=${authApplyId}` : ''
          common.goRoutePage(ActivitySignUp)
          return
        }
        this.SignPost()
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
            let authApplyId = this.data.authApplyId
            const memberPriceQuery = this.data.selectedMemberPriceId !== null && this.data.selectedMemberPriceId !== undefined && this.data.selectedMemberPriceId !== '' ? `&MemberID=${encodeURIComponent(this.data.selectedMemberPriceId)}` : ''
            var signUpResult = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}${memberPriceQuery}`
            signUpResult += authApplyId ? `&authApplyId=${authApplyId}` : ''
            common.goRoutePage(signUpResult)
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
      this.SignPost()
    }
  },
  captchTextarea: function (e) {
    var msg = e.detail.value
    this.setData({
      inputText: msg,
    })
  },
  captchkeyConfirm: function () {
    this.SignPost()
  },
  captchkeyCancel: function () {
    this.setData({
      showCaptchkey: false,
      inputText: '',
    })
  },
  refreshCaptch: function () {
    var postData = {
      MallID: getApp().globalData.mallId,
    }
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_Hui_Common}RefreshVCode`, postData, {
      successCallback: function (res) {
        that.setData({
          codeImage: res.d.CodeImage,
          imageKeyword: res.d.ImageKeyword,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  SignPost: function () {
    let promo = this.data.activityInfo
    let that = this
    let authApplyId = this.data.authApplyId
    const memberPriceQuery = this.data.selectedMemberPriceId !== null && this.data.selectedMemberPriceId !== undefined && this.data.selectedMemberPriceId !== '' ? `&memberId=${encodeURIComponent(this.data.selectedMemberPriceId)}` : ''
    let ActivitySignUp = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/signupV2?id=${this.data.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${promo.IsWriteRI}${memberPriceQuery}`
    ActivitySignUp += authApplyId ? `&authApplyId=${authApplyId}` : ''
    if (promo && promo.IsWriteRI) {
      // 跳转到报名信息填写页面（或展示填写报名信息的DIV）
      common.goRoutePage(ActivitySignUp)
      return
    } else {
      if (that.data.activityInfo.IsNeedFee) {
        // 金额支付
        common.goRoutePage(ActivitySignUp)
        return
      }
      let isShowAntiBrushing = this.data.activityInfo.IsShowAntiBrushing
      if (isShowAntiBrushing && common.isNullOrEmpty(this.data.inputText)) {
        this.setData({
          showCaptchkey: true,
        })
        return
      }
      this.setData({
        btnStartDec: '提交中…',
        btnStartStyle: 'disabled',
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        PromotionName: this.data.activityInfo.Name,
        PromotionStartTime: this.data.promotionStartTime,
      }
      if (this.data.selectedMemberPriceId !== null && this.data.selectedMemberPriceId !== undefined && this.data.selectedMemberPriceId !== '') {
        if (!promo.DisabledReason) {
          postData.MemberLevelCardTypeID = promo.MemberTypeID
        }
        if (promo.IsOpenMemberPrice) {
          postData.MemberID = this.data.selectedMemberPriceId
        }
      }
      if (authApplyId) {
        postData.AuthApplyId = authApplyId
      }
      if (isShowAntiBrushing) {
        postData.InputCode = this.data.inputText
        postData.ImageKeyword = this.data.imageKeyword
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}SignUp`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            if (res.d.SignResult) {
              var parUrl = ''
              let activityInfo = that.data.activityInfo
              let signUpResult = ''
              let _free = true
              let _bonus = false
              let _price = false
              let _audit = false
              let isShowDiscountMcComfirm = true
              let isPayShow = false
              let signUpTitle = '提交成功'
              if (activityInfo.IsDeductionBonus) {
                _free = false
                _bonus = true
              }
              if (activityInfo.IsNeedFee) {
                _free = false
                _price = true
              }
              if (activityInfo.IsAudit) {
                _audit = true
              }
              if (_free) {
                // 无积分无金额
                if (_audit) {
                  // 需要审核
                  signUpResult = '请耐心等待审核结果'
                } else {
                  // 无需审核
                  signUpTitle = '报名成功'
                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              } else {
                // 有支付积分金额 
                if (_audit) {
                  // 需审核
                  if (_bonus) {
                    // 单积分支付
                    signUpResult = `请耐心等待审核结果，若未审核成功，系统将自动退还已支付的${that.data.jifen}`
                  }
                  if (_price) {
                    // 单金额支付
                    // parUrl = res.d.PayUrl
                    // isPayShow = true;
                    isShowDiscountMcComfirm = false
                    // let id = that.getQueryString(parUrl, "id");
                    // that.popPay.accquireOrderInfo(id);
                    common.goRoutePage(ActivitySignUp)
                  }

                } else {
                  if (_price) {
                    // 单金额支付
                    isShowDiscountMcComfirm = false
                    common.goRoutePage(ActivitySignUp)
                  }
                  // 无需审核
                  signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
                }
              }
              let signUpDetail = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${that.data.promotionID}&oid=${res.d.OrderID}&sessionid=${res.d.SessionID}`
              that.setData({
                signUpTitle: signUpTitle,
                signUpDetail: signUpDetail,
                signUpResult: signUpResult,
                signResult: res.d,
                isPayShow: isPayShow,
                isShowDiscountMcComfirm: isShowDiscountMcComfirm,
                showCaptchkey: false,
              })
            }
          } else {
            that.ShowFail(res, '提交失败')
          }
        },
        errorCallback: function (res) {
          that.setData({
            showCaptchkey: false,
          })
          if (res.m == 329) {
            wx.showModal({
              content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
              success: function (res) {
                if (res.confirm) { // 这里是点击了确定以后
                  let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                  let Bindmobile = `${that.domain}a/user/${getApp().globalData.mallId}/bindmobile?redirectUrl=${redirectUrl}`
                  common.goRoutePage(Bindmobile)
                } else { }
              },
            })
          } else if (res.m == 403) {
            wx.showModal({
              content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
              success: function (res) {
                if (res.confirm) { // 这里是点击了确定以后
                  let redirectUrl = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${that.data.promotionID}`
                  let Obc = `${that.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${redirectUrl}`
                  common.goRoutePage(Obc)
                } else { }
              },
            })
          } else if (res.m == 332) {
            // 验证码失败
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            that.setData({
              inputText: '',
              btnStartDec: '立即报名',
              btnStartStyle: '',
            })
          } else {
            that.ShowFail(res)
          }
        },
      })
    }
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
      isPayShow: false,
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

  backToList: function () {
    var pages = getCurrentPages() // 当前页面栈
    let index = 0
    for (var i in pages) {
      if (pages[i].route == 'views/promotion/index/index') {
        index = i
      }
    }
    if (index != 0) {
      let number = pages.length - index - 1
      wx.navigateBack({
        delta: number,
      })
    } else {
      let list = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`
      common.goRoutePage(list, 'redirectTo')
    }
  },

  ShowFail: function (res, message) {
    if (message) {
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: message,
      })
    } else {
      let that = this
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
          title: `您的${that.data.jifen}不足，无法报名`,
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
      btnStartDec: '提交失败',
      btnStartStyle: 'disabled',
      showCaptchkey: false,
    })
  },

  startTap: function () {
    let btnStartDec = this.data.btnStartDec
    switch (btnStartDec) {
      case '立即报名':
        if (this.data.btnStartStyle != 'disabled') {
          // 引导完善资料弹框
          this.judgesetting()
        }
        break
      case '报名开始提醒':
        this.subscribeSignMessage()
        break
      case '查看券详情':
        common.goRoutePage(`${this.domain}a/coupon/${getApp().globalData.mallId}/MyCoupon/Details?couponID=${this.data.activityInfo.CouponID}`)
        break
      case '查看订单详情':
        common.goRoutePage(`${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.activityInfo.ID}&oid=${this.data.activityInfo.OrderID}&sessionid=${this.data.activityInfo.SessionID}`)
        break
      case '查看订单列表':
        common.goRoutePage(`${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`)
        break
    }
  },

  getcardIscomplete (){
    let mobile = common.getCookie('_mobile')
    let data = {
      MallId: getApp().globalData.mallId,
      CheckMemberKey: mobile,
    }

    common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfile`, data, {
      successCallback: (res)=> {
        if (!common.isNullOrEmpty(res.d)) {
          let result = res.d
          this.setData({
            IsComplete:result.MemberProfile.IsComplete,
          })
        }
      },
    })
  },

  // 判断是否需要完善信息
  judgesetting (){
    if(!this.data.IsComplete){
      // 只要有一个未填项则都需要完善信息
      // 没有完善过资料且今天没有弹过则弹，如果今天弹过了则不必再弹
      let d0 = Date.parse(new Date().toLocaleDateString())/1000
      let now =wx.getStorageSync("cardpop")
      if(now > d0){
        //缓存时间大于今天0点，说明显示过了
        this.setData({
          isShowCardPop: false,
        })
        if (this.data.activityInfo.IsSatisfyDiscount) {
          this.subscribeSignUpMessage()
        } else {
          common.showToast(this.data.activityInfo.DiscountDesc)
        }
      }else{
        wx.setStorageSync("cardpop", Date.parse(new Date())/1000);
        this.setData({
          isShowCardPop: true,
        })
      }
    }else{
      if (this.data.activityInfo.IsSatisfyDiscount) {
        this.subscribeSignUpMessage()
      } else {
        common.showToast(this.data.activityInfo.DiscountDesc)
      }
    }
  },

  // 关闭引导完善信息弹框
  closepop () {
    this.setData({
      isShowCardPop: false,
    })
    if (this.data.activityInfo.IsSatisfyDiscount) {
      this.subscribeSignUpMessage()
    } else {
      common.showToast(this.data.activityInfo.DiscountDesc)
    }
  },

  // 跳转完善信息页
  gotoCardinfo () {
    let url = `${this.domain}a/user/${getApp().globalData.mallId}/cardinfo`
    common.goRoutePage(url)
  },

  async subscribeSignUpMessage () {
    const authApplyId = await this.requestSubscribeMessageByMsgkey(1002)
    this.setData({
      authApplyId,
    })
    let isLogin = this.data.isLogin
    let isCanSignUp = this.data.isCanSignUp
    if (!isCanSignUp) { return }
    if (!isLogin) {
      let url = this.pageUrl
      common.goAuthPage(url)
      return
    }
    this.signUp()
  },

  async subscribeSignMessage () {
    const authApplyId = await this.requestSubscribeMessageByMsgkey(1000)
    this.signRemind(authApplyId)
  },
  async subscribeActivityStartMessage () {
    const authApplyId = await this.requestSubscribeMessageByMsgkey(1001)
    this.startRemind(authApplyId)
  },

  signRemind: function (authApplyId) {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.promotionID,
      AuthApplyId: authApplyId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}SignStartRemind`, postData, {
      successCallback: function (res) {
        that.getActivityInfo()
      },
      errorCallback: function (res) {

      },
    })
  },
  startRemind: function (authApplyId) {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.promotionID,
      AuthApplyId: authApplyId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}ActivityStartRemind`, postData, {
      successCallback: function (res) {
        that.getActivityInfo()
      },
      errorCallback: function (res) {

      },
    })
  },

  getShareData: function (data) {
    let shareData = this.data.shareData
    shareData.ShareTitle = data.appletShareTitle || data.Name
    shareData.ShareContent = data.appletShareContent || data.SubTitle
    shareData.SharePhoto = data.appletShareImg ? common.formatImgUrl(data.appletShareImg, 500, 500, 3, 100, '_raw') : data.appletShareImg
    this.setData({
      shareData: shareData,
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.popPay = this.selectComponent('#popPay')
    let isLogin = common.isLogin()
    this.setData({
      isLogin: isLogin,
      isCanSignUp: false, // 详情接口拉取完之后才能点击按钮
    })
    this.getActivityInfo()
    this.getcardIscomplete()
    // wx.showShareMenu({
    //   withShareTicket: true,
    //   menus: ['shareAppMessage', 'shareTimeline']
    // })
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
      imageUrl: this.data.shareData.SharePhoto,
    }
  },
  onShareTimeline: function () {
    this.closepal()
    var pageUrl = encodeURIComponent(this.pageUrl)
    return {
      title: this.data.shareData.ShareTitle,
      query: `id=${this.data.promotionID}&changeMid=${getApp().globalData.mallId}&pageUrl=${pageUrl}`,
    }
  },

}))