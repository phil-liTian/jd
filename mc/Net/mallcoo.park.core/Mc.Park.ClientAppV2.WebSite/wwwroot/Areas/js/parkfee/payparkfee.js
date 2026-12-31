var couponList = []; //全局券对象
var couponCode = -1; //数组index
var couponID = '';
var isUseBonus = false; //是否使用积分
var isVerifyWaitPay = true; // 是否检测待支付订单
var isAccessPC = false; //是否接入支付中心
var chooseBonus = 0;//选择积分抵扣
var plate = util.getQueryString("plate") || '';
var barcode = util.getQueryString("barcode") || '';
var canPayAgain = true;
var couponsNumber = 0;//可使用券张数数
var useCouponsNumber = 0;//已使用券张数
var unUseCouponsNumber = 0;//未使用的券张数
var couponLimitType = 0;//券使用限制  1:每天x张|0:不限

var parkfee = {
    init: function (res, coupon, parkcouponuseinfo) {
        // 初始化券
        parkfee.initCoupon(res, coupon);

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
        });

        couponLimitType = parkcouponuseinfo.d.CouponLimitType;
        couponsNumber = parkcouponuseinfo.d.CouponNumber;
        useCouponsNumber = parkcouponuseinfo.d.UseCouponNumber;
        unUseCouponsNumber = couponsNumber - useCouponsNumber;

        parkfee.feedetails();
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            $("#plate").text(res.d.PlateNo);
            if (res.d.PlateNo == '') {
                $('#plate').parent().find('label').text('小票号');
                $("#plate").text(res.d.Barcode);
            }
            $("#entrytime").text(res.d.EntryTime);
            $("#parkingminutes").text(revert(res.d.ParkingMinutes));
            $(".mallname:first").html("<span class='park' >P</span>" + res.d.MallName + "" + "停车场");
            $(".mallname:last").text(res.d.MallName);
            $(".delaytime").text(res.d.DelayTime);
            $(".tel").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel).attr("data-telList", res.d.ParkTel);

            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0).toFixed(2);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0).toFixed(2);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0).toFixed(2);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0).toFixed(2);
            var deduction = parkingFee - needPayAmount;

            $(".needPay").text(needPayAmount > 0 ? needPayAmount : 0);
            $(".needPayAmount strong").text(parkingFee);
            $("#parkingfee").text((parkingTotalFee > 0 ? parkingTotalFee : 0) + "元");
            $("#paidamount").text("-" + paidAmount + "元");
            //$("#deduAmount").text();

            if (parkingFee == 0) {
                couponCode = -1;
                chooseBonus = 0;
            }

            if (needPayAmount == 0) {
                $(".btnPay").text("确定");
            }
            else {
                $(".btnPay").text("立即付款");
            }

            if (paidAmount > 0) {
                $(".apay-amount").show();
            } else {
                $(".apay-amount").hide();
            }

            if (deduction > 0) {
                $(".deduction strong").text('-' + deduction.toFixed(2) + "元");
                $(".deduction").show();
            } else {
                $(".deduction").hide();
            }

            // 会员权益
            if (res.d.MemberRights != "无") {
                $('.viprights div:last').text((res.d.MemberRights).replace(/<[^>]+>/g, ""));
                $(".viprights").show();
            }
            else {
                $(".viprights").hide();
            }

            // 第三方优惠
            if (res.d.ThirdPrivileges != "无") {
                $('.otherOffers label').html(res.d.ThirdPrivilegeDescribe);
                $('.otherOffers div:last').html(res.d.ThirdPrivileges);
                $(".otherOffers").show();
            }
            else {
                $(".otherOffers").hide();
            }

            //初始化积分展示
            if (res.d.IsSupportBonus) {
                //|| res.d.BonusMsg == "0元无需使用积分"
                if (res.d.BonusMsg == "无积分可用" || res.d.BonusMsg == "您本日可用积分抵扣的次数不足" || res.d.BonusMsg == "当前积分暂不可抵扣车费") {
                    chooseBonus = 0;
                    $(".bonus .info-checker label").html(res.d.BonusMsg);
                    $(".bonus .info-checker .arrow-R").hide();
                } else {
                    $(".bonus .info-checker .arrow-R").show();
                    parkfee.initBonus(res.d);
                }
                $(".bonus").show();
            }
            else {
                $(".bonus").hide();
            }

            //补贴金额
            var MallAllowanceAmount = res.d.MallAllowanceAmount;
            //补贴时间
            var MallAllowanceTime = res.d.MallAllowanceTime;
            if (MallAllowanceAmount > 0) {
                $(".malldiscount").show();
                $(".malldiscount .type").text('商场补贴抵扣' + parseFloat((MallAllowanceAmount / 100.0)).toFixed(2) + "元");
            }
            else if (MallAllowanceTime > 0) {
                $(".malldiscount").show();

                //$(".malldiscount .type").text('商场补贴抵扣' + parseFloat((MallAllowanceTime / 60.0)).toFixed(2) + "小时");
                $(".malldiscount .type").text('商场补贴抵扣' + revert(MallAllowanceTime));
            }
            else {
                $(".malldiscount").hide();
            }

            if (needPayAmount == 0) {
                $('.itemcheck').not('.cur').addClass('disabled');
            }
            else {
                $('.itemcheck').not('.cur').removeClass('disabled');
            }

            //线下优惠文案
            if (res.d.OfflineDedection != "" && res.d.OfflineDedection != null) {
                $('#offlineDedection').text(res.d.OfflineDedection);
                $('#offlineDedection').show();
            }
            else {
                $('#offlineDedection').hide();
            }

            if (parkingFee == 0) {
                $('.viprights, .malldiscount, .coupons, .bonus,.otherOffers, .carPark-totail').hide();
                $('.atipheader').html('<i class="Sicon-time"></i>尚未进入计费时间范畴，请直接开车离开场').show();
                $('.atipfixed').hide();
                //$("#paidamount").text("0元");
                //$(".parkingfee").hide();
                //$(".apay-amount").show();
                $(".btnPayDiv").addClass("dis_none");
            }
            $(".apaypg").show();

            if (res.d.BonusTip != '') {
                ui_ctrl.showTip(res.d.BonusTip);
            }

            //车场无优惠页面
            if ($('.viprights').is(":hidden") && $('.malldiscount').is(":hidden") && $('.coupons').is(":hidden") && $('.bonus').is(":hidden") && $('.otherOffers').is(":hidden")) {
                $('.deductype').hide();
            }

            //样式调整
            if ($(".btn-discount .apay-tip").is(":hidden")) {
                $("#couponinner").css("bottom", "50px");
            } else {
                $("#couponinner").css("bottom", "80px");
            }

            if (callback) {
                callback();
            }
        }
    },
    initCoupon: function (res, data) {
        //车场是否支持券
        if (res.d.IsSupportCoupons) {
            $('.coupons').show();
            couponList = data.m == 1 ? data.d : [];

            //券张数限制
            if (data.m == 1159) {
                $(".coupons .info-checker label").addClass("marr5").html(data.e);
                $(".coupons .info-checker .arrow-R").hide();
            }
            else {
                if (couponList != null && couponList.length > 0) {
                    var html = '';
                    couponCode = 0;

                    for (var key in couponList) {
                        html += '<div class="bar dis_box">';
                        html += '<div class="box_flex">';
                        html += '<span class="flag flag2">券</span><em>' + couponList[key].CouponName + '</em>';
                        html += '<div class="notebox f_color999" style="display:none">' + '' + '</div>';
                        html += '</div>';
                        html += '<div class="itemcheck"><span class="checkbar"></span></div>';
                        html += '</div>';
                    };

                    $('.couponspop .inner').append(html);
                    $(".coupons .info-checker label").html('<em class="tip"></em>' + couponList.length + '张券可用');
                }
                else {
                    $(".coupons .info-checker label").addClass("marr5").html('无停车券可用');
                    $(".coupons .info-checker .arrow-R").hide();
                }
            }
        }
        else {
            $('.coupons').hide();
        }
    },
    initBonus: function (data) {
        var html = '<div class="bar dis_box" data-value="0.00"><div class="box_flex">不使用积分</div><div class="radiobar"><span class="cur"></span></div></div>';

        if (data.BonusMsg != "0元无需使用积分") {
            //0：积分抵扣金额  1：积分抵扣时长
            if (data.DeductionType == 0) {
                for (var key in data.DicBonusConvertTime) {
                    html += '<div class="bar dis_box" data-value="' + key + '">';
                    html += '<div class="box_flex">';
                    html += '<span class="flag flag1">积</span><em>抵扣' + parseFloat((data.DicBonusConvertTime[key] / 100.0)).toFixed(2) + '元</em>';
                    html += '</div>';
                    html += '<div class="radiobar"><cite class="fc_default">' + key + '积分</cite><span></span></div>';
                    html += '</div>';
                }
            }
            if (res.d.DeductionType == 1) {
                if (res.d.NewBonusConvertTimeUnit == 0) {
                    for (var key in data.DicBonusConvertTime) {
                        //var hour = Math.floor(data.DicBonusConvertTime[key] / 60);
                        //var min = data.DicBonusConvertTime[key] % 60;
                        //var desc = (hour == 0) ? min + "分钟" : (min == 0) ? hour + "小时" : hour + "小时" + min + "分钟";

                        html += '<div class="bar dis_box" data-value="' + key + '">';
                        html += '<div class="box_flex">';
                        html += '<span class="flag flag1">积</span><em>抵扣' + revert(data.DicBonusConvertTime[key]) + '</em>';
                        html += '</div>';
                        html += '<div class="radiobar"><cite class="fc_default">' + key + '积分</cite><span></span></div>';
                        html += '</div>';
                    }
                }
                if (res.d.NewBonusConvertTimeUnit == 1) {
                    for (var key in data.DicBonusConvertTime) {
                        html += '<div class="bar dis_box" data-value="' + key + '">';
                        html += '<div class="box_flex">';
                        html += '<span class="flag flag1">积</span><em>抵扣' + data.DicBonusConvertTime[key] + '小时</em>';
                        html += '</div>';
                        html += '<div class="radiobar"><cite class="fc_default">' + key + '积分</cite><span></span></div>';
                        html += '</div>';
                    }
                }
            }
        }
        $(".bonuspop .inner").html(html);

        $(".bonuspop .inner .bar span").removeClass("cur");
        var $dom = $(".bar[data-value='" + data.Bonus.toFixed(2) + "']");
        $dom.find(".radiobar span").addClass("cur");

        var label = $dom.find('cite').text() + $dom.find('em').text();
        if (label == "") {
            var usebounslist = Object.keys(data.DicBonusConvertTime);
            var usebonus = usebounslist[0];
            label = '<em class="tip"></em>' + usebonus + '积分可用';
            $('.bonus .info-checker label').html(label);
            $('.bonus .fc_default').html('').hide();
        } else {
            $('.bonus .fc_default').html(label).show();
            $('.bonus .info-checker label').html('');
        }

        if (chooseBonus != data.Bonus) chooseBonus = 0;
    },
    //商场简介
    feedetails: function (callback) {
        var IsUseMallAllowance = false, IsUseVipRights = false; IsUseOtherRights = false;
        if ($(".malldiscount").hasClass("cur")) {
            IsUseMallAllowance = true;
        }
        if ($(".viprights").hasClass("cur")) {
            IsUseVipRights = true;
        }
        if ($(".otherOffers").hasClass("cur")) {
            IsUseOtherRights = true;
        }

        var postData = {
            MallID: $mid,
            ParkID: parkid,
            PlateNo: decodeURIComponent(plate),
            Barcode: barcode != null ? barcode : "",
            CouponID: couponID,
            IsUseBonus: isUseBonus,
            ChooseBonus: chooseBonus,
            IsUseMallAllowance: IsUseMallAllowance,
            IsVerifyWaitPay: isVerifyWaitPay,
            IsUseVipRights: IsUseVipRights,
            IsUseOtherRights: IsUseOtherRights,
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
    payparkfee: function () {
        var oldfee = $(".needPay").text();
        parkfee.feedetails(function () {
            var newfee = $(".needPay").text();//点击提交订单的时候再次获取应支付总金额（以防用户过长时间停在支付页面上，造成价格误差）

            if (parseFloat(newfee) > parseFloat(oldfee)) {
                lib.showError("支付价格已过期请刷新页面再进行支付");
                return;
            }
            else {
                var parkid = util.getQueryString("pid");//停车场ID
                if (parkid == "") {
                    parkid = 1;
                }

                var IsUseMallAllowance = false; IsUseVipRights = false;
                if (chooseBonus > 0) {
                    isUseBonus = true;
                } else {
                    isUseBonus = false;
                }
                //if (couponCode > -1) {
                //    CouponID = couponList[couponCode].CouponId;
                //}
                if ($(".malldiscount").hasClass("cur")) {
                    IsUseMallAllowance = true;
                }
                if ($(".viprights").hasClass("cur")) {
                    IsUseVipRights = true;
                }
                if ($(".otherOffers").hasClass("cur")) {
                    IsUseOtherRights = true;
                }
                var postData = {
                    paytype: 0,
                    parkid: parkid,
                    plate: plate != null ? decodeURIComponent(plate) : "",
                    barcode: barcode,
                    couponId: couponID,
                    isUseBonus: isUseBonus,
                    chooseBonus: chooseBonus,
                    isUseMallAllowance: IsUseMallAllowance,
                    IsUseVipRights: IsUseVipRights,
                    IsUseOtherRights: IsUseOtherRights,
                    isAccessPC: true
                };

                lib.showLoading();
                $("#btnPay").addClass("disabled");
                if (canPayAgain) {
                    canPayAgain = false;
                    $.ajax({
                        type: "POST",
                        url: CreateWholeUrl("/ParkV3/ParkFee/PayParkFee?_token=" + (util.getQueryString($TokenName) || "")),
                        data: postData,
                        dataType: "json",
                        success: function (res) {
                            lib.hideLoading();
                            if (res.success == true) {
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

function iScrollClick() {
    if (/iPhone|iPad|iPod|Macintosh/i.test(navigator.userAgent)) return false;
    if (/Chrome/i.test(navigator.userAgent)) return (/Android/i.test(navigator.userAgent));
    if (/Silk/i.test(navigator.userAgent)) return false;
    if (/Android/i.test(navigator.userAgent)) {
        var s = navigator.userAgent.substr(navigator.userAgent.indexOf('Android') + 8, 3);
        return parseFloat(s[0] + s[3]) < 44 ? false : true
    }
}

//展开必用项信息
$(".feebar .itemtouch").click(function () {
    $(this).parent().find(".showcon").toggle();
    $(this).find(".feetoggle").toggleClass("feerotate");
})

// 商场补贴点击;会员权益点击
$('.malldiscount,.viprights,.otherOffers').click(function () {
    $(this).toggleClass('cur');

    parkfee.feedetails();
});


// 券点击
$('.coupons').click(function () {
    if ($(".coupons .info-checker .arrow-R").is(":hidden")) return false;
   
    if (couponList.length > 0) {
        $(".mask").show();
        $(".couponspop").css("bottom", "0");
        $(".couponspop .apay-tip").show(500);
        if ($(this).data('iscroll') == undefined) {
            new IScroll('#couponinner', {
                click: iScrollClick(),
                mouseWheel: true,
                scrollbars: true,
                fadeScrollbars: true
            });
            $(this).data('iscroll', 1);
        }
        document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.couponspop') && document.querySelector('.couponspop').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    }

    if (couponLimitType == 1 && couponList != null && couponList.length > unUseCouponsNumber) {
        $("#couponNum").parent().parent().show();
        $("#couponNum").text(unUseCouponsNumber);
    }
    else {
        $("#couponNum").parent().parent().hide();
    }
});

//积分点击
$(".bonus").click(function () {
    if ($(".bonus .info-checker .arrow-R").is(":hidden")) return false;
    if ($(".bonuspop .bar").length > 0) {
        $(".mask").show();
        $(".bonuspop").css("bottom", "0");
        $(".bonuspop .apay-tip").show(500);
        if ($(this).data('iscroll') == undefined) {
            new IScroll('#bonusinner', {
                click: iScrollClick(),
                mouseWheel: true,
                scrollbars: true,
                fadeScrollbars: true
            });
            $(this).data('iscroll', 1);
        }
        document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.pointpop') && document.querySelector('.pointpop').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
    }
})

//券复选框多选
$(".couponspop").on('click', '.bar', function () {
    if (couponLimitType == 0) $(this).toggleClass("cur");
    //多张券逻辑计算
    if (!$(this).hasClass("disabled") && couponLimitType == 1) {
        $(this).toggleClass("cur");
        //还可使用券张数
        var couponsNum = couponsNumber - useCouponsNumber;
        //剩余券不可选取
        if ($(".couponspop .cur").length >= couponsNum) {
            $(".couponspop .bar:not(.cur)").addClass("disabled");
        }
        else {
            $(".couponspop .bar").removeClass("disabled");
        }
        unUseCouponsNumber = couponsNum - $(".couponspop .cur").length;
        $("#couponNum").text(unUseCouponsNumber);
    }
})

//券选取确定
$(".couponspop").on('click', 'button', function () {
    couponID = "";
    $(".coupons .couponname").remove();
    $(".couponspop .bar").each(function () {
        if ($(this).hasClass("cur")) {
            couponID += couponList[$(this).index()].CouponId + ",";
            //选取券展示到页面
            var couponName = couponList[$(this).index()].CouponName;
            $(".coupons").append('<div class="font14 type fc_default couponname">' + couponName + '</div>');
        }
    });
    if (couponID != "") {
        $(".coupons .info-checker label").hide();
        couponID = couponID.substring(0, couponID.length - 1);
    }
    else {
        $(".coupons .info-checker label").show();
    }
    $(".mask").hide();
    $(".pointpop").css({ bottom: "-100%" });

    parkfee.feedetails();
})

//积分单选框切换
$(".bonuspop").on('click', '.bar', function () {
    $(".bonuspop .bar .radiobar span").removeClass("cur");
    $(this).find(".radiobar span").addClass("cur");
    chooseBonus = $(this).attr('data-value');

    parkfee.feedetails();
})

//关闭弹框
$(".pointpop:not(.couponspop)").on('click', '.bar', function () {
    $(".pointpop").css({ bottom: "-100%" });
    $(".mask").hide();
    $(".pointpop .apay-tip").hide();
})
$(".mask").click(function () {
    if ($(".couponspop").css("bottom") == "0px") return false;

    $(".mask").hide();
    $(".pointpop").css({ bottom: "-100%" });
})
//支付
$(".btnPay").click(function () {
    if ($(".btnPay").hasClass("disabled"))
        return false;
    parkfee.payparkfee();
})