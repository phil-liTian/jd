var promotionStartTime;

var promo = null;
var _id = '', $st_rid = '', actName = '', $st_title = '', _free = true, _couponSysType = '', _vcode = '';
_id = $st_rid = util.getQueryString('id');
$ActivitySignUp = $SiteDomain + $mid + '/activity/signupV2?id=' + _id;
$SignUpRecord = $SiteDomain + $mid + '/activity/SignUpRecord';
$st_isLazy = true;//是否延迟调用埋点方法
var weixin_timeout;
var confirmTip;

var detail = {
    get: function () {
        localStorage.removeItem("SelectSessionCount");
        localStorage.removeItem("SelectSession");
        localStorage.removeItem("SignInfo");
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            Version:2,
            UserToken: decodeURIComponent($token)
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetActivityInfoV2", postData, {
            successCallback: function (res) {
                $(".limitParentDiv").hide();
                //console.log(JSON.stringify(res));
                if (res != null && res.d != null) {
                    //带参二维码跳转
                    if (res.d.Version == 1) {
                        location.href = $SiteDomain + $mid + "Activity/detail?id=" + _id;
                        return;
                    }
                    //分享
                    PAShare(res.d);
                    promo = res.d;
                    actName = $st_title = res.d.Name;
                    _couponSysType = promo.CouponSysType;
                    _vcode = promo.Vcode;
                    statistics.doTrackPv();//埋点方法
                    //$("title").html(res.d.Name);
                    //IOS 修改微信title无效方案
                    var $body = $('body');
                    document.title = actName;
                    if (weixin_timeout == undefined) {
                        var $iframe = $("<iframe style='display:none;' src='" + $SiteDomain_Res + "img/noimage1.png'></iframe>");
                        $iframe.on('load', function () {
                            weixin_timeout = setTimeout(function () {
                                $iframe.off('load').remove();
                                clearTimeout(weixin_timeout);
                            }, 0);
                        }).appendTo($body);
                    }

                    $("#touPhoto").attr("src", util.formatImgUrl(res.d.Photo, 710, 340, 0, 100, "jpg")); //头图

                    $('#proCateTitle').html(res.d.Name);//标题
                    $('#actTitle').html(res.d.Name);//标题
                    $('#subTitle').html(res.d.SubTitle);//副标题

                    //图片地址临时处理成https
                    if (window.location.protocol == "https:") {
                        res.d.Article = res.d.Article.replace("http://i1.mallcoo.cn", "https://i1.mallcoo.cn");
                    }
                    $('#actMsgList').html(res.d.Article);
                    //活动时间
                    promotionStartTime = res.d.StartTime;
                    $('#starttime').html(util.dateFormat(res.d.StartTime, 'yyyy.MM.dd HH:mm:ss') + "-");
                    $('#endtime').html(util.dateFormat(res.d.EndTime, 'yyyy.MM.dd HH:mm:ss'));

                    //活动名额
                    if (res.d.IsNeedSignUp) {
                        if (!res.d.IsHideActivityQuota) {
                            $("#ppeopleNum").show();
                            if (res.d.IsAudit) {
                                $('#actNumber').html("限" + res.d.TotalCountLimit + "人");
                            } else {
                                if (res.d.TotalCountLimit) {
                                    $('#actNumber').html("剩余" + (res.d.TotalCountLimit - res.d.SignCount) + "人");
                                }
                                if (res.d.IsFulled) {//报名是否已经报满(True：已满；False：未满)
                                    $('#actNumber').html("已满额");
                                }                                
                                if (res.d.TotalSurplusCount > 0)
                                    $('#actNumber').html("剩余" + res.d.TotalSurplusCount + "人");
                                else
                                    $('#actNumber').html("已满额");
                            }
                            //if (promo.IsSessionSignFull || promo.IsSessionTimeEnd) {
                            //    $('#actNumber').html("活动名额已满");
                            //}
                            $("#signNumber").html("已参与" + res.d.SignCount + "人");
                        } else {
                            $("#ppeopleNum").hide();
                        }
                    } else {
                        $("#signupView").hide();
                    }

                    //活动规则
                    var reg = new RegExp("\r\n", "g");
                    var reg1 = new RegExp("\n", "g");
                    var reg2 = new RegExp(" ", "g");
                    $('#actPact').html(res.d.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />"));

                    //是否展示报名说明（需要报名且“审核要求”、“积分扣减”、“报名条件（分为会员卡等级和手机号）”至少有一个在展示）
                    if (res.d.IsNeedSignUp && (res.d.IsNeedCardType || res.d.IsIncludeVipCard || res.d.IsBindMobile || res.d.IsDeductionBonus || res.d.IsAudit || res.d.IsNeedFee)) {
                        $("#div_signUpInfo").show();

                        //报名条件 start
                        var conditionDesc = "";
                        //绑定手机号
                        if (res.d.IsBindMobile) {
                            $('#p_ConditionInfo').show();
                            conditionDesc = "报名时需提供手机号"
                        }
                        //付费会员
                        if (res.d.IsIncludeVipCard) {
                            $('#p_ConditionInfo').show();
                            conditionDesc += "限" + res.d.VipCardName;
                        }

                        //会员等级
                        if (res.d.IsNeedCardType) {
                            $('#p_ConditionInfo').show();
                            if (conditionDesc.length > 0) {
                                conditionDesc += ",";
                            }
                            if (res.d.IsIncludeVipCard) {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += "且为会员可参与";
                                }
                                else {
                                    conditionDesc += "且类型为:" + res.d.MallCardTypeName.substring(0, res.d.MallCardTypeName.length - 1) + "可参与。";//报名要求
                                }
                            } else {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += "限会员参与";
                                }
                                else {
                                    conditionDesc += "限" + res.d.MallCardTypeName.substring(0, res.d.MallCardTypeName.length - 1) + "参与。";//报名要求
                                }
                            }
                        }
                        $('#span_Condition').html(conditionDesc);
                        //报名条件 end
                        if (res.d.IsAudit) {
                            $("#p_AuditInfo").show();
                        }
                        if (res.d.IsDeductionBonus && res.d.IsNeedFee) {
                            $("#p_DeductionBonusInfo").show();
                            $("#span_DeductionBonusUnit").show();
                            $("#span_DeductionPrice").show();
                            $("#span_DeductionPriceUnit").show();
                            $("#span_DeductionBonus").html(res.d.DeductionBonus);
                            $("#span_DeductionPrice").html(res.d.PayAmount);
                            //审核要求
                            if (res.d.IsAudit) {
                                //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分跟支付金额。”这段话
                                $("#span_DeductionBonus2").show();
                                $("#span_DeductionBonus2").html("，若未通过审核，则会返还积分和金额");
                            }
                        } else {
                            if (res.d.IsDeductionBonus) {
                                $("#p_DeductionBonusInfo").show();
                                $("#span_DeductionBonusUnit").show();
                                $("#span_DeductionBonusUnit").html("积分");
                                $("#span_DeductionBonus").html(res.d.DeductionBonus);
                                //审核要求
                                if (res.d.IsAudit) {
                                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                                    $("#span_DeductionBonus2").show();
                                    $("#span_DeductionBonus2").html("，若未通过审核，则会返还积分");
                                }
                                confirmTip = "<span><em class='fc_default'>-" + res.d.DeductionBonus + "</em> 积分</span>";
                            }
                            if (res.d.IsNeedFee) {
                                $("#p_DeductionBonusInfo").show();
                                $("#span_DeductionBonus").hide();
                                $("#span_DeductionPrice").show();
                                $("#span_DeductionPriceUnit").show();
                                $("#span_DeductionPrice").html(res.d.PayAmount);
                                $("#span_SignUp").html("报名需支付");
                                //审核要求
                                if (res.d.IsAudit) {
                                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还支付金额。”这段话
                                    $("#span_DeductionBonus2").show();
                                    $("#span_DeductionBonus2").html("，若未通过审核，则会返还金额");
                                }
                            }
                        }
                    }

                    //报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
                    var btnText = '立即报名', btnClass = 'font16';
                    if (res.d.Status == 3) {
                        btnText = '活动结束';
                        btnClass = 'font16 disabled';
                        $("#btnStart").attr("disabled", "true");
                        $("#btnStart").show();
                    } else {
                        if (promo.IsNeedSignUp) {
                            $("#btnStart").show();
                            if (promo.IsSignUp) {//是否已报名
                                if (promo.SessionType == 2) {
                                    //多场次
                                    //if (promo.IsSignUp) {
                                    //    btnText = '查看券包';
                                    //    btnClass = 'font16';                                       
                                    //} else {
                                    //    btnText = '立即报名';
                                    //    btnClass = 'font16';
                                    //}
                                    btnText = '立即报名';
                                    btnClass = 'font16';
                                    //if (promo.IsUserSignLimit) {
                                    //    btnClass = 'font16 disabled';
                                    //    $("#btnStart").attr("disabled", "true");
                                    //    $(".limitParentDiv").show();
                                    //}

                                } else {
                                    if (promo.IsAudit) {//需要审核
                                        if (promo.AuditStatus == 1) {//待审核
                                            btnText = '立即报名';
                                        } else if (promo.AuditStatus == 2) {//审核通过
                                            btnText = '查看券详情';
                                        } else if (promo.AuditStatus == 3) {//审核不通过
                                            btnText = '立即报名';
                                        }
                                    } else {//不需要审核
                                        if (promo.IsPayMent) {
                                            btnText = '查看券详情';
                                        } else {
                                            btnText = '立即报名';
                                        }

                                    }
                                    btnClass = 'font16';
                                }
                            } else {//未报名，即将开始，报名结束
                                var activityEndTime = new Date(promo.EndTime.replace("-", "/").replace("-", "/"));
                                var nowTime = new Date();
                                if (promo.IsFulled) {//报名是否已经报满(True：已满；False：未满)
                                    btnText = '已报满';
                                    btnClass = 'font16 disabled';
                                    $("#btnStart").attr("disabled", "true");
                                } else {
                                    var startTime = new Date(promo.SignStartTime.replace("-", "/").replace("-", "/"));
                                    var endTime = new Date(promo.SignEndTime.replace("-", "/").replace("-", "/"));
                                    if (startTime > nowTime)//如果开始时间大于当前时间，即将开始
                                    {
                                        btnText = '报名即将开始';
                                        btnClass = 'font16 disabled';
                                        $("#btnStart").attr("disabled", "true");
                                    }
                                    else if (startTime <= nowTime && endTime >= nowTime) {//如果开始时间小于等于当前时间并且结束时间大于等于当前时间，报名
                                        btnText = '立即报名';
                                        btnClass = 'font16';

                                    }
                                    else if (activityEndTime < nowTime)
                                    {
                                        btnText = '已结束';
                                        btnClass = 'font16 disabled';
                                        $("#btnStart").attr("disabled", "true");
                                        $("#ppeopleNum").hide();
                                    }
                                    else if (endTime < nowTime) {//如果结束时间小于当前时间，活动结束
                                        btnText = '报名已截止';
                                        btnClass = 'font16 disabled';
                                        $("#btnStart").attr("disabled", "true");
                                        $("#ppeopleNum").hide();
                                    }
                                }
                                if (promo.IsSessionSignFull) {
                                    btnText = '已报满';
                                    btnClass = 'font16 disabled';
                                    $("#btnStart").attr("disabled", "true");
                                }
                                if (promo.IsSessionTimeEnd) {
                                    btnText = '报名已截止';
                                    btnClass = 'font16 disabled';
                                    $("#btnStart").attr("disabled", "true");
                                    $("#ppeopleNum").hide();
                                }
                                if (activityEndTime < nowTime) {
                                    btnText = '已结束';
                                    btnClass = 'font16 disabled';
                                    $("#btnStart").attr("disabled", "true");
                                    $("#ppeopleNum").hide();
                                }
                                //多场次已达报名上限
                                if (promo.IsUserSignLimit) {
                                    btnClass = 'font16 disabled';
                                    $("#btnStart").attr("disabled", "true");
                                    $("#tipbar").html("已达报名次数上限");
                                    $("#tipbar").show();
                                }
                            }

                        } else {
                            $("#btnStart").hide();
                        }
                    }
                    if (promo.IsDeductionBonus && promo.IsNeedFee) {
                        _free = false;
                        $("#scoreUnit").show();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#freeOrScore").html(promo.DeductionBonus);
                        $("#price").html(promo.PayAmount);
                    } else {
                        if (promo.IsDeductionBonus) {
                            _free = false;
                            $("#freeOrScore").html(promo.DeductionBonus);
                            $("#scoreUnit").show();
                            $("#scoreUnit").html(" 积分");
                        }
                        if (promo.IsNeedFee) {
                            _free = false;
                            $("#freeOrScore").hide();
                            $("#price").show();
                            $("#priceUnit").show();
                            $("#price").html(promo.PayAmount);
                        }
                    }

                    // 判断按钮样式与展示文字
                    switch (promo.AnotherStatus)
                    {
                        case 1:
                            btnText = "即将开始";
                            $("#btnStart").attr("disabled", "true");
                            break;
                        case 2:
                            btnText = "立即报名";
                            break;
                        case 3:
                            btnText = "报名已截止";
                            btnClass = 'font16 disabled';
                            $("#btnStart").attr("disabled", "true");
                            break;
                        case 4:
                            btnText = "活动结束";
                            btnClass = 'font16 disabled';
                            $("#btnStart").attr("disabled", "true");
                            break;
                        case 5:
                            btnText = "已报满";
                            btnClass = 'font16 disabled';
                            $("#btnStart").attr("disabled", "true");
                            break;
                        case 6:
                            //$(".limitParentDiv").show();
                            $("#btnStart").attr("style", "width:140px");
                            btnText = "已达报名次数上限";//已达报名次数上限
                            btnClass = 'font16 disabled';
                            $("#btnStart").attr("disabled", "true");
                            break;
                        case 7:
                            btnText = "查看券详情";
                            break;
                        case 8:
                            btnText = "查看订单列表";
                            break;
                        case 9:
                            btnText = "查看订单详情";
                            break;
                        case 10:
                            btnText = "积分不足";
                            btnClass = 'font16 disabled';
                            $("#btnStart").attr("disabled", "true");
                            break;
                        default:
                            btnClass = 'font16 disabled';
                            $("#btnStart").hide();
                            break;

                    }
                    $("#btnStart").attr("class", btnClass);
                    $("#btnStart").html(btnText)
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                });
            }
        });
    },
    signUp: function () {
        if (!CheckLogin.isLogin()) {
            ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
                //app.gotoPage($LoginUrl);
                gsPage.gotoLogin();
            });
            return;
        }

        if (promo.IsSignUp) {//是否已报名
            if (promo.SessionType == 2) {//多场次
                //ui_ctrl.mcDialog("您所有场次均已报名，请前往我的活动查看", "确定", function () {
                //    app.gotoPage($SignUpRecord);
                //});
                //return;
            } else {
                if (!promo.IsPayMent) {
                    ui_ctrl.mcDialog("您已报名该场次，请前往我的活动查看", "确定", function () {
                        app.gotoPage($SignUpRecord);
                    });
                    return;
                }
                if (promo.IsAudit) {//需要审核
                    if (promo.AuditStatus == 1) {//待审核
                        ui_ctrl.showTip("您已报名，请耐心等待审核结果");
                        return;
                    }
                }
            }
        }

        //有会员等级限制且当前用户还不是会员
        if (promo && promo.IsNeedCardType) {
            if (!promo.IsMallCard) {
                ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { gsPage.gotoObc(); }, '取消');
                return;
            } else {
                invokeAPI($SiteDomain_UserCenter_API + 'MallCard/Get', { MallID: _mid }, {
                    successCallback: function (res) {
                        //console.log(JSON.stringify(res));
                        if (promo.IsAllCardType) {
                            //不需要判断会员卡等级
                            detail.DeductionBonusWithConfirm();
                        } else {
                            //需要判断会员卡等级
                            if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
                                detail.DeductionBonusWithConfirm();
                            } else {
                                ui_ctrl.showTip("对不起，您的会员卡等级不符合报名条件");
                                return;
                            }
                        }
                    },
                    errorCallback: function (res) {
                        ui_ctrl.showTip("对不起，获取会员卡信息失败");
                        return;
                    }
                });
            }
        } else {
            detail.DeductionBonusWithConfirm();
        }
    },

    DeductionBonus: function () {
        //是否需要扣减积分
        if (promo && (promo.IsDeductionBonus || promo.IsNeedFee)) {
            if (promo.IsDeductionBonus && (promo.Bonus < promo.DeductionBonus)) {
                //积分不够
                ui_ctrl.showTip("您的积分不足，无法报名");
                //var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=false';                 
                //app.gotoPage(signUpResult);
                return;
            } else {
                //积分足够
                if (promo.SessionType == 2) {
                    //多场次
                    if (promo.IsSessionTimeEnd) {
                        //报名结束
                        ui_ctrl.showTip("来晚了一步，所有场次报名时间已结束");
                        return;
                    } else {
                        if (promo.IsSessionSignFull) {
                            //场次已爆满
                            ui_ctrl.showTip("太火爆了，所有场次均已报满");
                            return;
                        }
                        if (promo.IsUserNotSign) {
                            //用户未报完所有场次，跳转场次选择
                            var signUpResult = $SiteDomain + $mid + '/activity/DateChoice?id=' + _id + '&writeri=' + promo.IsWriteRI;
                            app.gotoPage(signUpResult);
                        } else {
                            //用户已报完所有场次
                            ui_ctrl.showTip("所有剩余场次您均已报名参与");
                            return;
                        }
                    }
                    return;
                }

                detail.SignPost();
            }
        } else {
            if (promo.SessionType == 2) {
                //多场次
                if (promo.IsSessionTimeEnd) {
                    //报名结束
                    ui_ctrl.showTip("来晚了一步，所有场次报名时间已结束");
                    return;
                } else {
                    if (promo.IsSessionSignFull) {
                        //场次已爆满
                        ui_ctrl.showTip("太火爆了，所有场次均已报满");
                        return;
                    }
                    if (promo.IsUserNotSign) {
                        //用户未报完所有场次，跳转场次选择
                        var signUpResult = $SiteDomain + $mid + '/activity/DateChoice?id=' + _id + '&writeri=' + promo.IsWriteRI;
                        app.gotoPage(signUpResult);
                    } else {
                        //用户已报完所有场次
                        ui_ctrl.showTip("所有剩余场次您均已报名参与");
                        return;
                    }
                }
                return;
            }
            detail.SignPost();
        }
    },
    //立即报名加一层对话框
    DeductionBonusWithConfirm: function () {

        if (confirmTip && !promo.IsWriteRI && promo.SessionType != 2) {
            ui_ctrl.mcConfirm(confirmTip, '活动报名需支付', function () {
                detail.DeductionBonus();
            }, "确定支付", function () { return; }, "取消");
        } else {
            detail.DeductionBonus();
        }
    },

    SignPost: function () {
        if (promo && promo.IsWriteRI) {
            //跳转到报名信息填写页面（或展示填写报名信息的DIV）
            app.gotoPage($ActivitySignUp);
            return;
        }
        else {
            $("#btnStart").addClass("disabled").html("提交中…");
            $("#btnStart").attr("disabled", "true");
            var postData = {
                MallID: $mid,
                PromotionID: _id,
                PromotionName: $('#actTitle').html(),
                PromotionStartTime: promotionStartTime
            };
            invokeAPI($SiteDomain_Promotion_API + "Activity/SignUp", postData, {
                successCallback: function (res) {
                    if (res && res.d && res.d.SignResult) {
                            if (res.d.IsNeedFee) {
                                var parUrl = res.d.PayUrl;
                                app.gotoPage(parUrl);
                            }else{
                                var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
                                app.gotoPage(signUpResult);
                            }                     
                    } else {
                        detail.ShowFail(res, "提交失败");
                    }
                },
                errorCallback: function (res) {
                    if (res.m == 329) {
                        ui_ctrl.mcDialog("您还没有绑定手机号，无法报名此活动。是否去绑定手机号？", "确定", function () {
                            app.gotoPage($Bindmobile);
                        });
                    }
                    else if (res.m == 403) {
                        ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { gsPage.gotoObc(); }, '取消');
                    }
                    else {
                        detail.ShowFail(res);
                    }
                }
            });
        }
    },
    ShowFail: function (res, message) {
       // console.log(message);
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            //ui_ctrl.showError(errMsg(res));
            if (res.m == 505) {
                ui_ctrl.showError("所有剩余场次您均已报名参与");
            } else if (res.m == 508) {
                ui_ctrl.showError("太火爆了，所有场次均已报满");
            } else if (res.m == 520) {
                ui_ctrl.showError("来晚了一步，所有场次报名时间已结束");
            } else if (res.m == 523) {
                ui_ctrl.showError("您的积分不足，无法报名");
            } else {
                ui_ctrl.showError(res.e);
            }
        }
        $("#btnStart").addClass("disabled").html("提交失败");
        $("#btnStart").attr("disabled", "true");
    },
    ButtonBind: function () {       
        //绑定报名、详细
        $(document).tapDelegate("#btnStart", function () {          
            switch ($("#btnStart").html()) {
                case "立即报名":
                    if (promo.IsSatisfyDiscount) {
                        detail.signUp();
                    } else {
                        ui_ctrl.showError(promo.DiscountDesc);
                    }
                    break;
                case "查看券详情":
                    app.gotoPage($SiteDomain_MyCoupon_WebSite + '/MyCoupon/Details?couponID= ' + promo.CouponID);
                    break;
                case "查看券包":
                    app.gotoPage($SiteDomain_MyCoupon_WebSite);
                    break;
                case "查看订单详情":
                    app.gotoPage($SiteDomain + $mid + '/activity/SignUpDetail?id=' + _id + '&oid=' + promo.OrderID + '&sessionID=' + promo.SessionID);
                    break;
                case "查看订单列表":
                    app.gotoPage($SignUpRecord);
                    break;
            }
        });
    }
}