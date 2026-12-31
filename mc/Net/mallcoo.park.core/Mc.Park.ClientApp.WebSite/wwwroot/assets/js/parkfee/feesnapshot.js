var couponList = []; //全局券对象
var couponCode = -1; //数组index
var isUseBonus = false; //是否使用积分
var isAccessPC = false; //是否接入支付中心
var plate = util.getQueryString("plate") || '';
var barcode = util.getQueryString("barcode") || '';
var orderid = util.getQueryString("orderid");
var canPayAgain = true;
var now = new Date();
var uid = 0;

function GetRightsModelList() {
    var $List_check = $(".js_itemcheck.cur"), $List_select = $(".js_itemSelect"), result = { Amount: 0, Minutes: 0, RightsModelList: [] };
    $List_check.each(function () {
        var $this = $(this), RightsType = $this.attr("data-type") || 0, Amount = $this.attr("data-amount") || 0, Minutes = $this.attr("data-munite") || 0
            , RightsName = $this.attr("data-rightname") || "", OrderRecord = $this.attr("data-orderrecord") || "", RightsID = $this.attr("data-value") || 0;
        if (RightsType == 0) {
            result.Amount += parseFloat(Amount);
        } else if (RightsType == 1) {
            result.Minutes += parseFloat(Minutes);
        }
        var temp = { RightsID: RightsID, RightsType: RightsType, Amount: Amount, Minutes: Minutes, RightsName: RightsName, OrderRecord: OrderRecord };
        result.RightsModelList.push(temp);
    });
    $List_select.each(function () {
        var $this = $(this), RightsType = $this.attr("data-type") || 0, Amount = $this.attr("data-amount") || 0, Minutes = $this.attr("data-munite") || 0
            , RightsName = $this.attr("data-rightname") || "", OrderRecord = $this.attr("data-orderrecord") || "", RightsID = $this.attr("data-value") || 0;
        if (RightsType == 0) {
            result.Amount += parseFloat(Amount);
        } else if (RightsType == 1) {
            result.Minutes += parseFloat(Minutes);
        }
        var temp = { RightsID: RightsID, RightsType: RightsType, Amount: Amount, Minutes: Minutes, RightsName: RightsName, OrderRecord: OrderRecord };
        result.RightsModelList.push(temp);
    });
    return result;
}

var FreeAmount = 0;

var parkfee = {
    //倒计时处理
    countdownItem: function (second) { //seconds:秒
        var seconds = parseInt(second);
        var clock = setInterval(function () {
            seconds--;
            if (seconds <= 0) {
                clearInterval(clock);
                if ($(".ZebraDialog").length == 0) {
                    ui_ctrl.mcDialog("订单超时，请重新下单", "确认", function () {
                        newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                    });
                }
            } else {
                var s = seconds % 60; //秒
                var m = parseInt(seconds / 60); //分
                var html = '<i class="Sicon-time"></i>温馨提示： 请于' + m + '分' + s +
                    '秒内完成支付，超时将取消订单';
                $('#pay-time').html(html);/*<a href="javascript:;" class="f-blue cancelOrder">取消订单</a>*/
            }
        }, 1000);
    },
    initFee: function () {
        var postData = {
            pid: parkid,
            orderid: orderid
        };
        //初始化下单按钮
        load_mask.hideMask();
        canPayAgain = true;
        var $btnPay = $("#btnPay");
        $btnPay.removeClass(btn_disClass).find(".btn_text").html("立即付款");

        lib.showLoading();
        $.ajax({
            type: "POST",
            url: CreateWholeUrl("/ParkFee/GetFeeSnapShot"),
            data: postData,
            dataType: "json",
            success: function (res) {
                lib.hideLoading();
                if (res.success) {
                    uid = res.uid;
                    var data = {
                        d: JSON.parse(res.ParkFee)
                    }; console.log(data);
                    if (res.e == "已支付") {
                        newGoToPage(CreateWholeUrl("/Order/PayResult?orderid=" + orderid + "&pid=" + parkid));
                        return false;
                    } else {
                        parkfee.init(data);
                    }
                }
                else {
                    var msg = "";
                    if (res.e != null) {
                        msg = res.e;
                    }
                    else {
                        msg = "请求失败";
                    }
                    if (res.m == 1163) {//交易成功
                        ui_ctrl.mcDialog("交易已成功", "确认", function () {
                            newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                        });
                    } else {
                        ui_ctrl.mcDialog(msg + "，请重新下单", "确认", function () {
                            newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                        });
                    }
                    //var url = res.url;
                    //location.replace(url);
                    //newGoToPage(url);
                }
            }
        });
    },
    init: function (res, curdate) {

        now = curdate;

        // 初始化基本数据
        parkfee.initdata(res, function () {
        });
    },
    initdata: function (res, callback) {
        if (res != null && res.d != null) {
            FreeAmount = res.d.FreeAmount;
            $("#plate").text(res.d.PlateNo);
            plate = res.d.PlateNo;
            if (res.d.PlateNo == '') {
                $('#plate').parent().find('label').text('小票号');
                $("#plate").text(res.d.Barcode);
                barcode = res.d.Barcode;
            }
            $("#entrytime").text(res.d.EntryTime);
            $("#parkingminutes").text(revert_00(res.d.ParkingMinutes));
            //$(".mallname:first").html("<span class='park' >P</span>" + res.d.MallName + "" + "停车场");
            $(".mallname:first").html("<span class='park' >P</span>" + res.d.ParkName);
            $(".mallname:last").text(res.d.MallName);
            $(".delaytime").text(res.d.DelayTime);
            $(".tel").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel).attr("data-telList", res.d.ParkTel);
            $(".createtime div").text(res.d.CreateTime);

            var parkingTotalFee = parseFloat(res.d.ParkingTotalFee / 100.0).toFixedNew(2);
            var parkingFee = parseFloat(res.d.ParkingFee / 100.0).toFixedNew(2);
            var needPayAmount = parseFloat(res.d.NeedPayAmount / 100.0).toFixedNew(2);
            var paidAmount = parseFloat(res.d.PaidAmount / 100.0).toFixedNew(2);
            var deduction = parkingFee - needPayAmount;

            $(".needPay span").text(needPayAmount > 0 ? needPayAmount : 0);
            //$(".needPayAmount span").text(parkingFee);
            $("#parkingfee").text((parkingTotalFee > 0 ? parkingTotalFee : 0) + "元");
            $("#paidamount").text("-" + paidAmount + "元");
            //优惠
            parkfee.initDiscount(res.d.RightsModelList);

            //if (parkingFee == 0) {
            //    couponCode = -1;
            //    chooseBonus = 0;
            //}

            if (paidAmount > 0) {
                //$(".apay-amount").show();
                $(".totalparkfee,.paidparkfee").show();
            } else {
                //$(".apay-amount").hide();
                $(".totalparkfee,.paidparkfee").hide();
            }

            if (deduction > 0) {
                $(".deduction strong").text('-' + deduction.toFixedNew(2) + "元");
                $(".deduction").show();
            } else {
                $(".deduction").hide();
            }

            // 会员权益
            //if (res.d.MemberRights != "无") {
            //    $('.viprights div:last').text((res.d.MemberRights).replace(/<[^>]+>/g, ""));
            //    $(".viprights").show();
            //}
            //else {
            //    $(".viprights").hide();
            //}

            // 第三方优惠
            //if (res.d.ThirdPrivileges != "无") {
            //    $('.otherOffers label').html(res.d.ThirdPrivilegeDescribe);
            //    $('.otherOffers div:last').html(res.d.ThirdPrivileges);
            //    $(".otherOffers").show();
            //}
            //else {
            //    $(".otherOffers").hide();
            //}

            //补贴金额
            //var MallAllowanceAmount = res.d.MallAllowanceAmount;
            //补贴时间
            //var MallAllowanceTime = res.d.MallAllowanceTime;
            //if (MallAllowanceAmount > 0) {
            //    $(".malldiscount").show();
            //    $(".malldiscount .type").text('商场补贴抵扣' + parseFloat((MallAllowanceAmount / 100.0)).toFixedNew(2) + "元");
            //}
            //else if (MallAllowanceTime > 0) {
            //    $(".malldiscount").show();
            //    $(".malldiscount .type").text('商场补贴抵扣' + revert(MallAllowanceTime));
            //}
            //else {
            //    $(".malldiscount").hide();
            //}

            //if (needPayAmount == 0) {
            //    $('.itemcheck').not('.cur').addClass('disabled');
            //}
            //else {
            //    $('.itemcheck').not('.cur').removeClass('disabled');
            //}

            //线下优惠文案
            //if (res.d.OfflineDedection != "" && res.d.OfflineDedection != null) {
            //    $('#offlineDedection').text(res.d.OfflineDedection);
            //    $('#offlineDedection').show();
            //}
            //else {
            //    $('#offlineDedection').hide();
            //}

            if (parkingFee == 0) {
                //$('.viprights, .malldiscount, .coupons, .bonus,.otherOffers, .carPark-totail').hide();
                $('.atipheader').html('<i class="Sicon-time"></i>尚未进入计费时间范畴，请直接开车离开场').show();
                $('.atipfixed').hide();
                $(".btnPayDiv").addClass("dis_none");
            }
            $(".apaypg").show();

            //积分
            //if (res.d.Bonus > 0) {
            //    $('.bonus div').html(res.d.Bonus + "积分抵扣" + (res.d.BonusOffsetTime == 0 ? parseFloat((res.d.BonusOffsetAmount / 100.0)).toFixedNew(2) + "元" : revert(res.d.BonusOffsetTime)));
            //    $('.bonus').show();
            //}
            //else {
            //    $(".bonus").hide();
            //}

            //券
            //console.log(res.d.CouponName)
            //if (res.d.CouponName != "" && res.d.CouponName != null) {
            //    for (var i = 0; i < res.d.CouponName.split(',').length; i++) {
            //        $(".coupons").append('<div class="font14 type fc_default couponname">' + res.d.CouponName.split(',')[i] + '</div>');
            //    }
            //    $('.coupons').show();
            //}
            //else {
            //    $('.coupons').hide();
            //}

            //var end = new Date(res.d.ExpireTime);
            //parkfee.countdown(end);
            parkfee.countdownItem(res.d.ExpireTime);

            //车场无优惠页面
            //if ($('.viprights').is(":hidden") && $('.malldiscount').is(":hidden") && $('.coupons').is(":hidden") && $('.bonus').is(":hidden") && $('.otherOffers').is(":hidden")) {
            //    $('.deductype').hide();
            //}

            if (callback) {
                callback();
            }
        }
    },
    initDiscount: function (datalist) {
        var dataArray = datalist || [], len = dataArray.length, data = [], json = {};
        for (var i = 0; i < len; i++) {
            var name = dataArray[i].RightsName;
            var val = "";
            if (dataArray[i].Amount > 0) {
                val += "-" + parseFloat((dataArray[i].Amount / 100.0)).toFixedNew(2) + "元";
            }
            if (dataArray[i].Minutes > 0) {
                val += (val == "" ? "" : ",") + "-" + revert(dataArray[i].Minutes);
            }
            data.push({ name: name, value: val });
        }
        console.log(data);
        var html = new EJS({ text: $("#discountHtml").html() }).render({ data: data });
        $(".js_item").append(html);
    },
    //商场简介
    feedetails: function (callback) {
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            OrderID: orderid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeSnapShot", postData, {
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

                ui_ctrl.mcDialog(msg + "，请重新下单", "确认", function () {
                    newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                });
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

                //var IsUseMallAllowance = false; IsUseVipRights = false;
                //if (chooseBonus > 0) {
                //    isUseBonus = true;
                //} else {
                //    isUseBonus = false;
                //}
                //if ($(".malldiscount").hasClass("cur")) {
                //    IsUseMallAllowance = true;
                //}
                //if ($(".viprights").hasClass("cur")) {
                //    IsUseVipRights = true;
                //}
                //if ($(".otherOffers").hasClass("cur")) {
                //    IsUseOtherRights = true;
                //}
                var postData = {
                    paytype: 0,
                    parkid: parkid,
                    plate: plate != null ? decodeURIComponent(plate) : "",
                    barcode: barcode,
                    //couponId: couponID,
                    //isUseBonus: isUseBonus,
                    //chooseBonus: chooseBonus,
                    //isUseMallAllowance: IsUseMallAllowance,
                    //IsUseVipRights: IsUseVipRights,
                    //IsUseOtherRights: IsUseOtherRights,
                    orderId: orderid,
                    isAccessPC: true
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
                                if (res.pf == "1") {
                                    var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                                    newGoToPage(url);
                                    canPayAgain = true;
                                    $("#btnPay").removeClass("disabled");
                                }
                                else {
                                    var url = CreateWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(res.url));
                                    newGoToPage(url);
                                    //newGoToPage(res.url);
                                    canPayAgain = true;
                                    $("#btnPay").removeClass("disabled");
                                }
                            }
                            else {
                                var content = decodeURIComponent(res.message || "");
                                var temp = content.replace(/<\/?.+?>/g, "");
                                var message = temp.replace(/ /g, "");
                                var url = CreateWholeUrl("/Error/Error?msg=" + message + "&pid=" + parkid);
                                newGoToPage(url);
                                canPayAgain = true;
                                $("#btnPay").removeClass("disabled");
                            }
                        }
                    });
                }
            }
        });
    },
    payparkfeenoGet: function () {
        //lib.showLoading();
        //$("#btnPay").addClass("disabled");
        if (canPayAgain) {
            canPayAgain = false;
            var $this = $("#btnPay");
            if ($this.hasClass(btn_disClass)) {
                return;
            }
            load_mask.showMask();
            var textContent = $this.find(".btn_text").html();
            $this.addClass(btn_disClass).find(".btn_text").html("下单中");
            var parkid = util.getQueryString("pid");//停车场ID
            if (parkid == "") {
                parkid = 1;
            }
            var result = GetRightsModelList();
            var OrderPrice = Math.signFigures(parseFloat($(".needPay").text()) * 100.0);
            var postData = {
                MallID: $mid,
                ParkID: parkid,
                UID: uid,
                PlateNo: plate != null ? decodeURIComponent(plate) : "",
                Barcode: barcode != null ? barcode : "",
                OrderPrice: OrderPrice,
                orderId: orderid,
                FreeAmount: FreeAmount
            };
            $.ajax({
                type: "POST",
                url: CreateWholeUrl("/ParkFee/PayParkFeeV3?_token=" + (util.getQueryString($TokenName) || "")),
                data: postData,
                dataType: "json",
                timeout: 60000,//60秒超时
                success: function (res) {
                    //lib.hideLoading();
                    load_mask.hideMask();
                    if (res.success == true) {
                        if (res.pf == "1") {
                            var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.oid + "&pid=" + parkid);
                            newGoToPage(url);
                            //canPayAgain = true;
                            //$this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }
                        else {
                            var url = CreateWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(res.url));
                            newGoToPage(url);
                            //newGoToPage(res.url);
                            //canPayAgain = true;
                            //$this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }
                    }
                    else {
                        if (res.Code == 1125) {//支付价格已过期请取消订单重新下单
                            //lib.showError("支付价格已过期请取消订单重新下单！");
                            ui_ctrl.mcAlert("抱歉，停车费已变动，请重新确认订单后尽快付款", "停车费已变动", function () {
                                parkfee.cancelOrder(false);
                                return;
                            }, "确认");
                            $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));

                        } else {
                            var content = decodeURIComponent(res.message || "");
                            var temp = content.replace(/<\/?.+?>/g, "");
                            var message = temp.replace(/ /g, "");
                            var url = CreateWholeUrl("/Error/Error?msg=" + message + "&pid=" + parkid);
                            newGoToPage(url);
                        }
                        //canPayAgain = true;
                        //$this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                        return;
                    }
                },
                error: function (res) {
                    console.log(res);
                    if (res.statusText == 'timeout') {
                        ui_ctrl.mcAlert("向停车场核对停车费用无响应，请重试", "核对停车费用失败", function () {
                            location.reload();
                            //load_mask.hideMask();
                            //canPayAgain = true;
                            //$this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            return;
                        }, "确认");
                        $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));

                    }
                }
            });
        }
    },
    //倒计时处理
    countdown: function (end) { //obj:dom对象 end:过期时间
        //var now = +new Date();
        //var now = new Date();

        //if (now < end) {
        //    var leftTime = parseInt((end - now) / 1000);
        //    var s = leftTime % 60; //秒
        //    var m = parseInt(leftTime / 60 % 60); //分

        //    var html = '<i class="Sicon-time"></i>温馨提示：请您' + m + '分' + s +
        //        '秒内去支付，逾时将 <a href="javascript:;" class="f-blue cancelOrder">取消订单</a>';
        //    $('#pay-time').html(html);
        //    setTimeout(function () {
        //        parkfee.countdown(end);
        //    }, 1000);
        //} else {
        //    ui_ctrl.mcDialog("订单超时，请重新下单", "确定", function () {
        //        parkfee.feedetails();
        //        newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
        //    });
        //}
        var seconds = (end.getTime() - now.getTime()) / 1000;
        var clock = setInterval(function () {
            seconds--;
            if (seconds <= 0) {
                clearInterval(clock);
                ui_ctrl.mcDialog("订单超时，请重新下单", "确认", function () {
                    parkfee.feedetails();
                    newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                });
            } else {
                var s = seconds % 60; //秒
                var m = parseInt(seconds / 60); //分
                var html = '<i class="Sicon-time"></i>温馨提示： 请于' + m + '分' + s +
                    '秒内完成支付，超时将取消订单';
                $('#pay-time').html(html);/*<a href="javascript:;" class="f-blue cancelOrder">取消订单</a>*/
            }
        }, 1000);
    },
    cancelOrder: function (isTrue) {
        var $this = $(".cancelOrder");
        if ($this.hasClass(btn_disClass)) {
            return;
        }
        load_mask.showMask();
        var textContent = $this.find(".btn_text").html();
        $this.addClass(btn_disClass).find(".btn_text").html("取消中");
        var postData = {
            MallID: $mid,
            OrderID: orderid
        };

        invokeAPI($SiteDomain_API + "ParkFee/CancelOrderV3", postData, {
            successCallback: function (res) {
                load_mask.hideMask();
                $this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                if (isTrue) {
                    ui_ctrl.mcDialog("订单取消成功", "返回缴费首页", function () {
                        if (plate != "") {
                            newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                            return;
                        }
                        if (barcode != "") {
                            newGoToPage(CreateWholeUrl("/ParkFee/PayByBarcode?pid=" + parkid));
                            return;
                        }
                    });
                } else {
                    ui_ctrl.mcDialog("订单取消成功", "确定", function () {
                        var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + parkid + "&plate=" + plate + "&barcode=" + barcode);
                        location.replace(url);
                    });
                }

            },
            errorCallback: function (res) {
                var msg = "";
                if (res.e != null) {
                    msg = res.e;
                }
                else {
                    msg = "请求失败";
                }
                if (res.m == 1132) {
                    ui_ctrl.mcAlert("该订单已缴费不能取消", "订单取消失败", function () {
                        var url = CreateWholeUrl("/Order/PayResult?orderid=" + orderid + "&pid=" + parkid);
                        newGoToPage(url);
                        return;
                    }, "确认");
                    $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                }
                else {
                    ui_ctrl.mcDialog(msg + "，请重新下单", "确认", function () {
                        newGoToPage(CreateWholeUrl("/Home/Index?pid=" + parkid));
                    });
                }
                //load_mask.hideMask();
                //$this.removeClass(btn_disClass).find(".btn_text").html(textContent);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    payparkfeeV3: function () {
        var $this = $("#btnPay");
        if ($this.hasClass(btn_disClass)) {
            return;
        }
        load_mask.showMask();
        var textContent = $this.find(".btn_text").html();
        $this.addClass(btn_disClass).find(".btn_text").html("下单中");
        var parkid = util.getQueryString("pid");//停车场ID
        if (parkid == "") {
            parkid = 1;
        }
        var OrderPrice = Math.signFigures(parseFloat($(".needPay").text()) * 100.0);
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            UID: uid,
            OpenId: util.getCookie("_wx_authid"),
            MCOpenId: util.getCookie("MCOpendID"),
            PlateNo: plate != null ? decodeURIComponent(plate) : "",
            Barcode: barcode != null ? barcode : "",
            OrderID: orderid,
            FreeMinutes: 0,
            FreeAmount: FreeAmount,
            OrderPrice: OrderPrice,
            RightsModelList: [],
            ReturnUrl: $SiteDomain + $mid + "/Order/PayResult?orderid="
        };
        invokeAPI($SiteDomain_API + "ParkFee/PayFeeV31", postData, {
            timeout: 60000,//60秒超时
            successCallback: function (res) {
                if (res.d.PayOrderId == "") {
                    var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.d.OrderID + "&pid=" + parkid);
                    newGoToPage(url);
                    return;
                }
                else {
                    var route = uid > 0 ? "/Pay/PayOrder?id=" : "/Pay/PayOrderNoLogin?id=";
                    var payUrl = $PayCenter + $mid + route + res.d.PayOrderId;
                    var url = CreateWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(payUrl));
                    newGoToPage(url);
                    return;
                }
            },
            errorCallback: function (res) {
                if (res.statusText == 'timeout') {
                    ui_ctrl.mcAlert("向停车场核对停车费用无响应，请重试", "核对停车费用失败", function () {
                        location.reload();
                        return;
                    }, "确认");
                    $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                } else {
                    if (res.m == 1125) {//价格有误
                        ui_ctrl.mcAlert("抱歉，停车费已变动，请重新确认订单后尽快付款", "停车费已变动", function () {
                            canPayAgain = true;
                            $this.removeClass(btn_disClass).find(".btn_text").html(textContent);
                            // 取消订单
                            parkfee.cancelOrder(false);
                            return;
                        }, "确认");
                        $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
                    } else if (res.m == 1134) {//支付预下单失败
                        var url = CreateWholeUrl("/Order/PayResult?orderid=" + res.d.OrderID + "&pid=" + parkid);
                        newGoToPage(url);
                        return;
                    }
                    else if (res.m == 1166) {//0元停车费
                        location.reload();
                        return;
                    }
                    else {
                        var content = decodeURIComponent(res.e || "");
                        var temp = content.replace(/<\/?.+?>/g, "");
                        var message = temp.replace(/ /g, "");
                        var url = CreateWholeUrl("/Error/Error?msg=" + message + "&pid=" + parkid);
                        newGoToPage(url);
                        return;
                    }
                }
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        });
    }
}

//展开必用项信息
//$(".feebar .itemtouch").click(function () {
//    $(this).parent().find(".showcon").toggle();
//    $(this).find(".feetoggle").toggleClass("feerotate");
//})

//取消订单
$(document).on('click', '.cancelOrder', function () {
    ui_ctrl.mcConfirm("本订单如使用的优惠内容，取消订单后将回到您的账户中", "确认要取消订单？", function () {
        parkfee.cancelOrder(true);
    }, "确认取消", function () {
    }, "继续缴费");
});

$("#btnPay").click(function () {
    //if ($("#btnPay").hasClass("disabled")) {
    //    return false;
    //}
    //parkfee.payparkfeenoGet();
    parkfee.payparkfeeV3();
})