//订单id
var orderid = util.getQueryString("orderid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var details = {
    initData: function (res) {
        var deduAmount = parseFloat((res.d.ParkingFee - res.d.OrderPrice) / 100.0).toFixedNew(2);
        var resultMessage = "";

        //$(".marking").html('<span class="park">P</span>' + res.d.MallName + '停车场');
        $(".marking").html('<span class="park">P</span>' + res.d.ParkName);
        $(".orderprice").text(parseFloat(res.d.OrderPrice / 100.0).toFixedNew(2));
        if (res.d.PlateNo == "") {
            $(".plateno label").text("小票号");
            $(".plateno div").text(res.d.Barcode);
        }
        else {
            $(".plateno div").text(res.d.PlateNo);
        }

        $(".totalparkfee div").text(parseFloat(res.d.ParkingTotalFeeOrigin / 100.0).toFixedNew(2) + "元");
        $(".paidparkfee div").text("" + parseFloat(res.d.PaidAmount / 100.0).toFixedNew(2) + "元");
        $(".entrytime div").text(res.d.EntryTime);
        $(".parkingminutes div").text(res.d.ParkingMinutes);
        if (res.d.ExitTime != "") {
            $(".exittime div").text(res.d.ExitTime);
            $(".exittime").show();
        }
        $(".createtime div").text(res.d.CreateTime);
        $(".paytime div").text(res.d.PayTime);
        $(".paytype div").text(res.d.PayChannel);
        $(".payChannel div").text(res.d.PayType);

        //优惠
        details.initDiscount(res.d.RightsModelList);

        $('.otheroffers div').text((res.d.ThirdPrivilegeTimeOffset > 0 ? revert(res.d.ThirdPrivilegeTimeOffset) : parseFloat(res.d.ThirdPrivilegeAmountOffset / 100.0).toFixedNew(2) + "元"));
        $('.mallallowance div').text("" + (res.d.MallTimeOffset > 0 ? revert(res.d.MallTimeOffset) : parseFloat(res.d.MallAllowanceAmount / 100.0).toFixedNew(2) + "元"));
        $('.memberrights div').text((res.d.MemberRightTimeOffset > 0 ? revert(res.d.MemberRightTimeOffset) : parseFloat(res.d.MemberRightAmountOffset / 100.0).toFixedNew(2) + "元"));
        $('.coupons div').text("" + (res.d.CouponTimeOffset > 0 ? revert(res.d.CouponTimeOffset) : parseFloat(res.d.CouponAmountOffset / 100.0).toFixedNew(2) + "元"));
        $('.bonus div').text("" + (res.d.BonusTimeOffset > 0 ? revert(res.d.BonusTimeOffset) : parseFloat(res.d.BonusAmountOffset / 100.0).toFixedNew(2) + "元"));


        $('.deduamount div').text("" + deduAmount + "元");

        $(".resultMessage").removeClass("f-green f-red f-blue");
        switch (res.d.ParkOrderStatus) {
            case 1://待支付
                resultMessage = "未支付";
                $(".resultMessage").addClass("f-blue");
                break;
            case 2://已支付
                $(".resultMessage").addClass("f-blue");
                resultMessage = "已支付";
                break;
            case 3://退款中
                $(".resultMessage").addClass("f-green");
                resultMessage = "交易成功";
                break;
            case 4://已退款
                resultMessage = "交易失败";
                $(".resultMessage").addClass("f-red");
                switch (res.d.ParkRefundStatus) {
                    case 0://无需退款
                        //resultMessage += '<em class="f-color999">(无需退款)</em>';
                        break;
                    case 1://退款中
                        resultMessage += '<em class="f-color999">(退款中)</em>';
                        break;
                    case 2://已退款
                        resultMessage += '<em class="f-color999">(已退款)</em>';
                        break;
                    case 3://退款失败
                        resultMessage += '<em class=f-color999">(退款失败)</em>';
                        break;
                    case 5://已申请退款
                        resultMessage += '<em class=f-color999">(已申请退款)</em>';
                        break;
                    default:
                        break;
                }
                break;
            default:
                break;
        }
        $(".resultMessage").html(resultMessage);

        if (res.d.PaidAmount > 0) {
            $(".totalparkfee").show();
            $(".paidparkfee").show();
        }
        if (res.d.MemberRightAmountOffset == 0 && res.d.MemberRightTimeOffset == 0)
            $('.memberrights').hide();
        if (res.d.ThirdPrivilegeAmountOffset == 0 && res.d.ThirdPrivilegeTimeOffset == 0)
            $('.otheroffers').hide();
        if (res.d.BonusAmountOffset == 0 && res.d.BonusTimeOffset == 0)
            $('.bonus').hide();
        if (res.d.CouponAmountOffset == 0 && res.d.CouponTimeOffset == 0)
            $('.coupons').hide();
        if (res.d.MallAllowanceAmount == 0 && res.d.MallTimeOffset == 0)
            $('.mallallowance').hide();
        if (deduAmount == 0)
            $('.deduamount').hide();

        applyInvoice.init(res.d);
        res.d.UID = details.uid;
        evaluateOrder.init(res.d);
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
    detail: function (uid) {
        details.uid = uid;
        var postData = {
            MallID: $mid,
            OrderID: orderid,
            UUID: getLightUID()
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetailV3", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res != null && res.d != null) {
                    //if ((!(res.d.PayTime == null || res.d.PayTime == '') && res.d.OrderStatus == true)) {
                    if ((res.d.PayChannel == "线上缴费" && (res.d.ParkOrderStatus == 4 || res.d.ParkOrderStatus == 3))
                        || ((res.d.PayChannel == "无感停车" || res.d.PayChannel == "线下缴费") && res.d.ParkOrderStatus == 3)) {
                        details.initData(res);
                    }
                }
                else {
                    //错误页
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
    },
}