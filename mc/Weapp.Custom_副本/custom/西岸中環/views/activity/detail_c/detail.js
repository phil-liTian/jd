// views/activity/detail/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const site = require('../utils/site')

Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        promotionID: -1,
        promotionStartTime: "", //活动开始时间
        div_signUpInfo: "none", //报名说明是否隐藏
        p_AuditInfo: "none", //审核要求是否隐藏
        p_DeductionBonusInfo: "none", //报名要求是否隐藏
        p_ConditionInfo: "none", //报名条件是否隐藏
        span_DeductionBonus: "display",
        span_DeductionBonusUnit: "none",
        span_DeductionPrice: "none",
        span_DeductionPriceUnit: "none",
        span_DeductionBonus2: "none",
        btnStart: "none",
        freeOrScore: "",
        scoreUnit: "none",
        price: "none",
        priceUnit: "none",
        btnStartStyle: "",
        scoreUnitDec: "积分+ ",
        freeOrScoreDec: "免费参与",
        btnStartDec: "立即报名",
        spanSignUp: "报名需扣减",
        span_DeductionBonus2Dec: "，若未通过审核，则会返还积分",
        span_DeductionBonusUnitDec: "积分+",
        activityInfo: {},
        shareData: {},
        beginShare: false,
        isLogin: false,
        isShowDiscountMcComfirm: false,
        isPayShow: false,
        signUpTitle: "提交成功",
        scorePayPop: false,
        onlyScore: false,
        posterdata: {},//海报分享数据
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
        isWriteRI: false,
        choiceSessionDateList: [],
        choiceSessionDateListShow: [],
        choiceSessionModelList: [],
        enabledarr: [],
        sessionSelected: [],
        selectedDate: '',
        sessionID: -1,
        nextBtnDisabled: true, // 多场次的时候如果都报名则底部下一步按钮置灰切不可点击
        modelSelected: [], // 选择的场次集合
        modelSelectedListShow: false,
        isShowMoreDate: false,
        sessionInfo: {},
        person: 0,
        writeRIShow: false,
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
            scoreUnitDec: getApp().globalData.jifen + "+",
            span_DeductionBonus2Dec: "，若未通过审核，则会返还" + getApp().globalData.jifen,
            span_DeductionBonusUnitDec: getApp().globalData.jifen + "+",
        })
        this.setData({
            promotionID: options.id
        })
    },

    getActivityInfo: function () {
        let div_signUpInfo = this.data.div_signUpInfo;
        let p_AuditInfo = this.data.p_AuditInfo;
        let p_DeductionBonusInfo = this.data.p_DeductionBonusInfo;
        let p_ConditionInfo = this.data.p_ConditionInfo;
        let span_DeductionBonus = this.data.span_DeductionBonus;
        let span_DeductionBonusUnit = this.data.span_DeductionBonusUnit;
        let span_DeductionPrice = this.data.span_DeductionPrice;
        let span_DeductionPriceUnit = this.data.span_DeductionPriceUnit;
        let span_DeductionBonus2 = this.data.span_DeductionBonus2;
        let span_DeductionBonus2Dec = this.data.span_DeductionBonus2Dec;
        let span_DeductionBonusUnitDec = this.data.span_DeductionBonusUnitDec;
        let spanSignUp = this.data.spanSignUp;
        let btnStart = this.data.btnStart;
        let btnStartStyle = this.data.btnStartStyle;
        let btnStartDec = this.data.btnStartDec;
        let freeOrScore = this.data.freeOrScore;
        let scoreUnit = this.data.scoreUnit;
        let price = this.data.price;
        let priceUnit = this.data.priceUnit;
        let scoreUnitDec = this.data.scoreUnitDec;
        let freeOrScoreDec = this.data.freeOrScoreDec;
        wx.removeStorageSync("SignInfo");
        var that = this;
        var postData = {
            MallID: getApp().globalData.mallId,
            PromotionID: this.data.promotionID,
            UserToken: common.getAuthToken(),
            Version: 2
        }
        common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/GetActivityInfoV2', postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var promo = res.d;
                    that.getShareData(promo)
                    promo.IsSupportAppletShare ? wx.showShareMenu() : wx.hideShareMenu()
                    promo.Photo = common.formatImgUrl(promo.Photo, 680, 354, 1, 100, '_raw');
                    let promotionStartTime = promo.StartTime;
                    let time = common.dateFormat(promo.StartTime, 'yyyy.MM.dd HH:mm:ss') + '至' + common.dateFormat(promo.EndTime, 'yyyy.MM.dd HH:mm:ss');
                    promo.time = time;
                    if (promo.IsMultiSession && promo.IsUserNotSign && promo.AnotherStatus == 2) {
                        // 获取多场次日期和时间
                        that.getChoiceList()
                    }
                    if (promo.IsNeedSignUp) {
                        let actNumber = "";
                        if (promo.IsAudit) {
                            actNumber = "限" + promo.TotalCountLimit + "人";
                        } else {
                            if (promo.TotalCountLimit) {
                                actNumber = promo.TotalSurplusCount > 0 ? "剩余" + promo.TotalSurplusCount + "人" : '';
                            }
                            if (promo.IsFulled) { //报名是否已经报满(True：已满；False：未满)
                                actNumber = "已满额";
                            }
                        }
                        if (promo.IsSessionSignFull) {
                            actNumber = "活动名额已满";
                        }
                        if (promo.IsHideActivityQuota) {
                            actNumber = "参与名额有限，快来报名吧";
                        }
                        promo.actNumber = actNumber;
                    }
                    //活动规则
                    if (promo.IsNeedSignUp && (promo.IsNeedCardType || promo.IsIncludeVipCard || promo.IsBindMobile || promo.IsDeductionBonus || promo.IsAudit || promo.IsNeedFee)) {
                        div_signUpInfo = "display";
                        //报名条件 start
                        let conditionDesc = "";
                        //绑定手机号
                        if (promo.IsBindMobile) {
                            p_ConditionInfo = "display";
                            conditionDesc = "报名时需提供手机号";
                        }
                        //付费会员
                        if (promo.IsIncludeVipCard) {
                            p_ConditionInfo = "display";
                            conditionDesc += "限" + promo.VipCardName;
                        }
                        //会员等级
                        if (promo.IsNeedCardType) {
                            p_ConditionInfo = "display";
                            if (conditionDesc.length > 0) {
                                conditionDesc += "，";
                            }
                            if (promo.IsIncludeVipCard) {
                                if (promo.IsAllCardType) {
                                    conditionDesc += "且为会员可参与";
                                } else {
                                    conditionDesc += "且类型为:" + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + "可参与。"; //报名要求
                                }
                            } else {
                                if (promo.IsAllCardType) {
                                    conditionDesc += "限会员参与";
                                } else {
                                    conditionDesc += "限" + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + "参与。"; //报名要求
                                }
                            }
                        }
                        promo.mallCardTypeNameStr = promo.MallCardTypeName.replace(/,/g, '、').substring(0, promo.MallCardTypeName.length - 1)
                        promo.conditionDesc = conditionDesc;
                        if (promo.IsAudit) {
                            p_AuditInfo = "display";
                        }
                        if (promo.IsDeductionBonus && promo.IsNeedFee) {
                            p_DeductionBonusInfo = "display";
                            span_DeductionBonusUnit = "display";
                            span_DeductionPrice = "display";
                            span_DeductionPriceUnit = "display";
                            //审核要求
                            if (promo.IsAudit) {
                                //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分跟支付金额。”这段话
                                span_DeductionBonus2 = "display";
                                span_DeductionBonus2Dec = "，若未通过审核，则会返还" + that.data.jifen + "和金额";
                            }
                        } else {
                            if (promo.IsDeductionBonus) {
                                p_DeductionBonusInfo = "display";
                                span_DeductionBonusUnit = "display";
                                span_DeductionBonusUnitDec = that.data.jifen;
                                //审核要求
                                if (promo.IsAudit) {
                                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                                    span_DeductionBonus2 = "display";
                                    span_DeductionBonus2Dec = "，若未通过审核，则会返还" + that.data.jifen;
                                }
                            }
                            if (promo.IsNeedFee) {
                                p_DeductionBonusInfo = "display";
                                span_DeductionBonus = "none";
                                span_DeductionPrice = "display";
                                span_DeductionPriceUnit = "display";
                                spanSignUp = "报名需支付";
                                //审核要求
                                if (promo.IsAudit) {
                                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还支付金额。”这段话
                                    span_DeductionBonus2 = "display";
                                    span_DeductionBonus2Dec = "，若未通过审核，则会返还金额";
                                }
                            }
                        }
                    }
                    if (promo.AvatarList && promo.AvatarList.length > 0) {
                        for (var n in promo.AvatarList) {
                            if (common.isNullOrEmpty(promo.AvatarList[n])) {
                                promo.AvatarList[n] = "https://i1.mallcoo.cn/sp_mall/770cf7d5-33e7-453c-a0a0-e38660829cbb.png"
                            } else {
                                if (promo.AvatarList[n].indexOf("http") == -1) {
                                    promo.AvatarList[n] = common.formatImgUrl(promo.AvatarList[n], 60, 60, 1, 80);
                                }
                            }
                        }
                    }
                    //报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
                    var btnStartDec = '立即报名',
                        btnStartStyle = '';
                    btnStart = "display";
                    switch (promo.AnotherStatus) {
                        case 0:
                            btnStart = "none";
                            break;
                        case 1:
                            btnStartDec = promo.IsShowSignRemindBtn ? '报名开始提醒' : '报名即将开始';
                            btnStartStyle = promo.IsShowSignRemindBtn ? '' : 'disabled';
                            break;
                        case 2:
                            btnStartDec = '立即报名';
                            break;
                        case 3:
                            btnStartDec = '报名已截止';
                            btnStartStyle = 'disabled';
                            promo.actNumber = "";
                            break;
                        case 4:
                            btnStartDec = '活动结束';
                            btnStartStyle = 'disabled';
                            btnStart = "display";
                            promo.actNumber = "";
                            break;
                        case 5:
                            btnStartDec = '已报满';
                            btnStartStyle = 'disabled';
                            break;
                        case 6:
                            btnStartStyle = 'disabled';
                            promo.isShowUserSignLimit = true;
                            break;
                        case 7:
                            btnStartDec = '查看券详情';
                            break;
                        case 8:
                            btnStartDec = '查看订单列表';
                            break;
                        case 9:
                            btnStartDec = '查看订单详情';
                            break;
                        case 10:
                            btnStartDec = that.data.jifen + '不足';
                            btnStartStyle = 'disabled';
                            break;
                    }
                    freeOrScoreDec = promo.IsHideFeeTip ? '' : freeOrScoreDec
                    if (promo.IsDeductionBonus && promo.IsNeedFee) {
                        scoreUnit = "display";
                        price = "display";
                        priceUnit = "display";
                        freeOrScoreDec = promo.DeductionBonus;
                    } else {
                        if (promo.IsDeductionBonus) {
                            freeOrScoreDec = promo.DeductionBonus;
                            scoreUnit = "display";
                            scoreUnitDec = " " + that.data.jifen;
                            if (!promo.IsMultiSession && !promo.IsWriteRI) {
                                that.setData({
                                    onlyScore: true
                                })
                            }
                        }
                        if (promo.IsNeedFee) {
                            freeOrScore = "none";
                            price = "display";
                            priceUnit = "display";
                        }
                    }
                    //let miniurl = "/" + getApp().globalData.mallId + "/actv/de?id=" + that.data.promotionID; //跳转链接
                    let miniurl = that.pageUrl;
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
                            titType: 5,//团购 秒杀 拼团 储值卡 活动 优惠
                            Bonus: promo.DeductionBonus,
                            SkuPrice: promo.PayAmount,
                            MarketPrice: 0,
                            Name: promo.Name,//商品名称
                            goodsImg: promo.Photo,//商品图片
                            miniQrcode: api.ApiRootUrl_LiteApp + 'WxMiniAppCode/GetWxaShortCode?appId=' + getApp().globalData.appId + '&path=' + encodeURIComponent(miniurl) + "&mallId=" + getApp().globalData.mallId, //分享链接地址
                            bImg: 'https://i1.mallcoo.cn/sp_mall/750a19e8-07e2-4f6c-a9e0-e141c37d21d4.png',//爆款图标
                        },
                        codeImage: promo.CodeImage,
                        imageKeyword: promo.ImageKeyword
                    })
                }
            },
            errorCallback: function (res) {
                that.setData({
                    isCanSignUp: true
                })
                wx.showModal({
                    content: res.e,
                    showCancel: false,
                    success: function (res) {
                        if (res.confirm) { //这里是点击了确定以后
                            wx.navigateBack({
                                delta: 1
                            })
                        } else { }
                    }
                })
            }
        });
    },

    signUp: function () {

        let promo = this.data.activityInfo;
        let SignUpRecord = this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpRecord';
        if (promo.IsSignUp) { //是否已报名
            if (promo.IsMultiSession) { //多场次    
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
                            if (res.confirm) { //这里是点击了确定以后
                                common.goRoutePage(SignUpRecord);
                            }
                        }
                    })
                    return;
                }
                if (promo.IsAudit) { //需要审核
                    if (promo.AuditStatus == 1) { //待审核
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: "您已报名，请耐心等待审核结果",
                        });
                        return;
                    }
                }
            }
        }
        //有会员等级限制且当前用户还不是会员
        if (promo && promo.IsNeedCardType) {
            if (!promo.IsMallCard) {
                let that = this;
                wx.showModal({
                    content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
                    success: function (res) {
                        if (res.confirm) { //这里是点击了确定以后
                            let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                            let Obc = that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirectUrl);
                            common.goRoutePage(Obc);
                        } else { }
                    }
                })
                return;
            } else {
                var that = this;
                var postData = {
                    MallID: getApp().globalData.mallId
                }
                common.invokeAPI(getApp().globalData.ApiRootUrl_User + 'MallCard/Get', postData, {
                    successCallback: function (res) {
                        if (promo.IsAllCardType) {
                            //不需要判断会员卡等级
                            that.checkOnlyScore();
                        } else {
                            //需要判断会员卡等级
                            if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
                                that.checkOnlyScore();
                            } else {
                                wx.showToast({
                                    icon: 'none',
                                    duration: 2000,
                                    title: "对不起，您的会员卡等级不符合报名条件",
                                });
                                return;
                            }
                        }

                    },
                    errorCallback: function (res) {
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: "对不起，获取会员卡信息失败",
                        });
                        return;
                    }
                });
            }
        } else {
            this.checkOnlyScore();
        }
    },

    checkOnlyScore: function () {
        let onlyScore = this.data.onlyScore;
        if (onlyScore) {
            this.setData({
                scorePayPop: true
            })
        } else {
            this.DeductionBonus();
        }
    },

    scorePayCancel: function () {
        this.setData({
            scorePayPop: false
        })
    },

    scorePayConfirm: function () {
        this.setData({
            scorePayPop: false
        })
        this.DeductionBonus();
    },

    DeductionBonus: function () {
        let promo = this.data.activityInfo
        let that = this
        //是否需要扣减积分
        if (promo && (promo.IsDeductionBonus || promo.IsNeedFee)) {
            if (promo.IsDeductionBonus && (promo.Bonus < promo.DeductionBonus)) {
                //积分不够
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: "您的" + that.data.jifen + "不足，无法报名",
                });
                return;
            } else {
                //积分足够
                if (promo.IsMultiSession) {
                    //多场次
                    if (promo.IsSessionTimeEnd) {
                        //报名结束
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: "来晚了一步，所有场次报名时间已结束",
                        });
                        return;
                    } else {
                        if (promo.IsSessionSignFull) {
                            //场次已爆满
                            wx.showToast({
                                icon: 'none',
                                duration: 2000,
                                title: "太火爆了，所有场次均已报满",
                            });
                            return;
                        }
                        if (promo.IsUserNotSign) {
                            //用户未报完所有场次，跳转场次选择
                            // let authApplyId = this.data.authApplyId
                            // var signUpResult = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}`
                            // signUpResult += authApplyId ? "&authApplyId=" + authApplyId : ''
                            // common.goRoutePage(signUpResult);
                            this.nextTap()
                        } else {
                            //用户已报完所有场次
                            wx.showToast({
                                icon: 'none',
                                duration: 2000,
                                title: "所有剩余场次您均已报名参与",
                            });
                            return;
                        }
                    }
                    return;
                }
                if (promo && promo.IsWriteRI) {
                    //跳转到报名信息填写页面（或展示填写报名信息的DIV）
                    let authApplyId = this.data.authApplyId
                    let ActivitySignUp = this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/signupV2?id=' + this.data.promotionID + "&isAudit=" + promo.IsAudit + "&isWriteRI=" + promo.IsWriteRI;
                    ActivitySignUp += authApplyId ? "&authApplyId=" + authApplyId : ''
                    common.goRoutePage(ActivitySignUp);
                    return;
                }
                this.SignPost();
            }
        } else {
            if (promo.IsMultiSession) {
                //多场次
                if (promo.IsSessionTimeEnd) {
                    //报名结束
                    wx.showToast({
                        icon: 'none',
                        duration: 2000,
                        title: "来晚了一步，所有场次报名时间已结束",
                    });
                    return;
                } else {
                    if (promo.IsSessionSignFull) {
                        //场次已爆满
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: "太火爆了，所有场次均已报满",
                        });
                        return;
                    }
                    if (promo.IsUserNotSign) {
                        //用户未报完所有场次，跳转场次选择
                        // let authApplyId = this.data.authApplyId
                        // var signUpResult = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}`
                        // signUpResult += authApplyId ? "&authApplyId=" + authApplyId : ''
                        // common.goRoutePage(signUpResult);
                        this.nextTap()
                    } else {
                        //用户已报完所有场次
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: "所有剩余场次您均已报名参与",
                        });
                        return;
                    }
                }
                return;
            }
            this.SignPost();
        }
    },
    captchTextarea: function (e) {
        var msg = e.detail.value
        this.setData({
            inputText: msg
        })
    },
    captchkeyConfirm: function () {
        this.SignPost()
    },
    captchkeyCancel: function () {
        this.setData({
            showCaptchkey: false,
            inputText: ''
        })
    },
    refreshCaptch: function () {
        var postData = {
            MallID: getApp().globalData.mallId,
        }
        let that = this
        common.invokeAPI(api.ApiRootUrl_Hui_Common + 'RefreshVCode', postData, {
            successCallback: function (res) {
                that.setData({
                    codeImage: res.d.CodeImage,
                    imageKeyword: res.d.ImageKeyword
                })
            },
            errorCallback: function (res) {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: res.e ? res.e : res.errMsg,
                });
            }
        })
    },
    SignPost: function () {
        let promo = this.data.activityInfo;
        let that = this;
        let authApplyId = this.data.authApplyId
        let ActivitySignUp = this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/signupV2?id=' + this.data.promotionID + "&isAudit=" + promo.IsAudit + "&isWriteRI=" + promo.IsWriteRI;
        ActivitySignUp += authApplyId ? "&authApplyId=" + authApplyId : ''
        if (promo && promo.IsWriteRI) {
            //跳转到报名信息填写页面（或展示填写报名信息的DIV）
            common.goRoutePage(ActivitySignUp);
            return;
        } else {
            if (that.data.activityInfo.IsNeedFee) {
                //金额支付
                common.goRoutePage(ActivitySignUp);
                return
            }
            let isShowAntiBrushing = this.data.activityInfo.IsShowAntiBrushing
            if (isShowAntiBrushing && common.isNullOrEmpty(this.data.inputText)) {
                this.setData({
                    showCaptchkey: true
                })
                return
            }
            this.setData({
                btnStartDec: "提交中…",
                btnStartStyle: "disabled"
            })
            var postData = {
                MallID: getApp().globalData.mallId,
                PromotionID: this.data.promotionID,
                PromotionName: this.data.activityInfo.Name,
                PromotionStartTime: this.data.promotionStartTime
            }
            if (authApplyId) {
                postData.AuthApplyId = authApplyId
            }
            if (isShowAntiBrushing) {
                postData.InputCode = this.data.inputText
                postData.ImageKeyword = this.data.imageKeyword
            }
            common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'SignUp', postData, {
                successCallback: function (res) {
                    if (res && res.d) {
                        if (res.d.SignResult) {
                            var parUrl = "";
                            let activityInfo = that.data.activityInfo;
                            let signUpResult = "";
                            let _free = true;
                            let _bonus = false;
                            let _price = false;
                            let _audit = false;
                            let isShowDiscountMcComfirm = true;
                            let isPayShow = false;
                            let signUpTitle = "提交成功"
                            if (activityInfo.IsDeductionBonus) {
                                _free = false;
                                _bonus = true;
                            }
                            if (activityInfo.IsNeedFee) {
                                _free = false;
                                _price = true;
                            }
                            if (activityInfo.IsAudit) {
                                _audit = true;
                            }
                            if (_free) {
                                //无积分无金额
                                if (_audit) {
                                    //需要审核
                                    signUpResult = '请耐心等待审核结果';
                                } else {
                                    //无需审核
                                    signUpTitle = "报名成功";
                                    signUpResult = '已成功报名，请留意入场时间以免错过精彩活动';
                                }
                            } else {
                                //有支付积分金额 
                                if (_audit) {
                                    //需审核
                                    if (_bonus) {
                                        //单积分支付
                                        signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + that.data.jifen;
                                    }
                                    if (_price) {
                                        //单金额支付
                                        isShowDiscountMcComfirm = false;
                                        common.goRoutePage(ActivitySignUp);
                                    }

                                } else {
                                    if (_price) {
                                        //单金额支付
                                        isShowDiscountMcComfirm = false;
                                        common.goRoutePage(ActivitySignUp);
                                    }
                                    //无需审核
                                    signUpResult = '已成功报名，请留意入场时间以免错过精彩活动';
                                }
                            }
                            let signUpDetail = that.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpDetail?id=' + that.data.promotionID + '&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
                            that.setData({
                                signUpTitle: signUpTitle,
                                signUpDetail: signUpDetail,
                                signUpResult: signUpResult,
                                signResult: res.d,
                                isPayShow: isPayShow,
                                isShowDiscountMcComfirm: isShowDiscountMcComfirm,
                                showCaptchkey: false
                            })
                        }
                    } else {
                        that.ShowFail(res, "提交失败");
                    }
                },
                errorCallback: function (res) {
                    that.setData({
                        showCaptchkey: false
                    })
                    if (res.m == 329) {
                        wx.showModal({
                            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
                            success: function (res) {
                                if (res.confirm) { //这里是点击了确定以后
                                    let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                                    let Bindmobile = that.domain + "a/user/" + getApp().globalData.mallId + "/bindmobile?redirectUrl=" + redirectUrl;
                                    common.goRoutePage(Bindmobile);
                                } else { }
                            }
                        })
                    } else if (res.m == 403) {
                        wx.showModal({
                            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
                            success: function (res) {
                                if (res.confirm) { //这里是点击了确定以后
                                    let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                                    let Obc = that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + redirectUrl;
                                    common.goRoutePage(Obc);
                                } else { }
                            }
                        })
                    } else if (res.m == 332) {
                        //验证码失败
                        wx.showToast({
                            icon: 'none',
                            duration: 2000,
                            title: res.e ? res.e : res.errMsg,
                        });
                        that.setData({
                            inputText: '',
                            btnStartDec: "立即报名",
                            btnStartStyle: ''
                        })
                    } else {
                        that.ShowFail(res);
                    }
                }
            });
        }
    },

    getQueryString: function (parUrl, name) {
        var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
        var num = parUrl.indexOf("?");
        parUrl = parUrl.substr(num + 1).match(reg);;
        if (parUrl != null) return unescape(parUrl[2]);
        return null;
    },

    closepay: function () {
        this.setData({
            isPayShow: false,
        })
        let signUpDetail = this.data.signUpDetail;
        if (!common.isNullOrEmpty(signUpDetail)) {
            common.goRoutePage(signUpDetail);
        }
    },

    checkDetail: function () {
        let signUpDetail = this.data.signUpDetail;
        if (!common.isNullOrEmpty(signUpDetail)) {
            common.goRoutePage(signUpDetail);
        }
    },

    backToList: function () {
        var pages = getCurrentPages() //当前页面栈
        let index = 0;
        for (var i in pages) {
            if (pages[i].route == "views/promotion/index/index") {
                index = i;
            }
        }
        if (index != 0) {
            let number = pages.length - index - 1;
            wx.navigateBack({
                delta: number
            });
        } else {
            let list = this.domain + "a/hui/" + getApp().globalData.mallId + '/promotion/index?t=1';
            common.goRoutePage(list, "redirectTo");
        }
    },

    ShowFail: function (res, message) {
        if (message) {
            wx.showToast({
                icon: 'none',
                duration: 2000,
                title: message,
            });
        } else {
            let that = this;
            if (res.m == 505) {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: "所有剩余场次您均已报名参与",
                });
            } else if (res.m == 508) {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: "太火爆了，所有场次均已报满",
                });
            } else if (res.m == 520) {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: "来晚了一步，所有场次报名时间已结束",
                });
            } else if (res.m == 523) {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: "您的" + that.data.jifen + "不足，无法报名",
                });
            } else {
                wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: res.e ? res.e : res.errMsg
                });
            }
        }
        this.setData({
            btnStartDec: "提交失败",
            btnStartStyle: "disabled",
            showCaptchkey: false
        })
    },

    startTap: function () {
        let btnStartDec = this.data.btnStartDec;
        switch (btnStartDec) {
            case "立即报名":
                if (this.data.btnStartStyle != "disabled") {
                    if (this.data.activityInfo.IsSatisfyDiscount) {
                        this.subscribeSignUpMessage();
                    } else {
                        common.showToast(this.data.activityInfo.DiscountDesc);
                    }

                }
                break;
            case "报名开始提醒":
                this.subscribeSignMessage()
                break;
            case "查看券详情":
                common.goRoutePage(this.domain + "a/coupon/" + getApp().globalData.mallId + '/MyCoupon/Details?couponID=' + this.data.activityInfo.CouponID);
                break;
            case "查看订单详情":
                common.goRoutePage(this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpDetail?id=' + this.data.activityInfo.ID + '&oid=' + this.data.activityInfo.OrderID + '&sessionid=' + this.data.activityInfo.SessionID);
                break;
            case "查看订单列表":
                common.goRoutePage(this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpRecord');
                break;
        }
    },

    async subscribeSignUpMessage() {
        const authApplyId = await this.requestSubscribeMessageByMsgkey(1002)
        this.setData({
            authApplyId
        })
        let isLogin = this.data.isLogin;
        let isCanSignUp = this.data.isCanSignUp;
        if (!isCanSignUp) { return }
        if (!isLogin) {
            let url = this.pageUrl;
            common.goAuthPage(url)
            return
        }
        this.signUp()
    },

    async subscribeSignMessage() {
        const authApplyId = await this.requestSubscribeMessageByMsgkey(1000)
        this.signRemind(authApplyId)
    },
    async subscribeActivityStartMessage() {
        const authApplyId = await this.requestSubscribeMessageByMsgkey(1001)
        this.startRemind(authApplyId)
    },

    signRemind: function (authApplyId) {
        let that = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            PromotionID: this.data.promotionID,
            AuthApplyId: authApplyId
        }
        common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'SignStartRemind', postData, {
            successCallback: function (res) {
                that.getActivityInfo();
            },
            errorCallback: function (res) {

            }
        });
    },
    startRemind: function (authApplyId) {
        let that = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            PromotionID: this.data.promotionID,
            AuthApplyId: authApplyId
        }
        common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'ActivityStartRemind', postData, {
            successCallback: function (res) {
                that.getActivityInfo();
            },
            errorCallback: function (res) {

            }
        });
    },

    getShareData: function (data) {
        let shareData = this.data.shareData
        shareData.ShareTitle = data.appletShareTitle || data.Name
        shareData.ShareContent = data.appletShareContent || data.SubTitle
        shareData.SharePhoto = data.appletShareImg ? common.formatImgUrl(data.appletShareImg, 500, 500, 3, 100, '_raw') : data.appletShareImg
        this.setData({
            shareData: shareData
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
        this.popPay = this.selectComponent("#popPay");
        let isLogin = common.isLogin();
        this.setData({
            isLogin: isLogin,
            isCanSignUp: false //详情接口拉取完之后才能点击按钮
        })
        this.getActivityInfo()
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

    //点击分享操作
    shareThis: function () {
        this.setData({
            beginShare: true
        });
    },

    closepal: function () {
        this.setData({
            beginShare: false
        });
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
        this.closepal();
        let shareUrl = this.shareUrl;
        return {
            title: this.data.shareData.ShareTitle,
            path: shareUrl,
            imageUrl: this.data.shareData.SharePhoto,
        }
    },
    onShareTimeline: function () {
        this.closepal();
        var pageUrl = encodeURIComponent(this.pageUrl);
        return {
            title: this.data.shareData.ShareTitle,
            query: 'id=' + this.data.promotionID + '&changeMid=' + getApp().globalData.mallId + "&pageUrl=" + pageUrl
        }
    },

    /**
     * 场次选择start
     */
    getChoiceList: function () {
        let that = this
        let promotionID = this.data.promotionID
        let freeOrScore = this.data.freeOrScore
        let freeOrScoreDec = this.data.freeOrScoreDec
        let scoreUnit = this.data.scoreUnit
        let price = this.data.price
        let priceUnit = this.data.priceUnit
        let scoreUnitDec = this.data.scoreUnitDec
        let sessionInfo = this.data.sessionInfo

        let postData = {
            MallID: getApp().globalData.mallId,
            PromotionID: promotionID,
            Version: 2,
        }
        common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetChoiseSessionList`, postData, {
            successCallback: function (res) {
                if (res && res.d) {
                    sessionInfo = res.d
                    let isAudit = res.d.IsAudit
                    let isWriteRI = res.d.IsWriteRI
                    let choiceSessionDateList = res.d.ChoiceSessionDateList
                    let choiceSessionModelList = res.d.ChoiceSessionModelList
                    let enabledarr = []
                    let moreDate = false
                    if (choiceSessionDateList.length == 0 || choiceSessionModelList.length == 0) {
                        return
                    }
                    if (res.d.PayType == 0) {
                        freeOrScoreDec = '免费参与'
                    } else if (res.d.PayType == 1) {
                        // 积分支付
                        freeOrScoreDec = res.d.PayBonus
                        scoreUnit = 'display'
                        scoreUnitDec = getApp().globalData.jifen
                    } else if (res.d.PayType == 2) {
                        // 金额支付
                        freeOrScore = 'none'
                        price = 'display'
                        priceUnit = 'display'
                    } else if (res.d.PayType == 3) {
                        // 混合支付
                        scoreUnit = 'display'
                        price = 'display'
                        priceUnit = 'display'
                        freeOrScoreDec = res.d.PayBonus
                    }
                    // 日期排序
                    choiceSessionDateList.sort(function (a, b) {
                        return a.SessionDate > b.SessionDate ? 1 : -1
                    })
                    if (choiceSessionDateList.length >= 6) {
                        moreDate = true
                    }
                    for (var i = 0; i < choiceSessionDateList.length; i++) {
                        // 格式化日期
                        if (i == 0) {
                            choiceSessionDateList[i].type = 'active'
                        } else {
                            choiceSessionDateList[i].type = ''
                        }
                        choiceSessionDateList[i].SessionDate = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd')
                        choiceSessionDateList[i].date = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy.MM.dd')
                        // 初始化日期选择控件数据
                        enabledarr.push(choiceSessionDateList[i].SessionDate)
                    }
                    for (var i = 0; i < choiceSessionModelList.length; i++) {
                        choiceSessionModelList[i].SessionDate = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd')
                        choiceSessionModelList[i].date = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy.MM.dd')
                        // 格式化场次选择时间
                        choiceSessionModelList[i].SessionStartTime = common.dateFormat(choiceSessionModelList[i].SessionStartTime, 'HH:mm')
                        choiceSessionModelList[i].SessionEndTime = common.dateFormat(choiceSessionModelList[i].SessionEndTime, 'HH:mm')
                        choiceSessionModelList[i].IsAudit = isAudit
                        choiceSessionModelList[i].type = ''
                    }
                    choiceSessionModelList.forEach(item => {
                        choiceSessionDateList.forEach(ele => {
                            if (item.SessionDate == ele.SessionDate) {
                                item.week = ele.Week
                            }
                        })
                    })
                    that.setData({
                        choiceSessionDateList: choiceSessionDateList,
                        choiceSessionModelList: choiceSessionModelList,
                        enabledarr: enabledarr,
                        isWriteRI: isWriteRI,
                        moreDate: moreDate,
                        freeOrScore: freeOrScore,
                        freeOrScoreDec: freeOrScoreDec,
                        scoreUnit: scoreUnit,
                        price: price,
                        priceUnit: priceUnit,
                        scoreUnitDec: scoreUnitDec,
                        sessionInfo,
                    })
                    that.htmlSelect(choiceSessionDateList[0])
                    that.sessionData(choiceSessionDateList[0].SessionDate)
                    if (that.data.sessionInfo.IsUserSignLimit) {
                        that.setData({
                            nextBtnDisabled: true,
                        })
                        common.showToast('已达报名次数上限')
                    }
                    if (that.data.sessionSelected.length) {
                        that.sessionChoice(that.data.sessionSelected[0].SessionID, that.data.sessionSelected[0].isSelected, that.data.sessionSelected[0].IsDisplaySuccess)
                    }
                }
            },
            errorCallback: function (res) {
                common.showToast(res.e ? res.e : res.errMsg)
            },
        })
    },
    sessionData: function (date) {
        let sessionSelected = []
        let choiceSessionModelList = this.data.choiceSessionModelList
        for (var i = 0; i < choiceSessionModelList.length; i++) {
            if (date == choiceSessionModelList[i].SessionDate) {
                // 初始化场次数据
                sessionSelected.push(choiceSessionModelList[i])
            }
        }
        // 时间排序
        sessionSelected.sort(function (a, b) {
            return a.SessionStartTime > b.SessionStartTime ? 1 : -1
        })

        let modelSelected = this.data.modelSelected
        modelSelected.forEach(item => {
            sessionSelected.forEach(ele => {
                if (item.SessionID == ele.SessionID) {
                    ele.isSelected = true
                    ele.numbers = item.numbers
                    ele.isNotEnough = item.isNotEnough
                }
            })
        })
        this.setData({
            sessionSelected: sessionSelected,
            // nextBtnDisabled: !isenable
        })
        this.calculation()
    },
    htmlSelect: function (curSelect) {
        let choiceSessionDateList = this.data.choiceSessionDateList
        let indexNum = choiceSessionDateList.indexOf(curSelect)
        let showArr = choiceSessionDateList.slice(indexNum, indexNum + 5)
        this.setData({
            choiceSessionDateListShow: showArr,
        })
    },
    dataChoiceTap: function (e) {
        let sessionDate = e.currentTarget.dataset.date
        console.log('choiceSessionDateListShow = ', this.data.choiceSessionDateListShow)
        this.dataChoice(sessionDate)
    },

    dataChoice: function (sessionDate) {
        let choiceSessionDateListShow = this.data.choiceSessionDateListShow
        let choiceSessionDateList = this.data.choiceSessionDateList

        for (var i in choiceSessionDateListShow) {
            choiceSessionDateListShow[i].type = ''

            if (choiceSessionDateListShow[i].SessionDate == sessionDate) {
                choiceSessionDateListShow[i].type = 'active'
            }
        }
        for (var i in choiceSessionDateList) {
            choiceSessionDateList[i].type = ''
            if (choiceSessionDateList[i].SessionDate == sessionDate) {
                choiceSessionDateList[i].type = 'active'
            }
        }
        this.setData({
            choiceSessionDateListShow: choiceSessionDateListShow,
            choiceSessionDateList: choiceSessionDateList,
        })
        this.sessionData(sessionDate)
    },
    sessionChoiceTap: function (e) {
        let sessionID = e.currentTarget.dataset.id
        let isSelected = e.currentTarget.dataset.isselected
        let isSuccess = e.currentTarget.dataset.issuccess
        this.sessionChoice(sessionID, isSelected, isSuccess)
    },
    sessionChoice: function (sessionID, isSelected, isSuccess) {
        if (isSuccess == 1) {
            return
        }
        let modelSelected = this.data.modelSelected
        let sessionSelected = this.data.sessionSelected
        let limit = this.data.sessionInfo.SignLimitCount
        if (isSelected) {
            modelSelected.forEach((item, index) => {
                if (item.SessionID == sessionID) {
                    modelSelected.splice(index, 1)
                    modelSelected.sort(function (a, b) {
                        return `${a.SessionDate} ${a.SessionStartTime}` > `${b.SessionDate} ${b.SessionStartTime}` ? 1 : -1
                    })
                }
            })
            sessionSelected.forEach(item => {
                if (item.SessionID == sessionID) {
                    item.numbers = 0
                    item.isSelected = false
                }
            })
            this.setData({
                sessionID,
                modelSelected,
                sessionSelected,
            })
            this.calculation()
            return
        }
        let choiceSessionModelList = this.data.choiceSessionModelList
        if (limit == 1) {
            modelSelected = []
            choiceSessionModelList.forEach((item, index) => {
                if (item.SessionID != sessionID) {
                    item.numbers = 0
                    item.isSelected = false
                }
            })
        }
        sessionSelected.forEach((item, index) => {
            if (item.SessionID == sessionID) {
                item.numbers = 1
                item.isSelected = true
                item.isNotEnough = false
                modelSelected.push(item)
                modelSelected.sort(function (a, b) {
                    return `${a.SessionDate} ${a.SessionStartTime}` > `${b.SessionDate} ${b.SessionStartTime}` ? 1 : -1
                })
            } else {
                if (limit == 1) {
                    item.numbers = 0
                    item.isSelected = false
                    modelSelected.splice(index, 1)
                }
            }
        })

        this.setData({
            modelSelected,
            sessionSelected,
            choiceSessionModelList,
            sessionID,
        })
        this.calculation()
    },
    // 数量获取
    callbackA: function (e) {
        let sessionID = e.detail.id
        let modelSelected = this.data.modelSelected
        let sessionSelected = this.data.sessionSelected
        console.log(e.detail.count)
        modelSelected.forEach(item => {
            if (item.SessionID == sessionID) {
                item.numbers = parseInt(e.detail.count)
                item.isNotEnough = item.numbers > item.StoreCount ? true : false
                // console.log('item = ', item)
            }
        })
        sessionSelected.forEach(item => {
            if (item.SessionID == sessionID) {
                item.numbers = parseInt(e.detail.count)
                item.isNotEnough = item.numbers > item.StoreCount ? true : false
                console.log('item = ', item)
            }
        })
        this.setData({
            modelSelected,
            sessionSelected,
        })
        this.calculation()
    },
    nextTap: function () {
        if (this.data.sessions <= 0) {
            common.showToast('请选择活动场')
            return
        }
        if (this.data.person > this.data.sessionInfo.SignLimitCount) {
            common.showToast(`最多可以报名${this.data.sessionInfo.SignLimitCount}人次`)
            return
        }
        this.checkCount()
    },
    calculation: function () {
        let modelSelected = this.data.modelSelected
        let sessions = modelSelected.length
        let person = 0
        console.log('modelSelected = ', modelSelected)
        modelSelected.forEach(item => {
            person += item.numbers
        })
        let nextBtnDisabled = person > 0 ? false : true
        this.setData({
            sessions,
            person,
            nextBtnDisabled,
        })
    },
    modelSelectedShow: function () {
        this.setData({
            modelSelectedListShow: !this.data.modelSelectedListShow,
        })
        console.log(this.data.modelSelected)
    },
    checkCount: function () {
        let that = this
        let postData = {
            MallID: getApp().globalData.mallId,
            PromotionID: this.data.promotionID,
            Version: 2,
        }
        let modelSelected = this.data.modelSelected
        let choiceSessionModelList = this.data.choiceSessionModelList
        common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetChoiseSessionList`, postData, {
            successCallback: function (res) {
                if (res && res.d) {
                    let modelList = res.d.ChoiceSessionModelList
                    let isNotEnough = false
                    modelSelected.forEach(ele => {
                        let isHave = false
                        modelList.forEach(item => {
                            if (item.SessionID == ele.SessionID) {
                                isHave = true
                                if (item.StoreCount < ele.numbers) {
                                    common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次仅剩${item.StoreCount}人次`)
                                    isNotEnough = true
                                    ele.StoreCount = item.StoreCount
                                    ele.isNotEnough = true
                                    choiceSessionModelList.forEach(entity => {
                                        if (entity.SessionID == item.SessionID) {
                                            entity.StoreCount = item.StoreCount
                                        }
                                    })
                                    that.setData({
                                        modelSelected,
                                        choiceSessionModelList,
                                    })
                                    let sessionDate = ele.SessionDate
                                    let choiceSessionDateList = that.data.choiceSessionDateList
                                    let dateJson = {}
                                    choiceSessionDateList.forEach(entity => {
                                        if (entity.SessionDate == sessionDate) {
                                            dateJson = entity
                                        }
                                    })
                                    for (var i in choiceSessionDateList) {
                                        if (choiceSessionDateList[i].SessionDate == sessionDate) {
                                            dateJson = choiceSessionDateList[i]
                                        }
                                    }
                                    if (choiceSessionDateList.length > 6) {
                                        that.htmlSelect(dateJson)
                                    }
                                    that.dataChoice(dateJson.SessionDate)
                                    that.sessionData(dateJson.SessionDate)
                                    return
                                }
                            }
                        })
                        if (!isHave) {
                            // 有场次无库存了
                            common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次已无库存`)
                            isNotEnough = true
                            ele.StoreCount = 0
                            ele.isNotEnough = true
                            choiceSessionModelList.forEach(entity => {
                                if (entity.SessionID == ele.SessionID) {
                                    entity.StoreCount = 0
                                }
                            })
                            that.setData({
                                modelSelected,
                                choiceSessionModelList,
                            })
                            let sessionDate = ele.SessionDate
                            let choiceSessionDateList = that.data.choiceSessionDateList
                            let dateJson = {}
                            choiceSessionDateList.forEach(entity => {
                                if (entity.SessionDate == sessionDate) {
                                    dateJson = entity
                                }
                            })
                            for (var i in choiceSessionDateList) {
                                if (choiceSessionDateList[i].SessionDate == sessionDate) {
                                    dateJson = choiceSessionDateList[i]
                                }
                            }
                            if (choiceSessionDateList.length > 6) {
                                that.htmlSelect(dateJson)
                            }
                            that.dataChoice(dateJson.SessionDate)
                            that.sessionData(dateJson.SessionDate)
                            return
                        }
                    })
                    if (isNotEnough) {
                        return
                    }
                    let sessionInfo = that.data.sessionInfo
                    // let sessionID = this.data.sessionID;
                    let isWriteRI = that.data.isWriteRI
                    let choiseSessionList = []
                    modelSelected.forEach(item => {
                        let obj = {
                            SessionID: item.SessionID,
                            Count: item.numbers,
                        }
                        choiseSessionList.push(obj)
                    })

                    console.log('choiseSessionList = ', choiseSessionList)
                    common.setCookie(site.Cookie_ActivitySessionList, JSON.stringify(choiseSessionList))
                    let authApplyId = that.data.authApplyId
                    let url = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/signupV2?id=${that.data.promotionID}&isAudit=${sessionInfo.IsAudit
                        }&isWriteRI=${isWriteRI}&isMulti=true`
                    url += authApplyId ? `&authApplyId=${authApplyId}` : ''
                    common.goRoutePage(url)
                }
            },
            errorCallback: function (res) {
                common.showToast(res.e ? res.e : res.errMsg)
            },
        })
    },
    showMoreDate() {
        this.setData({
            isShowMoreDate: true,
        })
    },
}))