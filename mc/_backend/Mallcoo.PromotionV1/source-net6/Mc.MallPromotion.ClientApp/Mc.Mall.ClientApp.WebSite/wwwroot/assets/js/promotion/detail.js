/// <reference path="http://res-t.mallcoo.net/mobile/js/app/1.0.0/app.js?v=1.1" />

var _id = '', $st_rid = '', proName = '', $st_title = '', giftPackageID='',_pid='';
_id = $st_rid = $("#hidpid").val();
_pid = $("#hidstrpid").val();
giftPackageID = util.getQueryString('giftPackageID');
$st_isLazy = true;//是否延迟调用埋点方法

var detail = {
    ///提交判断
    processing:false,

    get: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _pid,
            UserToken: decodeURIComponent($token)
        };
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    //分享
                    PAShare(res.d);
                    //判断分享按钮是否展示
                    if (res.d.NotShowInList) {
                        $("#btnShare").hide();
                    }
                    //去掉_type，不然有可能会导致页面打开有问题
                    var regUrl = new RegExp("(\\?|\\&)_type=\\d{1}", "gi");
                    var pathName = window.location.pathname;
                    $mcShare.URL = window.location.href.replace(regUrl, "").replace(pathName + "&",pathName + "?");
                    initHeaderRightAppShareHeader();

                    proName = $st_title = res.d.Name;
                    statistics.doTrackPv();//埋点方法
                    //IOS 修改微信title无效方案 
                    var $body = $('body');
                    document.title = proName;
                    var $iframe = $("<iframe style='display:none;' src='" + $SiteDomain_Res + "img/noimage1.png'></iframe>");
                    $iframe.on('load', function () {
                        setTimeout(function () {
                            $iframe.off('load').remove();
                        }, 0);
                    }).appendTo($body);
                    $('#proCateTitle').html(proName);
                    $('#promTitle').html(proName);//标题
                    $('#subTitle').html(res.d.SubTitle);//副标题
                    $("#CouponSysType").val(res.d.CouponSysType);
                    $("#touPhoto").attr("src", util.formatImgUrl(res.d.Photo, 710, 340, 0, 100, "jpg")); //头图

                    //领取条件 start
                    //领取条件说明
                    var conditionDesc = "";
                    //开启了领取条件
                    if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
                        //绑定手机号
                        if (res.d.IsBindMobile) {
                            $('#ConditionInfo').show();
                            conditionDesc = "领取时需提供手机号"
                        }
                        //付费会员
                        if (res.d.IsIncludeVipCard) {
                            conditionDesc += "限" + res.d.VipCardName;
                        }
                        //会员等级
                        if (res.d.IsNeedCardType && !util.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
                            $('#ConditionInfo').show();
                            if (conditionDesc.length > 0) {
                                conditionDesc += ",";
                            }
                            if (res.d.IsIncludeVipCard) {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += "且为会员可领取";
                                }
                                else {
                                    conditionDesc += "且类型为:" + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + "可领取"; //报名要求
                                }
                            } else {
                                if (res.d.IsAllCardType) {
                                    conditionDesc += "限会员领取";
                                }
                                else {
                                    conditionDesc += "限" + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + "领取"; //报名要求
                                }
                            }
                        }
                    }
                    $('#span_Condition').html(conditionDesc);
                    //领取条件 end

                    $("#hdstatus").val(res.d.Status);
                    //图片地址临时处理成https
                    if (window.location.protocol == "https:") {
                        res.d.Article = res.d.Article.replace("http://i1.mallcoo.cn", "https://i1.mallcoo.cn");
                    }
                    $('#thelistMsg').html(res.d.Article);
                    //优惠时间
                    var time = util.dateFormat(res.d.StartTime, 'yyyy.MM.dd') + '-' + util.dateFormat(res.d.EndTime, 'yyyy.MM.dd');
                    $('#promTime').html(time);

                    var reg = new RegExp("\r\n", "g");
                    var reg1 = new RegExp("\n", "g");
                    var reg2 = new RegExp(" ", "g");
                    $('#promPact').html(res.d.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />"));

                    detail.couponList();//券列表页面
                }
            },
            errorCallback: function (res) {
                if (res.m == 501) {
                    lib.mcDialog("<span style='color:#2c2c2c;'>该优惠不存在</span>", "确定", function () {
                        //app.gotoPage($SiteDomain + $mid)
                        app.gotoPage($HomeUrl)
                    });
                }
            }
        });
    },
    couponList: function () {//券列表页面
        var postData = {
            MallID: $mid,
            PromotionID: _id
        };
        var url = $SiteDomain_Promotion_API + "Promotion/GetNoLoginDiscountList";
        if (!util.isNullOrEmpty($token)) {
            url = $SiteDomain_Promotion_API + "Promotion/GetDiscountList";
        }

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.length > 0) {
                    var couponSysType = res.d[0].CouponSysType;

                    var str = '';
                    var isAdd = '', isAddName = '', isAll = '';
                    var lt = res.d;
                    for (i = 0; i < lt.length; i++) {
                        var imgClass = '', strClass = 'event_bar', strTest = '', btnText = '<button class="getarchbtn font14" data-status="2" data-id="' + lt[i].ID + '" data-name="' + lt[i].Name + '" >立即领取</button>';
                        var btnAllText = "";
                        if (couponSysType == 2) {
                            imgClass = '<div class="event_icon icobg' + lt[i].Type + '"><div class="cv"><div class="event_box"><em class="type">' + detail.GetCouponTypeName2(lt[i].Type) + '</em><i class="Sicon-arch"></i></div></div></div>'
                        }
                        else {
                            imgClass = '<div class="event_icon icobg' + lt[i].Type + '"><div class="cv"><div class="event_box"><em class="type">' + detail.GetCouponTypeName(lt[i].Type) + '</em><i class="Sicon-arch"></i></div></div></div>'
                        }
                      

                        var btnClass = 'acct-btn font16 btn-start'

                        if ($("#hdstatus").val() == "3")//优惠已过期
                        {
                            btnText = "";
                            btnAllText = "优惠过期";
                            btnClass = 'acct-btn font16 btn-over';
                        } else if ($("#hdstatus").val() == "2")//优惠即将开始
                        {
                            btnText = "";
                            btnAllText = "优惠未开始";
                            btnClass = 'acct-btn font16 btn-over';
                        }
                        else {
                            if (lt[i].Status == -1) {//-1:已过期；

                             /*   if (util.isNullOrEmpty(isAdd)) {
                                    isAdd = lt[i].ID;
                                } else {
                                    isAdd = isAdd + ',' + lt[i].ID;
                                }
                                if (util.isNullOrEmpty(isAddName)) {
                                    isAddName = lt[i].Name;
                                } else {
                                    isAddName = isAddName + ',' + lt[i].Name;
                                }*/
                                strClass = 'event_bar disabled';
                                btnText = '<button class="getarchbtn font14"  data-status="-1">已过期</button>';
                            }
                            else if (lt[i].Status == 0) {//0:已领光

                              /*  if (util.isNullOrEmpty(isAdd)) {
                                    isAdd = lt[i].ID;
                                } else {
                                    isAdd = isAdd + ',' + lt[i].ID;
                                }
                                if (util.isNullOrEmpty(isAddName)) {
                                    isAddName = lt[i].Name;
                                } else {
                                    isAddName = isAddName + ',' + lt[i].Name;
                                }*/
                                strClass = 'event_bar disabled';
                                btnText = '<button class="getarchbtn font14"  data-status="0">已领光</button>';
                            }
                            else if (lt[i].Status == 1) {//1:已达到每人领取上限
                                btnText = '<button class="getarchbtn colorgreen font14" data-status="1" data-vcode="'+lt[i].VCode+'" data-cviid="' + lt[i].CID + '" data-count="' + lt[i].UserGetCount + '" data-id="' + lt[i].ID + '" data-name="' + lt[i].Name + '">查看</button>';
                            }
                            else if (lt[i].Status == 2) {//2:未领取
                                isAll = "true";
                                if (util.isNullOrEmpty(isAdd)) {
                                    isAdd = lt[i].ID;
                                } else {
                                    isAdd = isAdd + ',' + lt[i].ID;
                                }
                                if (util.isNullOrEmpty(isAddName)) {
                                    isAddName = lt[i].Name;
                                } else {
                                    isAddName = isAddName + ',' + lt[i].Name;
                                }
                            }
                            else if (lt[i].Status == 3) {//3:未领完
                                strTest = '<p class="num2">已领' + lt[i].UserGetCount + '张</p>';
                                isAll = "true";
                                if (util.isNullOrEmpty(isAdd)) {
                                    isAdd = lt[i].ID;
                                } else {
                                    isAdd = isAdd + ',' + lt[i].ID;
                                }
                                if (util.isNullOrEmpty(isAddName)) {
                                    isAddName = lt[i].Name;
                                } else {
                                    isAddName = isAddName + ',' + lt[i].Name;
                                }
                            }
                            else if (lt[i].Status == 4) {//4:已达到每日领取上限
                                strClass = 'event_bar disabled';
                                btnText = '<button class="getarchbtn colorgray font14"  data-status="4">今日领完</button>';
                            }
                            else if (lt[i].Status == 5) {//5:已达到每人每日领取上限
                                strClass = 'event_bar disabled';
                                btnText = '<button class="getarchbtn colorgray font14" disabled data-status="5">今日已达领取上限</button>';
                            }
                        }
                        str += '<div class="' + strClass + '">' + imgClass +
                            '<div class="event_line"><div class="border-dashed"></div></div>' +
                            '<div class="inner"><span class="event_title font16" >' + lt[i].Name +
                            '</span><span class="event_time wordspill font14">' + (lt[i].SubTitle == null ? "" : lt[i].SubTitle) +
                            '</span><span class="event_time wordspill">有效期: ' + lt[i].TimeBeginAEnd +

                            '</span></div>' +
                            '<div class="getcon">' + strTest + '' + btnText + '</div>' +
                            '</div>';
                    }

                    $("#btnleadAll").attr("class", btnClass);
                    $('#thelistCoupon').html(str);
                    if ($("#hdstatus").val() == "3" || $("#hdstatus").val() == "2")//优惠已过期|即将开始
                    {
                        $("#btnleadAll").html(btnAllText);
                        $("#btnleadAll").show();
                    } else {
                        if (lt.length > 0 && !util.isNullOrEmpty(isAdd) && !util.isNullOrEmpty(isAll)) {
                            $("#btnleadAll").attr("data-id", isAdd);
                            $("#btnleadAll").attr("data-name", isAddName);
                            $("#btnleadAll").show();
                        } else {
                            $("#btnleadAll").hide();
                        }
                    }
                }
            }
        });
    },
    //获取券类型简称
    GetCouponTypeName: function (couponType) {
        switch (couponType) {
            case 1:
                return "代";
            case 2:
                return "折";
            case 3:
                return "兑";
            case 4:
                return "惠";
            case 5:
                return "停";
            case 6:
                return "团";
        }
    },
  

    //获取集团券类型简称
    GetCouponTypeName2: function (couponType) {
        switch (couponType) {
            case 1:
                return "代";
            case 2:
                return "折";
            case 3:
                return "礼";
            case 4:
                return "停";
            case 5:
                return "通";
            
        }
    },

    //查看领取记录
    goPrizeList: function () {
        app.gotoPage($SiteDomain + $mid + '/Promotion/PrizeList ');
    },

    goCouponIndex: function () {

        var config = $("#CouponSysType").val();
        if (config == 2) {
            app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponList ');
        }
        if (config == 1) {
            app.gotoPage($SiteDomain_MyCoupon_WebSite);
            //app.gotoPage($HomeUrl + "/Coupon/Index");
        }
        if (config <= 0) {
            ui_ctrl.showTip("读取配置信息出错！");
            return;
        }



     
    },
    CloseDiv: function (obj) {
        $(".ZebraDialog").hide();
        $("#mcDialog").hide();
        $(".ZebraDialogOverlay").hide();
    },
    ShowFail: function (res, message) {
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            ui_ctrl.showError(errMsg(res));
        }
    },
    lead: function (id, name, type) {//领券 type(1:单券领取;2:多券领取; )
        if (!CheckLogin.isLogin()) {
            ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
                //location.href = $LoginUrl;
                gsPage.gotoLogin();
            })
        } else {

            if (detail.processing) {
                ui_ctrl.mcDialog("当前正在提交订单，请勿重复操作");
                return false;
            }
            var postData = {
                MallID: $mid,
                PromotionID: _id,
                RefIDList: id,
                PromotionName: name,
                GiftPackageID: giftPackageID
            };

            detail.processing = true;

            invokeAPI($SiteDomain_Promotion_API + "Promotion/ReceiveCoupon", postData, {
                successCallback: function (res) {

                    detail.processing = false;
                    if (res != null && res.m==1) {

                        var postData_actEvent = {
                            currPn: 'act_promotion::get',//优惠：act_promotion::get   活动：act_activity::get
                            prevPn: '',
                            mid: $mid,
                            //mobile,
                            _r:_id,
                            _rt:name
                            };
                        statistics.doActEvent(postData_actEvent);


                        detail.couponList(); //刷新列表
                        if ($IsFromMp && type == 1 && res.d.WXCardID != undefined && res.d.WXCardID != "" && res.d.WXCardID != null) {
                            var openid = util.getCookie($OpenIDCookieName);
                            mp.addWxCard($WxCardSignatureAPI, $mid, res.d.WXCardID, res.d.VCode.toString(), openid);
                        } else {

                            //单张券领取成功
                            if (type == 1) {
                                debugger;
                                //ui_ctrl.mcDialog("<span style='color:#333;border-bottom:1px solid #f4f4f4;'>领取成功</span>", "确定");
                                //ui_ctrl.mcDialog("<button type='button' data-dismiss='modal' onclick='detail.CloseDiv(this)' aria-hidden='true' style='position: absolute;top: 5px;right: 10px;font-size: 14px;background: transparent;color: gray;'>X</button><span style='color:#333;border-bottom:1px solid #f4f4f4;'>领取成功</span>", "查看券包", function () { detail.goCouponIndex(); });
                                ui_ctrl.mcDialog("<button type='button' data-dismiss='modal' onclick='detail.CloseDiv(this)' aria-hidden='true' style='position: absolute;top: 5px;right: 10px;font-size: 14px;background: transparent;color: gray;'>X</button><img src='https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png' style='width:66px;margin-bottom:15px;' /><br/><span style='color:#45BB44;'>领取成功</span><br/><span style='color:#989A9C;font-size: 13px;'>可点击下方按钮查看发放结果</span>", "查看领取记录", function () { detail.goPrizeList(); });
                            } else {    //全部券领取成功
                                //ui_ctrl.mcAlert("<div class='taC' style='color:#bdbdbd;'>您已全部领取成功！</div>", '领取成功', function () {
                                //}, '确定');

                                //ui_ctrl.mcConfirm("<div class='taC' style='color:#bdbdbd;'>您已全部领取成功！</div>", '领取成功',
                                //    function () { detail.goCouponIndex(); }
                                //, "查看券包", null, "确定");
                                ui_ctrl.mcDialog("<button type='button' data-dismiss='modal' onclick='detail.CloseDiv(this)' aria-hidden='true' style='position: absolute;top: 5px;right: 10px;font-size: 14px;background: transparent;color: gray;'>X</button><img src='https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png' style='width:66px;margin-bottom:15px;' /><br/><span style='color:#45BB44;'>您已全部领取成功</span><br/><span style='color:#989A9C;font-size: 13px;'>可点击下方按钮查看发放结果</span>", "查看领取记录", function () { detail.goPrizeList(); });
                            }
                        }
                    } else //部分失败
                    {
                        //部分券领取成功部分券领取失败
                        if (type == 2 && res.d.IsPartSuccess != undefined && res.d.IsPartSuccess != null && res.d.IsPartSuccess) {
                            //ui_ctrl.mcAlert("<div class='taC' style='color:#bdbdbd;'>" + res.d.ErrName + "</div>", '领取结果', function () {
                            //    detail.couponList(); //刷新列表
                            //}, '确定');
                            ui_ctrl.mcConfirm("<div class='taC' style='color:#bdbdbd;'>" + res.d.ErrName + "</div>", '领取结果',
                                function () { detail.goPrizeList(); }, "查看领取记录",
                                function () { detail.couponList(); }, "确定");
                        } else {//全部失败
                            //ui_ctrl.mcAlert("<div class='taC'style='color:red;'>" + res.d.ErrName + "</div>", '领取失败', function () {
                            //    detail.couponList(); //刷新列表
                            //}, '确定');

                            ui_ctrl.mcConfirm("<button type='button' data-dismiss='modal' onclick='detail.CloseDiv(this)' aria-hidden='true' style='position: absolute;top: 5px;right: 10px;font-size: 14px;background: transparent;color: gray;'>X</button><div class='taC' style='color:#bdbdbd;'>" + res.d.ErrName + "</div>", '领取失败',
                                function () { detail.goPrizeList(); }, "查看领取记录",
                                null, "取消");
                        }

                    }
                },
                errorCallback: function (res) {
                    detail.processing = false;
                    if (res.m == 329) {
                        ui_ctrl.mcDialog("您还没有绑定手机号，无法报名领取此优惠券。是否去绑定手机号？", "确定", function () {
                            app.gotoPage($Bindmobile);
                        });
                    }
                    else if (res.m == 403) {
                        ui_ctrl.mcDialog('您还不是会员，无法领取。是否先开通会员卡？', '确定', function () { gsPage.gotoObc(); }, '取消');
                    }
                    else if (res.m == 533 || res.m == 538)
                    {
                        ui_ctrl.showError(res.e);
                    }
                    else if (res.m == 507) {
                        ui_ctrl.mcDialog('<p style="text-align:center;">以下等级卡可领取</p><br/><p style="text-align:center;">'+res.e+'</p>', '知道了');
                    }
                    else if (res.m == 541 || res.m == 543) {
                        ui_ctrl.showError(res.e);
                    }
                    else {
                        detail.ShowFail(res);
                    }
                }
            });
        }
    }
}
//领券或查看
$('#thelistCoupon').bind('click', function (e) {
    var $tar = $(e.target), $item = $tar.closest('button');
    if ($item.data("status") == 2) //领取
    {
        detail.lead($item.data("id"), $item.data("name"), 1);
    } else if ($item.data("status") == 1) //查看
    {

        var config = $("#CouponSysType").val();
        if (config == 2) {

            app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponList ');

            //if ($item.data("count") > 1) //多张
            //{
            //   // app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponDetail?code= ' + promo.Vcode);
            //    app.gotoPage($SiteMyCoupon + $mid + '/ThirdCoupon/CouponList ');

            //    return;
            //} else//单张
            //{
            //    var url = $SiteDomain_MyCoupon_WebSite + "/MyCoupon/Details?couponID=" + $item.data("cviid");
            //    //app.gotoPage($SiteDomain + $mid + '/coupon/details?couponID=' + $item.data("cviid"));
            //    app.gotoPage(url);
            //    return;
            //}


        } else {

            if ($item.data("count") > 1) //多张
            {
                //app.gotoPage($SiteDomain + $mid + '/coupon/index');
                app.gotoPage($SiteDomain_MyCoupon_WebSite);
                return;
            } else//单张
            {
                var url = $SiteDomain_MyCoupon_WebSite + "/MyCoupon/Details?couponID=" + $item.data("cviid");
                //app.gotoPage($SiteDomain + $mid + '/coupon/details?couponID=' + $item.data("cviid"));
                app.gotoPage(url);
                return;
            }

        }

      
    }
});

//全部领取
$('#btnleadAll').bind('click', function (e) {
    switch ($("#hdstatus").val()) {
        case "1":
            var $tar = $(e.target), $item = $tar.closest('button');
            detail.lead($item.data("id"), $item.data("name"), 2);
            break;
        case "2":
            //ui_ctrl.mcAlert("<div class='taC'>领取失败，优惠还未开始</div>", '领券', function () {
            //}, '确定');
            break;
        case "3":
            //ui_ctrl.mcAlert("<div class='taC'>领取失败，优惠已经结束</div>", '领券', function () {
            //}, '确定');
            break;
        default:
            ui_ctrl.mcAlert("<div class='taC'>领取失败</div>", '领券', function () {
            }, '确定');
            break;
    }
})
