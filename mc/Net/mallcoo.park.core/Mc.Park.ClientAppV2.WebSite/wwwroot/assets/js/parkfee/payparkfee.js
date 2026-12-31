var couponList = []; //全局券对象
var couponCode = -1; //数组index
var isUseBonus = false; //是否使用积分
var isVerifyWaitPay = true; // 是否检测待支付订单
var isAccessPC = false; //是否接入支付中心
var chooseBonus = 0;//选择积分抵扣
var plate = util.getQueryString("plate") || '';
var barcode = util.getQueryString("barcode") || '';
var canPayAgain = true;

var parkfee = {
    init: function (res, coupon, paytypes) {
        // 登录按钮的显示
        //if ($IsLogin && uid != 0) {
        if (uid != 0) {
            $(".login-bar").hide();
        }
        else {
            //没登录不显示会员权益
            $("#pointpop").hide();
            $(".coupsdiscount").hide();
            $(".morecoups").hide();
        }

        // 初始化基本数据
        parkfee.initdata(res, function () {
            if (isVerifyWaitPay && (res.d.WaitPayOrderId != 0)) {
                ui_ctrl.mcDialog("您有待支付的订单", "取消", function () {
                    isVerifyWaitPay = false;
                }
                , "去支付", function () {
                    app.gotoPage(CreateWholeUrl("/ParkFee/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid));
                });
            }

            if ($('.sticky-topFixed').length == 0) {
                var elm = $('.sticky-top'); //原型
                $('body').append(elm.clone().addClass('sticky-topFixed')); //复制原型
                elmFixed = $('.sticky-topFixed');

                function stickyTopFun() { if ($(window).scrollTop() >= elm.offset().top) { elmFixed.show(); } else { elmFixed.hide(); } };

                $(window).resize(function () { stickyTopFun(); }); //屏幕旋转
                $(window).scroll(function () { stickyTopFun(); }); //屏幕拖动
            }
        });

        // 初始化券
        if (parseFloat(res.d.NeedPayAmount / 100.0) > 0) {
            parkfee.initCoupon(coupon);
            parkfee.feedetails();
        }

        // 初始化支付类型
        parkfee.initPayTypes(paytypes);
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            $("#plate").text(res.d.PlateNo);
            if (res.d.PlateNo == '') {
                $('#plate').parent().find('strong').text('小票号');
                $("#plate").text(res.d.Barcode);
            }
            $("#entrytime").text(res.d.EntryTime);
            $("#parkingminutes").text(revert(res.d.ParkingMinutes));
            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0);
            if (parkingFee == 0) {
                couponCode = -1;
                chooseBonus = 0;

                GaPageInit("Zero order", "零元订单");//ga插码
            }
            else {
                GaPageInit("Payment orders", "缴费订单");//ga插码
            }

            isAccessPC = res.d.IsAccessPC; // 是否接入支付中心
            if ((!$IsSpMall || !isAccessPC) && needPayAmount > 0) {
                $("#Pay").show();
            }
            else {
                $("#Pay").hide();
            }
            if (paidAmount > 0) {
                $("#paidamount").text(paidAmount + "元");
                $(".paidamountdiv").show();
            }
            $("#parkingfee").text(parkingTotalFee > 0 ? parkingTotalFee : 0);
            $("#needPay").text(needPayAmount > 0 ? needPayAmount : 0);
            $(".login-bar").find('p').text(res.d.RigsterGuide);

            // 会员权益
            if (res.d.MemberRights != "无") {
                $('.viprights span:eq(0)').html("-" + (res.d.MemberRightAmount == 0 ? revert(res.d.MemberRightTime) : parseFloat((res.d.MemberRightAmount / 100.0)).toFixed(2) + "元"));
                $('.viprights p').html(res.d.MemberRights).show();
                $(".viprights").show();
            }
            else {
                $(".viprights").hide();
            }
            // 第三方优惠
            if (res.d.ThirdPrivileges != "无") {
                $('.otherOffers .itemtouch span').html("-" + (res.d.ThirdPrivilegesAmount == 0 ? revert(res.d.ThirdPrivilegesTime): parseFloat((res.d.ThirdPrivilegesAmount / 100.0)).toFixed(2) + "元"));
                $('.otherOffers .itemtouch h3').html(res.d.ThirdPrivilegeDescribe);
                $('.otherOffers p').html(res.d.ThirdPrivileges);
                $(".otherOffers").show();
            }
            else {
                $(".otherOffers").hide();
            }
            //初始化积分展示
            if (res.d.IsSupportBonus) {
                if (res.d.BonusMsg == "无积分可用" || res.d.BonusMsg == "您本日可用积分抵扣的次数不足" || res.d.BonusMsg == "当前积分暂不可抵扣车费" || res.d.BonusMsg == "0元无需使用积分") {
                    chooseBonus = 0;
                    $("#pointpop p").show();
                    $("#pointpop p").text(res.d.BonusMsg);
                    $("#pointpop .info-checker").hide();
                } else {
                    if (chooseBonus <= 0)
                        $("#pointpop p").hide();
                    $("#pointpop .info-checker").show();

                    var bonus = res.d.Bonus;
                    var until = "元";
                    $(".pointpop .inner").html("");
                    $(".pointpop .inner").append('<div class="bar">不使用积分<div class="fr radiobar"><span class="cur"><em></em><cite data-value="0"></cite></span></div></div>');
                    //0：积分抵扣金额  1：积分抵扣时长
                    if (res.d.DeductionType == 0) {
                        $.each(res.d.DicBonusConvertTime, function (k, v) {
                            $(".pointpop .inner").append('<div class="bar"><span class="flag">抵</span>抵扣<em>' + parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + until + '</em><div class="fr radiobar"><cite data-value="' + k + '" class="fc_default">' + k + '积分</cite><span></span></div></div>');
                            if (bonus != 0) {
                                $("#pointpop p").text(res.d.BonusMsg);
                                $('#pointpop label').html("-" + parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixed(2) + until);
                                $(".pointpop .inner div").each(function (i, e) {
                                    $(e).find(".radiobar span").removeClass("cur");
                                    if ($(e).find("cite").attr("data-value") == k) {
                                        $(e).find(".radiobar span").addClass("cur");
                                    }
                                });
                            }
                        });
                    }
                    if (res.d.DeductionType == 1) {
                        if (res.d.NewBonusConvertTimeUnit == 0) {
                            $.each(res.d.DicBonusConvertTime, function (k, v) {
                                var hour = Math.floor(v / 60);
                                var min = v % 60;
                                var str = (hour == 0) ? v + "分钟" : (min == 0) ? hour + "小时" : hour + "小时" + min + "分钟";

                                $(".pointpop .inner").append('<div class="bar"><span class="flag">抵</span>抵扣<em>' + str + '</em><div class="fr radiobar"><cite data-value="' + k + '" class="fc_default">' + k + '积分</cite><span></span></div></div>');
                            });
                        }
                        if (res.d.NewBonusConvertTimeUnit == 1) {
                            $.each(res.d.DicBonusConvertTime, function (k, v) {
                                $(".pointpop .inner").append('<div class="bar"><span class="flag">抵</span>抵扣<em>' + v + "小时" + '</em><div class="fr radiobar"><cite data-value="' + k + '" class="fc_default">' + k + '积分</cite><span></span></div></div>');
                            });
                        }
                        if (bonus != 0) {
                            $(".pointpop .inner div").each(function (i, e) {
                                $(e).find(".radiobar span").removeClass("cur");
                                if ($(e).find("cite").attr("data-value") == bonus) {
                                    $(e).find(".radiobar span").addClass("cur");
                                }
                            });
                        }
                    }
                }
                $("#pointpop").show();
            }
            else {
                $("#pointpop").hide();
            }
            //补贴金额
            var MallAllowanceAmount = res.d.MallAllowanceAmount;
            //补贴时间
            var MallAllowanceTime = res.d.MallAllowanceTime;
            if (MallAllowanceAmount > 0) {
                $(".malldiscount .dis_box span:eq(0)").text("-" + parseFloat((MallAllowanceAmount / 100.0)).toFixed(2) + "元");
                $(".malldiscount").show();
            }
            else if (MallAllowanceTime > 0) {
                $(".malldiscount .dis_box span:eq(0)").text("-" + revert(MallAllowanceTime));
                $(".malldiscount").show();
            }
            else {
                $(".malldiscount").hide();
            }
            $("#hdentotal").val(needPayAmount);
            if (needPayAmount == 0) {
                $('.itemcheck').not('.cur').addClass('disabled');
            }
            else {
                $('.itemcheck').not('.cur').removeClass('disabled');
            }
            //if (res.d.Bonus == 0 && isUseBonus) { $(".bonusdiscount").find(".Sicon-checker").parent().addClass('disabled'); }

            if (res.d.OfflineDedection != "" && res.d.OfflineDedection != null) {
                $('.carPark-errorInfo').text(res.d.OfflineDedection);
                $('.carPark-errorInfo').show();
            }
            else {
                $('.carPark-errorInfo').hide();
            }

            if (parkingFee == 0) {
                $('.viprights, .malldiscount, .coupsdiscount, #pointpop, .carPark-totail').hide();
                var mallIDList = isNotifyPark.split(',');
                if ($.inArray($mid, mallIDList) > -1) {
                    $(".carPark-totail").show();
                }
                else {
                    $('.carPark-errorInfo').html('<i class="Sicon-time"></i>未进入计费时间范畴，请您尽快离场');
                    $('.carPark-errorInfo').show();
                }
            }

            $(".carPark-container").show();

            if (res.d.BonusTip != '') {
                ui_ctrl.showTip(res.d.BonusTip);
            }

            if (callback) {
                callback();
            }
        }
    },
    initPayTypes: function (data) {
        if (data != null && data.length > 0) {
            var html = '';
            for (var key in data) {
                html += '<div class="box-contents payonline">';
                html += '<input type="hidden" autocomplete="off" value="' + data[key].pt + '">';
                html += '<i class="icon-bank item-' + (data[key].pt == 10 || data[key].pt == 2 ? "1" : "2") + '"></i>';
                html += '<strong>' + (data[key].pt == 10 || data[key].pt == 2 ? "支付宝" : "微信") + '</strong>';
                html += '<div class="fr radiobar"><span></span></div>';;
                html += '</div>';
            };
            $('#Pay .box-container').html(html);
        }
    },
    initCoupon: function (data) {
        couponList = data.m == 1 ? data.d : [];
        if (data.m == 1159) {
            $('.coupsdiscount').show();
            $("#btn-pop p").text(data.e);
            $("#btn-pop p").show();
            $("#btn-pop .info-checker").hide();
        }
        else {
            if (couponList != null && couponList.length > 0) {
                var html = '';
                var mallIDList = isUseCounp.split(',');
                couponCode = $.inArray($mid, mallIDList) > -1 ? -1 : 0;

                for (var key in couponList) {
                    html += '<div class="event_bar ' + (key == couponCode ? 'active' : '') + '">';
                    html += '<div class="event_icon icobg5">';
                    html += '<div class="cv">';
                    html += '<div class="event_box">';
                    html += '<em class="type">停</em><i class="Sicon-arch"></i>';
                    html += '</div>';
                    html += '</div>';
                    html += '</div>';
                    html += '<div class="event_line">';
                    html += '<div class="border-dashed"></div>';
                    html += '</div>';
                    html += '<div class="inner">';
                    html += '<span class="event_title font18">' + couponList[key].CouponName + '</span>';
                    html += '<span class="event_time font14">有效期: ' + couponList[key].ExpireTime.split(' ')[0] + '</span>';
                    html += '</div>';
                    html += '</div>';
                };
                if (couponCode > -1)
                    $('.coupsdiscount label').text("-" + (couponList[couponCode].CouponAmountOffset > 0 ? parseFloat(couponList[couponCode].CouponAmountOffset / 100.0).toFixed(2) + "元" : revert(couponList[couponCode].CouponTimeOffset)));
                $('.pop-container').html(html);
                $('.coupsdiscount').show();
            }
            else {
                $('.coupsdiscount').hide();
            }
        }
    },
    //商场简介
    feedetails: function (callback) {
        var CouponID = "", IsUseMallAllowance = false, IsUseVipRights = false;
        if (couponCode > -1) {
            CouponID = couponList[couponCode].CouponId;
        }
        if ($(".malldiscount").hasClass("cur")) {
            IsUseMallAllowance = true;
        }
        if ($(".viprights").hasClass("cur")) {
            IsUseVipRights = true;
        }
        var postData = { 
            MallID: $mid,
            ParkID: parkid,
            PlateNo: decodeURIComponent(plate),
            Barcode: barcode != null ? barcode : "",
            CouponID: CouponID,
            IsUseBonus: isUseBonus,
            ChooseBonus: chooseBonus,
            IsUseMallAllowance: IsUseMallAllowance,
            IsVerifyWaitPay: isVerifyWaitPay,
            IsUseVipRights: IsUseVipRights,
            IsUseOtherRights: true,
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFee", postData, {
            successCallback: function (res) {
                parkfee.initdata(res, callback);
            },
            errorCallback: function (res) {
                var msg = "";
                if (res.e != null) {
                    msg = res.e;
                }
                else {
                    msg = "请求失败";
                }
                //车场特殊错误弹窗处理
                if (res.m == 1157) {
                    ui_ctrl.mcDialog(msg, "确定", function () {
                        window.location.reload();
                    });
                    return false;
                }

                if (res.m == 1129) {
                    app.gotoPage(CreateWholeUrl("/ParkFee/FeeSnapShot?orderid=" + res.d.WaitPayOrderId + "&pid=" + parkid));
                } else {
                    app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + msg + "&pid=" + parkid));
                }

            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);

    },
    initBonus: function () {
        //选择其它优惠，积分变动，需要初始化选项
        chooseBonus = 0;
        //$(".radiobar span").removeClass("cur");
        //$(".radiobar span").eq(1).addClass("cur");
        $(".pointpop .inner div:eq(0) span").addClass("cur");
        $(".pointpop .inner div:not(:eq(0)) span").removeClass("cur");
        $('#pointpop label').html("");
    },
    payparkfee: function () {
        var starttotal = $("#hdentotal").val();
        parkfee.feedetails(function () {
            var endtotal = $("#hdentotal").val();//点击提交订单的时候再次获取应支付总金额（以防用户过长时间停在支付页面上，造成价格误差）
            if (endtotal > 0) {
                var i = 0;
                $("#Pay .payonline span").each(function () {
                    if ($(this).hasClass("cur")) {
                        i = 1;
                    }
                })
                if ((!$IsSpMall || !isAccessPC) && i == 0) {
                    lib.showError("请选择支付方式");
                    return;
                }
            }
            if (parseFloat(endtotal) > parseFloat(starttotal)) {
                lib.showError("支付价格已过期请刷新页面再进行支付");
                return;
            }
            else {
                var parkid = util.getQueryString("pid");//停车场ID
                if (parkid == "") {
                    parkid = 1;
                }

                //支付类型
                var paytype = $("#Pay .payonline.active input").val() || "0";
                if (endtotal == 0) paytype = "99";

                var CouponID = "", IsUseMallAllowance = false; IsUseVipRights = false;
                if (chooseBonus > 0) {
                    isUseBonus = true;
                } else {
                    isUseBonus = false;
                }
                if (couponCode > -1) {
                    CouponID = couponList[couponCode].CouponId;
                }
                if ($(".malldiscount").hasClass("cur")) {
                    IsUseMallAllowance = true;
                }
                if ($(".viprights").hasClass("cur")) {
                    IsUseVipRights = true;
                }
                var postData = {
                    paytype: paytype,
                    parkid: parkid,
                    plate: plate != null ? decodeURIComponent(plate) : "",
                    barcode: barcode,
                    couponId: CouponID,
                    isUseBonus: isUseBonus,
                    chooseBonus: chooseBonus,
                    isUseMallAllowance: IsUseMallAllowance,
                    IsUseVipRights: IsUseVipRights,
                    isAccessPC: isAccessPC
                };

                lib.showLoading();
                $("#btnPay").addClass("disabled");
                if (canPayAgain) {
                    canPayAgain = false;
                    $.ajax({
                        type: "POST",
                        url: CreateWholeUrl("/ParkFee/PayParkFee?_token=" + (util.getQueryString($TokenName) || "")),
                        data: postData,
                        dataType: "json",
                        success: function (res) {
                            lib.hideLoading();
                            if (res.success == true) {
                                if (_type == 1 || _type == 2) {
                                    if (paytype == "9") {
                                        appNative.pay.weixinpay(encodeURIComponent(res.payUrl), encodeURIComponent(res.redirectUrl));
                                    }
                                    else if (paytype == "2") {
                                        appNative.pay.alipay(encodeURIComponent(res.payUrl), encodeURIComponent(res.redirectUrl));
                                    }
                                    else {
                                        if (res.pf == "1") {
                                            window.location.href = CreateWholeUrl("/Order/Details?orderid=" + res.oid + "&pid=" + parkid);
                                        }
                                        else {
                                            app.gotoPage(res.url);
                                        }
                                    }
                                    canPayAgain = true;
                                    $("#btnPay").removeClass("disabled");
                                }
                                else {
                                    if (res.pf == "1") {
                                        var url = CreateWholeUrl("/Order/Details?orderid=" + res.oid + "&pid=" + parkid);
                                        app.gotoPage(url);
                                        canPayAgain = true;
                                        $("#btnPay").removeClass("disabled");
                                    }
                                    else {
                                        app.gotoPage(res.url);
                                        canPayAgain = true;
                                        $("#btnPay").removeClass("disabled");
                                    }
                                }
                            }
                            else {
                                var url = CreateWholeUrl("/Error/Error?msg=" + res.message + "&pid=" + parkid);
                                app.gotoPage(url);
                                canPayAgain = true;
                                $("#btnPay").removeClass("disabled");
                            }
                        }
                    });
                }
            }
        });
    }
}

$('body').on('click', '.event_bar', function () {
    var isSelf = couponCode == $(this).index();
    $('.pop-wrapper .event_bar').removeClass('active');
    if (!isSelf)
        $('.pop-wrapper .event_bar').eq($(this).index()).addClass('active');
    $('.ZebraDialogOverlay,.ZebraDialog').remove()
    couponCode = isSelf ? -1 : $(this).index();
    $('.coupsdiscount label').text(isSelf ? "请选择停车券" : "-" + (couponList[couponCode].CouponAmountOffset > 0 ? parseFloat(couponList[couponCode].CouponAmountOffset / 100.0).toFixed(2) + "元" : revert(couponList[couponCode].CouponTimeOffset)));
    parkfee.initBonus();
    parkfee.feedetails();
});

//展开必用项信息
$(".feebar .itemtouch").click(function () {
    $(this).parent().find(".showcon").toggle();
    $(this).find(".feetoggle").toggleClass("feerotate");
})

// 积分、商场补贴
$('.malldiscount,.viprights').click(function () {
    $item = $(this).find(".checkbar").parent().parent();
    if ($item.hasClass('disabled')) {
        return false;
    };
    $item.toggleClass('cur');
    parkfee.initBonus();
    parkfee.feedetails();
});

// 券
$('#btn-pop').click(function () {
    if (couponList.length == 0) { return false; }
    if ($("#hdentotal").val() == '0' && couponCode == -1) { ui_ctrl.showTip('实际支付已为0元,不可选择'); return false; }
    $.Zebra_Dialog('', {
        'source': { 'inline': $('.pop-wrapper').html() },
        'buttons': ['关闭'],
        'custom_class': 'customer_pop bigBox_pop',
        'title': '选择停车券',
        'show_close_button': false,
    });
});

//支付方式选择
$('.form-radio').on('click', '.box-contents', function () {
    $('.form-radio .box-contents').not(this).removeClass('active');
    $(this).toggleClass('active');

    $('.form-radio span').not($(this).find("span")).removeClass('cur');
    $(this).find("span").toggleClass('cur');
});

//登录
$("#btnLogin").click(function () {
    if ($mid <= 10000) {
        if (_type == 1 || _type == 2) {
            appNative.user.login(window.location.href);
        } else {
            app.gotoPage($LoginUrl);
        }
    }
    else {
        app.gotoPage($LoginUrl);
    }
})

$("#btnPay").click(function () {
    if ($("#btnPay").hasClass("disabled"))
        return false;
    parkfee.payparkfee();
})


//积分底部弹框
$("#pointpop").click(function () {
    if ($("#hdentotal").val() == '0' && chooseBonus == 0) { ui_ctrl.showTip('实际支付已为0元,不可选择'); return false; }
    if ($("#pointpop .info-checker").is(":hidden")) {
        return false;
    }

    $(".mask").show();
    $(".pointpop").css("bottom", "0");
    $(".s_btn_lg").show();
    if ($(this).data('iscroll') == undefined) {
        new iScroll('inner');
        $(this).data('iscroll', 1);
    }
    document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    document.querySelector('.pointpop') && document.querySelector('.pointpop').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    //单选框切换
    $(".pointpop").on("click", ".bar", function () {
        $(".pointpop .bar").not(this).find(".radiobar span").removeClass("cur");
        $(this).find(".radiobar span").addClass("cur");
        var num = $(this).find("em").html();
        var bonus = $(this).find("cite").attr("data-value");
        chooseBonus = bonus;
        if (num != "") {
            $('#pointpop label').html("-" + num);
            $('#pointpop p').html(bonus + "积分抵扣" + num);
            $('#pointpop p').show();
        } else {
            $('#pointpop p').hide();
            $('#pointpop label').html("");
        }
    })
})
//关闭弹框
$(".s_btn_lg").click(function () {
    $(".pointpop").css("bottom", "-100%");
    $(".s_btn_lg").hide();
    $(".mask").hide();
    parkfee.feedetails();
})

