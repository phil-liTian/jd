//订单id
var orderid = util.getQueryString("orderid");
var parkid = util.getQueryString("pid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var plateNo = "", orderTradeNo = "", orderPrice = 0;//, payChannel = "", FeeID = "", EntryTime = "", CreateTime = "";
var payCenterInterval = null, payCenterTime = 1200, payCenterCount = 5, isSuc = false, isGetPay = false;
var timer = null; //定时器
var loading = false;
var orderDetail = {};
var IsPark = 0;

var payresult = {
    bindCarContent: function () {
        //$IsFromMp = true;
        //plateNo = "晋A55551";
        //$(".js_bind_wrap").addClass("dis_none"); && $IsFromMp
        if (plateNo != "") {
            var postData = {
                MallID: $mid,
                UID: uid,
            };
            invokeAPI($SiteDomain_API + "BindCar/GetBindCarCondition", postData, {
                successCallback: function (res) {
                    console.log(res);
                    if (res.d != null) {
                        var isBind = false, BindCarInfoList = res.d.BindCarInfo, AuthChannels = res.d.AuthChannels;//, BindCarSetting = res.d.BindCarSetting;
                        var isSupportNoPwdPay = res.d.IsSupportNoPwdPay, isSupportRightsPay = res.d.IsSupportRightsPay;
                        if (uid > 0) {
                            if (BindCarInfoList.length > 0) {
                                $.each(BindCarInfoList, function (index, item) {
                                    if (plateNo == item.PlateNo) {
                                        isBind = true;
                                        return false;
                                    }
                                });
                            }
                        }
                        if (!isBind && (isSupportRightsPay || (isSupportNoPwdPay && AuthChannels.length > 0))) {
                            //if ($.inArray(parseInt(2), AuthChannels) > -1 && !isBind) { // && BindCarSetting.BindCarNumber > BindCarSetting.BindCarCount
                            var html = new EJS({ text: $("#nosec").html() }).render({ data: AuthChannels });
                            $("#nosec_div").append(html);
                            $(".js_bind_wrap").unbind("click");
                            $(".js_bind_wrap").click(function () {
                                newGoToPage(CreateWholeUrl("/BindCar/AddBindCar?plate=" + plateNo));
                            });
                            //$(".dz_order_payresult").removeClass("dz_order_payresult");
                            //$(".js_bind_wrap").fadeIn(3000);
                            //$(".js_bind_wrap").slideDown(500);
                            $(".js_bind_wrap").show();
                            //$(".js_bind_wrap").addClass("bindfree_move");
                            //$(".js_bind_wrap").removeClass("dis_none");
                        }
                    }
                }
            });
        }
    },
    stateShow: function (state, FailReason, tip, hasBtn) {
        if (state) {
            payresult.bindCarContent();
            //缴费成功，开发票处理
            if (orderPrice > 0) {
                payresult.getInvocieSet();
                //$(".js_invoice").show();
            }

            $(".pay_result").text("缴费成功");
            $(".success").show();
            $(".fail").hide();

            var order = { ID: orderDetail.ID, UID: uid, FeeID: orderDetail.FeeID, PlateNo: orderDetail.PlateNo, OrderPrice: orderDetail.OrderPrice, ParkOrderStatus: 3, PayChannel: orderDetail.PayChannel, ID: orderDetail.ID, EntryTime: orderDetail.EntryTime, CreateTime: orderDetail.CreateTime, FeeAttachID: orderDetail.FeeAttachID, ThirdParkCode: orderDetail.ThirdParkCode, OrderTradeNo: orderTradeNo };
            applyInvoice.init(order);
            evaluateOrder.init(order);

            GaPageInit("payment completed", "缴费成功");//ga插码
        }
        else {

            $(".pay_result").text("支付失败");
            $(".pay_reson").text(FailReason);
            var tipStr = tip || "";
            if (tip != "") {
                $(".js_tip").find("p").text(tip).end().show();
            } else {
                $(".js_tip").hide();
            }
            if (hasBtn) {
                $(".js_btn_fail").show();
            } else {
                $(".js_btn_fail").hide();
            }
            $(".success").hide();
            $(".fail").show();

            GaPageInit("Payment failed", "缴费失败");//ga插码
        }
    },
    initData: function (res) {
        orderDetail = res.d;
        orderTradeNo = res.d.OrderTradeNo;
        orderPrice = res.d.OrderPrice;
        //payChannel = res.d.PayChannel;
        //FeeID = res.d.FeeID;
        //EntryTime = res.d.EntryTime;
        //CreateTime = res.d.CreateTime;
        $(".parkname").text(res.d.ParkName);
        //  $(".parkingfee").text(parseFloat(res.d.ParkingFee / 100.0).toFixedNew(2) + '元');
        $(".orderprice").text(parseFloat(res.d.OrderPrice / 100.0).toFixedNew(2));
        var deduction = res.d.ParkingFee - res.d.OrderPrice;
        $(".deduction").text("-" + parseFloat(deduction / 100.0).toFixedNew(2) + '元');

        if (deduction != 0) {
            //   $(".parkingfee").show();
            $(".dedudiv").show();
        }

        $(".delaytime").text(res.d.DelayTime + '分钟内');
        $(".cusword a").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel).attr("data-telList", res.d.ParkTel);

        //res.d.OrderStatus = false;

        plateNo = res.d.PlateNo;
        //成功
        if (res.d.OrderStatus) {
            payresult.stateShow(res.d.OrderStatus, res.d.FailReason);

            //缴费成功，再次查费，记录信息
            payresult.getParkFee(res.d);
        }
        //if (res.d.OrderStatus == true) {
        //    $(".pay_result").text("订单完成");
        //    $(".success").show();
        //    $(".fail").hide();

        //    GaPageInit("payment completed", "订单完成");//ga插码
        //}
        //else {

        //    $(".pay_result").text("支付失败");
        //    $(".pay_reson").text(res.d.FailReason);
        //    //if (res.d.FailReason == "失败原因") {
        //    //    $(".pay_reson_detail").text("，如有疑问请联系车场或商场服务台");
        //    //} else {
        //    //    $(".pay_reson_detail").text("，您本次支付的金额将在2个小时退回，请点击下方按钮继续缴费");
        //    //}
        //    $(".success").hide();
        //    $(".fail").show();

        //    GaPageInit("Payment failed", "缴费失败");//ga插码
        //}
        parkid = res.d.ParkID;

        payresult.getCarLocation();
        payresult.clickBtn(res);
    },
    carLocationUrl: "",
    //获取车位号
    getCarLocation: function () {
        var postData = {
            ParkID: parkid
        }
        invokeAPI($SiteDomain_API + "Park/ParkBaseInfo", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var parkdata = res.d;

                    //zh_test
                    //if (true) {
                    if (parkdata != null && parkdata.IsShowParkLocation) {
                        carLocationUrl = parkdata.CarLocationUrl;
                        //console.log(carList);

                        //console.log(carList[i].PlateNo);

                        var postData = {
                            MallID: $mid,
                            ParkID: parkid,
                            PlateNo: plateNo,
                            pageIndex: 1,
                            pageSize: 5
                        };
                        invokeAPI($SiteDomain_API + "Park/GetCarLocationNotCheck", postData, {
                            successCallback: function (res) {
                                //console.log(res != null);
                                if (res != null && res.d != null && res.d.length > 0) {
                                    var data = res.d[0];
                                    if (data.SpaceNo != null) {
                                        if ($("#icon-ass").length == 0) {
                                            var svgHtml = '';
                                            svgHtml += '<svg aria-hidden="true" style="position: absolute; width: 0; height: 0; overflow: hidden;" version="1.1" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">';
                                            svgHtml += '<symbol id="icon-ass" viewBox="0 0 32 32">';
                                            svgHtml += '<path d="M32 0l-32 10.909 16 5.031 5.091 16.060 10.909-32z"></path>';
                                            svgHtml += '</symbol>';
                                            svgHtml += '</svg>';
                                            $(".wrap").append(svgHtml);
                                        }
                                        var floor = data.FloorName != null && data.FloorName.length > 0 ? data.FloorName + " " : "";
                                        var area = data.Area != null && data.Area.length > 0 ? data.Area + " " : "";
                                        $("#spaceno").text(floor + area + data.SpaceNo);
                                        $(".carLocation").show();
                                    }
                                }
                            },
                            errorCallback: function (res) {
                            }
                        }, 1);
                    }
                    //zh_test
                    //$("#spaceno").text("B1 E 2000");
                    //$(".carLocation").show();
                }
                else {
                    //错误页
                }
            },
            errorCallback: function (res) {

            }
        }, 1);

    },

    getInvocieSet: function () {
        var self = this;
        var postData = {
            MallID: $mid
        };

        invokeAPI($SiteDomain_API + ("Invoice/InvoiceSet"), postData, {
            successCallback: function (res) {
                console.log(res);
                if (res.m == 1 && res.d != null && res.d.InvoiceType != null) {
                    if (res.d.InvoiceType == 1) {
                        IsPark = res.d.IsParkInvoice;
                        $(".js_invoice").show();
                        //gotoInvoiceCenter();
                    }
                }
            },
            errorCallback: function (res) {
                console.log(res);
            }
        });
    },
    gotoInvoiceCenter: function () {
        var self = this;

        if (self.loading) {
            return;
        }
        self.loading = true;

        var orderIds = [];
        orderIds.push(orderid);
        if (orderIds.length == 0) { return; }
        var returnUrl = $SiteDomain + '/' + $mid + '/Order/List?pid=' + parkid;
        var postData = {
            MallID: $mid,
            OrderIDs: orderIds,
            ReturnUrl: returnUrl,
            UID: uid,
            UUID: getLightUID()
        };
        if (IsPark == 1) {
            var pkids = [];
            pkids.push(parkid);
            postData = {
                MallID: $mid,
                OrderIDs: orderIds,
                ReturnUrl: returnUrl,
                UID: uid,
                IsPark: IsPark,
                PkIds: pkids,
                UUID: getLightUID()
            }
        }
        invokeAPI($SiteDomain_API + ("Invoice/ApplyIC"), postData, {
            successCallback: function (res) {
                self.loading = false;
                if (res != null && res.d != null) {
                    if (!util.isNullOrEmpty(res.d.ReturnUrl)) {
                        newGoToPage(res.d.ReturnUrl);
                        return;
                    }
                    else if (!util.isNullOrEmpty(res.d.InvoiceOrderNo)) {
                        newGoToPage($SiteDomain_Invoice_Center + '/' + $mid + "/Invoice/Apply?orderno=" + res.d.InvoiceOrderNo);
                        return;
                    }
                }
            },
            errorCallback: function (res) {
                self.loading = false;

                if (res.m == 320) {
                    newGoToPage(getLoginParam("缴费结果"));
                    return false;
                };

                ui_ctrl.mcAlert(res.e, "开票申请失败", function () {
                    return;
                }, "确认");
                $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
            }
        });
    },
    clickBtn: function (res) {
        //返回停车首页
        $(".parkhomeindex").click(function () {
            newGoToPage(CreateWholeUrl("/Home/Index"));
        });
        //再试一次
        $(".tryagain").click(function () {
            newGoToPage(CreateWholeUrl("/ParkFee/FeeDetails?pid=" + parkid + "&plate=" + res.d.PlateNo + "&barcode=" + res.d.Barcode));
        });
        //订单详情
        $(".orderdetial").click(function () {
            newGoToPage(CreateWholeUrl("/Order/Details?orderid=" + orderid + "&pid=" + parkid));
        });

        //开发票
        $(".js_invoice").click(function () {
            payresult.gotoInvoiceCenter();
        });

        //车位信息跳转
        $(".carLocation").click(function () {
            var url = carLocationUrl;
            //zh_test
            //url = "http://www.baidu.com?plateNo={0}";
            if (url != null && url != "") {
                url = url.replace("{0}", plateNo)
                newGoToPage(url);
            }
        });
    },

    recommend: function () {
        var postData = {
            RefID: 0,
            MallID: $mid,
            ModuleID: 2,    //车场
            SubModuleID: 21 //车场缴费详情
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    var html = new EJS({ text: $("#shopRecommend").html() }).render({ recommend: res.d });
                    $("#div_Recommend").append(html);
                    $("#div_Recommend").show();
                }
            }
        });
    },
    loadingMoveShow: function () {
        $(".p_tip em").text("提示：关闭页面后可在缴费中查看结果");
        $(".p_searpop1 .p_name").text("正在获取支付结果");
        $(".mask").show();
        $(".p_searpop1").show();
    },
    loadingMoveShow_Next: function (DelayTime) {
        setTimeout(function () {
            console.log("提示：请在缴费后" + DelayTime + "分钟内离场")
            $(".p_tip em").text("提示：请在缴费后" + DelayTime + "分钟内离场");
        }, 3000);
        setTimeout(function () {
            console.log("正在完成缴费")
            $(".p_searpop1 .p_name").text("正在完成缴费");
        }, 2000);
        setTimeout(function () {
            console.log("正在通知停车场结果")
            $(".p_searpop1 .p_name").text("正在通知停车场结果");
        }, 5000);
    },
    loadingMoveHide: function () {
        $(".mask").hide();
        $(".p_searpop1").hide();
    },
    GetPayCenter: function () {
        isGetPay = true;
        //orderTradeNo = "tde_park0_133F0201007010010811";
        var postData = {
            OrderTradeNo: orderTradeNo
        };
        invokeAPI($SiteDomain_API + "ParkFee/GetPayCenterOrderState", postData, {
            // timeout: 2000,
            successCallback: function (res) {
                console.log("GetPayCenter", res);
                if (res != null && res.d != null) {
                    if (res.d.PayOrderState == 3 || res.d.PayOrderState == 5) {
                        clearInterval(payCenterInterval);
                        payresult.stateShow(true, "");
                        ui_ctrl.hideLoading(); $('div.mask').hide();
                        payresult.loadingMoveHide();
                        isSuc = true;
                        return;
                    }
                }
                payCenterCount--;
                isGetPay = false;
            },
            errorCallback: function (res) {
                console.log("errorCallback", res);
                if (res.d.ExternCallStatus != 2) {
                    payCenterCount--;
                    if (res.d.ExternCallStatus != -1) {
                        clearInterval(payCenterInterval);
                        if (res.d.ExternCallStatus == 1) {
                            payresult.stateShow(true, "");
                        } else {
                            var reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台";
                            var tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                            payresult.stateShow(false, reasonStr, tipStr, true);
                        }
                        ui_ctrl.hideLoading(); $('div.mask').hide();
                        payresult.loadingMoveHide();
                        isSuc = true;
                    }
                } else if (res.d.ParkOrderStatus != 1 && res.d.ParkOrderStatus != 0) {
                    clearInterval(payCenterInterval);
                    payresult.loadingMoveHide();
                    switch (res.d.ParkOrderStatus) {
                        case 2:
                        case 3:
                            payresult.stateShow(true, "");
                            break;
                        case 4:
                            var reasonStr = "抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台";
                            var tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                            payresult.stateShow(false, reasonStr, tipStr, true);
                            break;
                    }
                    isSuc = true;
                }
                isGetPay = false;
            },
            showLoadingFun: function () { },
            hideLoadingFun: function () { }
        }, 1);
    },
    HandleFail: function () {
        var reasonStr = "抱歉，支付结果查询失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台";
        var tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
        var postData = {
            OrderTradeNo: orderTradeNo
        };
        invokeAPI($SiteDomain_API + "ParkFee/HandleFail", postData, {
            successCallback: function (res) {
                payresult.stateShow(false, reasonStr, tipStr, false);
                ui_ctrl.hideLoading(); $('div.mask').hide();
                payresult.loadingMoveHide();
            },
            errorCallback: function () {
                payresult.stateShow(false, reasonStr, tipStr, false); ui_ctrl.hideLoading(); $('div.mask').hide(); payresult.loadingMoveHide();
            },
            showLoadingFun: function () { },
            hideLoadingFun: function () { }
        }, 1);
    },
    OpenGetPay: function () {
        clearInterval(payCenterInterval);
        payCenterInterval = setInterval(function () {
            if (!isGetPay && payCenterCount > 0 && !isSuc) {
                payresult.GetPayCenter();
                return;
            }
            if (payCenterCount < 1) {//失败
                clearInterval(payCenterInterval);
                payresult.HandleFail();
            }
        }, payCenterTime);
    },
    //商场简介
    detail: function (callback) {

        payresult.loadingMoveShow();

        var postData = {
            MallID: $mid,
            OrderID: orderid
        };

        var trycount = 5; // 尝试次数
        var that = this;
        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetailV3", postData, {
            successCallback: function (res) {
                console.log(res);
                //payresult.OpenGetPay();
                if (res != null && res.d != null) {
                    payresult.loadingMoveShow_Next(res.d.DelayTime);
                    that.initData(res);
                    if (((res.d.PayChannel == "线上缴费" && (res.d.ParkOrderStatus == 4 || res.d.ParkOrderStatus == 3))
                        || ((res.d.PayChannel == "无感停车" || res.d.PayChannel == "线下缴费") && res.d.ParkOrderStatus == 3))) {
                        //$(".carPark-container").show();
                        if (res.d.ParkOrderStatus == 4) {
                            var reasonStr = "抱歉，订单已超时关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台";
                            var tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                            var hasBtnBool = true;
                            if (res.d.ExternCallStatus == 0) {
                                var reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台";
                                var tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                            } else if (res.d.ExternCallStatus == -1 && (res.d.PayOrderID == null || res.d.PayOrderID == "")) {
                                reasonStr = "抱歉，支付下单失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台";
                                tipStr = "";
                                hasBtnBool = false;
                            }
                            payresult.stateShow(false, reasonStr, tipStr, hasBtnBool);
                        }
                        payresult.loadingMoveHide();
                    } else {
                        payresult.OpenGetPay();
                        $('#loadon').css('z-index', '100');
                        ui_ctrl.showLoading("进行中..."); $('div.mask').show();
                        //retry();
                    }
                }
            },
            errorCallback: function (res) {
                console.log('test', res)
                if (res != null && res.m == 1124) {
                    var content = decodeURIComponent(res.e || "");
                    var temp = content.replace(/<\/?.+?>/g, "");
                    var message = temp.replace(/ /g, "");
                    newGoToPage(CreateWholeUrl("/Error/Error?msg=" + message));
                }
            }
        }, 1);

        function retry() {
            timer = setInterval(function () {
                clearInterval(timer);
                invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetailV3", postData, {
                    successCallback: function (res) {
                        if (res != null && res.d != null) {
                            trycount--;
                            that.initData(res);
                            if ((!(res.d.PayTime == null || res.d.PayTime == '') && (res.d.PayChannel == "线上缴费" && (res.d.ParkOrderStatus == 4 || res.d.ParkOrderStatus == 3))
                                || ((res.d.PayChannel == "无感停车" || res.d.PayChannel == "线下缴费") && res.d.ParkOrderStatus == 3)) || trycount < 1) {
                                // $(".carPark-container").show();
                                ui_ctrl.hideLoading(); $('div.mask').hide();
                            } else {
                                retry();
                            }
                        }
                    },
                    showLoadingFun: function () { },
                    hideLoadingFun: function () { ui_ctrl.showLoading("进行中..."); $('div.mask').show(); }
                }, 1);
            }, 1500);
        }
    },
    //查费
    getParkFee: function (d, callback) {
        var postData = {
            MallID: $mid,
            ParkID: d.ParkID,
            UID: uid,
            PlateNo: d.PlateNo,
            Barcode: "",
            FreeMinutes: 0,
            FreeAmount: 0
        };
        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeV3", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.ParkingFee > 0) {

                    var postData = {
                        MallID: $mid,
                        ParkID: res.d.ParkID,
                        PlateNo: res.d.PlateNo,
                        PayedOrderPrice: d.OrderPrice,
                        PayedTime: d.CreateTime,
                        TotalFee: res.d.ParkingTotalFee,
                        ParkingFee: res.d.ParkingFee,
                        FreeAmount: res.d.FreeAmount,

                    };//记录数据信息
                    invokeAPI($SiteDomain_API + "ParkFee/AddParkingFeeDataAfterPayed", postData, {
                        successCallback: function (res) {
                        },
                        errorCallback: function (res) {
                        }
                    });

                }
            },
            errorCallback: function (res) {
            }
        });
    },
}