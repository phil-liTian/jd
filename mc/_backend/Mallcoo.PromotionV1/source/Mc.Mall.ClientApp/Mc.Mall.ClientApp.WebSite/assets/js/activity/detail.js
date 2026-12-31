var promotionStartTime;

var promo = null;
var _id = '', $st_rid = '', actName = '', $st_title = '';
_id = $st_rid = util.getQueryString('id');
$ActivitySignUp = $SiteDomain + $mid + '/activity/signup?id=' + _id;
$st_isLazy = true;//是否延迟调用埋点方法

var weixin_timeout;

var detail = {
    get: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            UserToken: decodeURIComponent($token)
        };
        console.log(decodeURIComponent($token));
        invokeAPI($SiteDomain_Promotion_API + "Promotion/Get", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    //带参二维码跳转
                    if (res.d.Version == 2) {
                        location.href = $SiteDomain + $mid + "/Activity/detailV2?id=" + _id;
                        return;
                    }

                    //分享
                    PAShare(res.d);

                    promo = res.d;
                    actName = $st_title = res.d.Name;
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

                    $("#CouponSysType").val(res.d.CouponSysType);
                    $("#vcode").val(res.d.Vcode);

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
                    var time = time = util.dateFormat(res.d.StartTime, 'yyyy.MM.dd HH:mm:ss') + '-' + util.dateFormat(res.d.EndTime, 'yyyy.MM.dd HH:mm:ss');
                    $('#actTime').html(time);

                    //活动名额
                    if (res.d.IsNeedSignUp) {
                        $("#ppeopleNum").show();
                        if (res.d.IsAudit) {
                            $('#actNumber').html("限" + res.d.TotalCountLimit + "个");
                        } else {
                            if (res.d.TotalCountLimit) {
                                $('#actNumber').html("剩余" + (res.d.TotalCountLimit - res.d.SignCount) + "个");
                            }
                            else {
                                $('#actNumber').html("已报" + res.d.SignCount + "人");//参加人数
                            }
                        }
                    }

                    //活动规则
                    var reg = new RegExp("\r\n", "g");
                    var reg1 = new RegExp("\n", "g");
                    var reg2 = new RegExp(" ", "g");
                    $('#actPact').html(res.d.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />"));

                    //是否展示报名说明（需要报名且“审核要求”、“积分扣减”、“报名条件（分为会员卡等级和手机号）”至少有一个在展示）
                    if (res.d.IsNeedSignUp && (res.d.IsNeedCardType || res.d.IsBindMobile || res.d.IsDeductionBonus || res.d.IsAudit)) {
                        $("#div_signUpInfo").show();

                        //报名条件 start
                        var conditionDesc = "";
                        //绑定手机号
                        if (res.d.IsBindMobile) {
                            $('#p_ConditionInfo').show();
                            conditionDesc = "报名时需提供手机号"
                        }
                        //会员等级
                        if (res.d.IsNeedCardType) {
                            $('#p_ConditionInfo').show();
                            if (conditionDesc.length > 0) {
                                conditionDesc += "，";
                            }
                            if (res.d.IsAllCardType) {
                                conditionDesc += "限会员参与";
                            }
                            else {
                                conditionDesc += "限" + res.d.MallCardTypeName.substring(0, res.d.MallCardTypeName.length - 1) + "会员参与。";//报名要求
                            }
                        }
                        $('#span_Condition').html(conditionDesc);
                        //报名条件 end

                        //积分扣减
                        if (res.d.IsDeductionBonus) {
                            $("#p_DeductionBonusInfo").show();
                            $("#span_DeductionBonus").html(res.d.DeductionBonus);
                        }
                        //审核要求
                        if (res.d.IsAudit) {
                            $("#p_AuditInfo").show();
                            //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                            $("#span_DeductionBonus2").show();
                        }
                    }

                    //报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
                    var btnText = '报名', btnClass = 'acct-btn font16 btn-start';
                    if (res.d.Status == 3) {
                        btnText = '活动结束';
                        btnClass = 'acct-btn font16 btn-over';
                        $("#btnStart").show();
                    } else {
                        if (res.d.IsNeedSignUp) {
                            $("#btnStart").show();
                            if (res.d.IsSignUp) {//是否已报名
                                if (!res.d.AuditStatus || res.d.AuditStatus == 2) //是否需要审核（没有审核流程状态或状态2：审核通过）
                                {
                                    btnText = '查看入场券';
                                    btnClass = 'acct-btn font16 btn-check';
                                }
                                else if (res.d.AuditStatus == 1) { //待审核
                                    btnText = '待审核';
                                    btnClass = 'acct-btn font16 btn-over';
                                }
                                else if (res.d.AuditStatus == 3) { //审核不通过
                                    btnText = '报名失败';
                                    btnClass = 'acct-btn font16 btn-over';
                                }
                            }
                            else {//未报名，即将开始，报名结束
                                if (res.d.IsFulled) {//报名是否已经报满(True：已满；False：未满)
                                    btnText = '亲，已满额啦';
                                    btnClass = 'acct-btn font16 btn-over';
                                } else {
                                    var startTime = new Date(res.d.SignStartTime.replace("-", "/").replace("-", "/"));
                                    var endTime = new Date(res.d.SignEndTime.replace("-", "/").replace("-", "/"));
                                    var nowTime = new Date();
                                    if (startTime > nowTime)//如果开始时间大于当前时间，即将开始
                                    {
                                        btnText = '报名即将开始';
                                        btnClass = 'acct-btn font16 btn-over';
                                    }
                                    else if (startTime <= nowTime && endTime >= nowTime) {//如果开始时间小于等于当前时间并且结束时间大于等于当前时间，报名
                                        btnText = '报名';
                                        btnClass = 'acct-btn font16 btn-start';
                                    }
                                    else if (endTime < nowTime) {//如果结束时间小于当前时间，活动结束
                                        btnText = '活动报名结束';
                                        btnClass = 'acct-btn font16 btn-over';
                                    }
                                }
                            }
                        } else {
                            $("#btnStart").hide();
                        }
                    }

                    $("#btnStart").attr("class", btnClass);
                    $("#btnStart").html(btnText);
                }
            },
            errorCallback: function (res) {
                if (res.m == 501) {
                    lib.mcDialog("<span style='color:#2c2c2c;'>该活动不存在</span>", "确定", function () {
                        app.gotoPage($SiteDomain + $mid);
                    });
                }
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

        //有会员等级限制且当前用户还不是会员
        if (promo && promo.IsNeedCardType) {
            if (!promo.IsMallCard) {
                ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { gsPage.gotoObc(); }, '取消');
                return;
            }
            else {
                invokeAPI($SiteDomain_UserCenter_API + 'MallCard/Get', { MallID: _mid }, {
                    successCallback: function (res) {
                        //console.log(res);
                        if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
                            //需要扣减积分
                            if (promo && promo.IsDeductionBonus) {
                                //积分不够
                                if (promo.Bonus < promo.DeductionBonus) {
                                    ui_ctrl.showTip("您的积分不足，无法报名（若您积分足够，请刷新此页面再做尝试）");
                                    return;
                                }
                                else { //积分足够
                                    ui_ctrl.mcDialog('报名需要扣减<span style="color:red;">' + promo.DeductionBonus + '</span>积分，确认要报名吗？', '确定',
                                        function () {
                                            detail.SignPost();
                                        },
                                        '取消',
                                        function () { return; });
                                }
                            }
                            else {
                                detail.SignPost();
                            }
                        } else {
                            ui_ctrl.showTip("对不起，您的会员卡等级不符合报名条件");
                            return;
                        }
                    },
                    errorCallback: function (res) {
                        ui_ctrl.showTip("对不起，获取会员卡信息失败");
                        return;
                    }
                });
            }
        } else {
            //需要扣减积分
            if (promo && promo.IsDeductionBonus) {
                //积分不够
                if (promo.Bonus < promo.DeductionBonus) {
                    ui_ctrl.showTip("您的积分不足，无法报名（若您积分足够，请刷新此页面再做尝试）");
                    return;
                }
                else { //积分足够
                    ui_ctrl.mcDialog('报名需要扣减<span style="color:red;">' + promo.DeductionBonus + '</span>积分，确认要报名吗？', '确定',
                        function () {
                            detail.SignPost();
                        },
                        '取消',
                        function () { return; });
                }
            }
            else {
                detail.SignPost();
            }
        }
    },
    SignPost: function () {
        if (promo && promo.IsWriteRI) {
            //跳转到报名信息填写页面（或展示填写报名信息的DIV）
            app.gotoPage($ActivitySignUp);
            return;
        }
        else {
            $("#btnStart").attr("class", "acct-btn font16 btn-over");
            $("#btnStart").html("提交中…");
            var postData = {
                MallID: $mid,
                PromotionID: _id,
                PromotionName: $('#actTitle').html(),
                PromotionStartTime: promotionStartTime
            };
            invokeAPI($SiteDomain_Promotion_API + "Promotion/SignUp", postData, {
                successCallback: function (res) {
                    if (res && res.d) {
                        if (promo && promo.IsAudit) {
                            if (promo.IsDeductionBonus) {
                                lib.mcAlert("<span style='font-size:12px;color:gray'>若未通过审核，则返回所扣减的积分</span>", "报名申请已提交，请等待审核", function () { detail.get(); });
                            }
                            else {
                                lib.mcAlert("报名申请已提交，请等待审核", "", function () { detail.get(); });
                            }
                        }
                        else {
                            lib.mcDialog("恭喜报名成功", "确定", function () {

                                var postData_actEvent = {
                                    currPn: 'act_activity::get',//优惠：act_promotion::get   活动：act_activity::get
                                    prevPn: '',
                                    mid: $mid,
                                  //  mobile,
                                    _r: _id,//活动id
                                    _rt: $('#actTitle').html()//活动名称
                                    };
                                statistics.doActEvent(postData_actEvent);


                                detail.get(); //刷新
                            });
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
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            ui_ctrl.showError(errMsg(res));
        }
        $("#btnStart").attr("class", "acct-btn font16 btn-over");
        $("#btnStart").html("提交失败");
    },
    ButtonBind: function () {
        //绑定报名、详细
        $(document).tapDelegate("#btnStart", function () {
            switch ($("#btnStart").html()) {
                case "报名":
                    detail.signUp();
                    break;
                case "查看入场券":
                    //兼容没有券的老的活动数据
                    if (promo && promo.CouponID > 0) {
                        var config = $("#CouponSysType").val();
                        if (config ==2)
                        {
                            //  Vcode
                            app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponDetail?code= '+promo.Vcode);
                           // app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponList ');
                        }
                        if (config == 1)
                        {
                            app.gotoPage($SiteDomain + $mid + '/Coupon/Details?couponID=' + promo.CouponID);
                        }
                        if (config <= 0)
                        {
                            ui_ctrl.showTip("读取配置信息出错！");
                            return;
                        }
                    }
                    else {
                        app.gotoPage($SiteDomain_UserCenter_WebSite + $mid + '/center');
                    }
                    break;
            }

            //if (util.isNullOrEmpty($token)) {
            //    ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            //        app.gotoPage($LoginUrl);
            //    })
            //} else {
            //    if ($("#btnStart").html() == "报名") {
            //        detail.signUp();
            //    } else if ($("#btnStart").html() == "查看入场券") {
            //        //兼容没有券的老的活动数据
            //        if (promo && promo.CouponID > 0) {
            //            app.gotoPage($SiteDomain + $mid + '/Coupon/Details?couponID=' + promo.CouponID);
            //        }
            //        else {
            //            app.gotoPage($SiteDomain_UserCenter_WebSite + $mid + '/center');
            //        }
            //    }
            //}
        });
    }
}