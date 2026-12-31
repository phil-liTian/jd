//专门存的是定制的JS


//定制1，在下面mallidlist中，定制的优惠列表11和12互斥,表现为11的券选中时自动取消掉12的券

var mallidList = [];
var xincheng_stack = 11;//11为可叠加券
var xincheng_unstack = 12;//12为不可叠加券

if ($SiteDomain.indexOf("m-t") < 0) {
    //正式环境
    //正式ID
    mallidList = [];
    //mallidList = ["10653", "10654", "10656", "10658", "10673", "10675", "10677", "10679", "10681", "10683", "10685", "10687", "10690", "10692", "10694", "10696", "10698", "10700", "10702", "10704", "10706", "10708", "10710", "10733", "10735", "10737", "10739", "10741", "10752", "10754", "10760", "10797", "10799", "10801", "10803", "10805", "10807", "10809", "10811", "10813", "10815", "10817", "10866", "11106", "11003", "11000", "10997", "10995", "10993", "10991", "10989", "10987", "10985", "10983", "10981", "10979", "10977", "10975", "10973", "10971", "10969", "10967", "10965", "10963", "10961", "10811"];
    xincheng_stack = 11;//11为可叠加券
    xincheng_unstack = 12;//12为不可叠加券
}
else {
    //测试环境
    //测试ID
    mallidList = ["10070"];
    xincheng_stack = 15;//测试中15为可叠加券
    xincheng_unstack = 14;//14为不可叠加券
}

if ($.inArray($mid, mallidList) >= 0) {

    //可叠加券,多选
    $("body").on("click", "div[data-orderrecord=" + xincheng_stack + "]", function () {
        if (!$(this).hasClass("cur")) {
            $("div[data-orderrecord=" + xincheng_unstack + "] span").removeClass("cur");
            $("div[data-orderrecord=" + xincheng_unstack + "].js_itemSelect").siblings(".js_itemlist_check").find(".Name_label").show();
            $("div[data-orderrecord=" + xincheng_unstack + "].js_itemSelect").remove();
        }
    });

    //不可叠加券,单选
    $("body").on("click", "div[data-orderrecord=" + xincheng_unstack + "].bar", function () {
        $("div[data-orderrecord=" + xincheng_stack + "]").removeClass("cur");
        $("div[data-orderrecord=" + xincheng_stack + "].js_itemSelect").siblings(".js_itemlist_check").find(".Name_label").show();
        $("div[data-orderrecord=" + xincheng_stack + "].js_itemSelect").remove();
    });
}

//开发票
var testMall = util.getQueryString("testMall");
var applyInvoice = {
    init: function (order) {
        if ($SiteDomain.indexOf("m-t") < 0) {
            //正式环境
            applyInvoice.huijuInit(order);
            applyInvoice.dnyygcInit(order);
            applyInvoice.sanlitunInit(order);
            applyInvoice.tiananyunguInit(order);
        }
        else {
            //测试环境
            if (testMall != "" && testMall != undefined) {
                eval("applyInvoice." + testMall + "(order);");
            }
            else {
                applyInvoice.sanlitunInit(order);
            }
        }
    },
    //  天安云谷
    tiananyunguInit: function (order) {
        if (order == null)
            return;
        var mallids = [];
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
            if ($SiteDomain.indexOf("m-t") < 0) {
                //正式环境
                mallids = ["11108"];
            }
            else {
                //测试环境
                mallids = ["10069"];
            }
            if ($.inArray($mid, mallids) >= 0) {
                //申请发票
                $("#applyInvoice").show();
                var price = parseFloat(order.OrderPrice / 100.0).toFixedNew(2);
                var tickettime = order.CreateTime.split(' ')[0].replace(/-/g, '');
                var url = 'https://m-t.mallcoo.cn/a/custom/' + $mid + '/InvoiceOver/Invoice/?shopcode=0000&ordernumber=' + order.OrderTradeNo + '&amount=' + price + '&tickettime=' + tickettime;
                $("#applyInvoice").attr("href", url);
            }
        }
    },
    //荟聚
    huijuInit: function (order) {
        if (order == null)
            return;
        var mallids = [];
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
            if ($SiteDomain.indexOf("m-t") < 0) {
                //正式环境
                mallids = ["10228", "10229"];
            }
            else {
                //测试环境
                mallids = ["10069", "10070", "10228"];
            }
            if ($.inArray($mid, mallids) >= 0) {
                //申请发票
                $("#applyInvoice").show();
                var plateNo = encodeURI(order.PlateNo);
                var price = parseFloat(order.OrderPrice / 100.0).toFixedNew(2);
                var sign = md5(order.FeeID + order.PlateNo + price)
                $("#applyInvoice").attr("href", "http://einvwx.livat.cn:21433/Invoice_Request.aspx?ddh=" + order.FeeID + "&cph=" + plateNo + "&je=" + price + "&sign=" + sign);
            }
        }
    },
    //大宁音乐广场
    dnyygcInit: function (order) {
        if (order == null)
            return;
        var mallids = [];
        var domain = "";
        var url = "";
        var bm = "";//url编码
        var tax = "";//税号
        var BillingPointCode = "";//开票点
        var des = "";//3des
        var cc = "";//商品编码（固定）

        var createDate = new Date(order.CreateTime.replace(/\-/g, "\/"));
        var nowDate = new Date();
        nowDate.setDate(nowDate.getDate() - 30);//30天之内的可以申请
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车") && createDate >= nowDate) {
            if ($SiteDomain.indexOf("m-t") < 0) {
                //正式环境
                mallids = ["10046", "10045"];
                domain = "//m.mallcoo.cn/a/parking/" + $mid;
                url = encodeURIComponent("http://fw1.shdzfp.com:9010/pdf/proUrl");
                bm = "Wn8cN0";
                tax = "91310106053035506Y";
                BillingPointCode = "kpdl";
                des = "Kq6bW45KGvPTc4NEcC5o77L3";
                cc = "30405020202";
            }
            else {
                //测试环境
                mallids = ["10069", "10070", "10046"];
                domain = "//m-t.mallcoo.cn/a/parking/" + $mid;
                //url = encodeURIComponent("http://fw1.shdzfp.com:9007/app/pdf/proUrl");
                //bm = "000057";
                //tax = "310101000000090";
                //BillingPointCode = "kpd1";
                //des = "bDo4Vs6uBMpJfjwVUdCiSw==";
                //cc = "1000";
                url = encodeURIComponent("http://fw1.shdzfp.com:9010/pdf/proUrl");
                bm = "Wn8cN0";
                tax = "91310106053035506Y";
                BillingPointCode = "kpdl";
                des = "Kq6bW45KGvPTc4NEcC5o77L3";
                cc = "30405020202";
            }
            if ($.inArray($mid, mallids) >= 0) {

                //var postData = {
                //    url: url,//url地址（固定）
                //    bm: "000057",//url编码（固定）
                //    t: "310101000000090",//税号（固定）
                //    bpc: "kpd1",//开票点（固定）
                //    s: "bDo4Vs6uBMpJfjwVUdCiSw==",//3des加密秘钥（固定）
                //    cc: "1000",//商品编码（固定）
                //    m: order.OrderPrice,//金额
                //    p: encodeURI(order.PlateNo),//车牌
                //};
                var getUrl = domain + "/Invoice/GetKPUrl?url=" + url + "&bm=" + bm + "&t=" + tax + "&bpc=" + BillingPointCode + "&s=" + encodeURIComponent(des) + "&cc=" + cc + "&m=" + order.OrderPrice + "&p=" + encodeURI(order.PlateNo) + "&oid=" + order.ID + "&et=" + order.EntryTime;
                invokeAPI(getUrl, {}, {
                    //invokeAPI("GetKPUrl",postData, {
                    method: "GET",
                    successCallback: function (res) {
                        console.log(res);
                        if (res != null && res != "") {
                            //申请发票
                            $("#applyInvoice").show();
                            $("#applyInvoice").attr("href", res.d);
                            console.log(res.mw);
                        }
                        else {
                            //错误页
                        }
                    },
                    errorCallback: function (res) {
                        console.log("error " + res);
                    }
                }, 1);
            }
        }
    },
    //三里屯
    sanlitunInit: function (order) {
        if (order == null)
            return;
        var mallids = [];
        var url = "";
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
            if ($SiteDomain.indexOf("m-t") < 0) {
                //正式环境
                mallids = ["11124", "11125"];
                //url = ("https://open.tingjiandan.com/tcapi_web/invoice/scanDispatch?invoiceChannel=taiguli&parkCode={0}&orderId={1}");
                url = ("https://yun.cstparking.com/tgls/Home/WOA?invoiceChannel=taiguli&parkCode={0}&orderId={1}");
            }
            else {
                //测试环境
                mallids = ["10069", "10070", "11124", "10008"];
                //url = ("https://prep.tingjiandan.com/tcapi_web/invoice/scanDispatch?invoiceChannel=taiguli&parkCode={0}&orderId={1}");
                url = ("https://yun.cstparking.com/tgls/Home/WOA?invoiceChannel=taiguli&parkCode={0}&orderId={1}");
            }
            if ($.inArray($mid, mallids) >= 0) {
                if (order.ThirdParkCode == "100111252") {
                    order.ThirdParkCode = 'eb9b6c3dd6984643a9fe97c0be4de4c1';
                } else if (order.ThirdParkCode == "100111251") {
                    order.ThirdParkCode = 'ac798f5f2de945949c318ccf95eb1d0b';
                }
                //申请发票
                $("#applyInvoice").show();
                $("#applyInvoice").attr("href", url.replace("{0}", order.ThirdParkCode).replace("{1}", order.FeeAttachID));
                //var tickettime = order.CreateTime.split(' ')[0].replace(/-/g, '');
                //$("#applyInvoice").attr("href", url.replace("{0}", tickettime).replace("{1}", order.FeeID));
            }
        }
    },
}


var evaluateOrder = {
    init: function (order) {
        if ($SiteDomain.indexOf("m-t") < 0) {
            //正式环境
            evaluateOrder.longforInit(order);
        }
        else {
            //测试环境
            if (testMall != "" && testMall != undefined) {
                eval("evaluateOrder." + testMall + "(order);");
            }
            else {
                evaluateOrder.longforInit(order);
            }
        }
    },

    longforInit: function (order) {
        if (order == null)
            return;
        var mallids = [];
        var nowDate = new Date();
        var appId = "5cbfcd1cb4ddf01d24faaea9";
        var gotoUrl = "";
        var bizId = order.ID;
        var classifyId = "1";
        var projectId = "";
        var userId = order.UID;
        var time = nowDate.getTime();

        var sign = "";

        //金额大于0 交易成功 线上 or 无感
        if (order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
            if ($SiteDomain.indexOf("m-t") < 0) {
                //正式环境
                mallids = ["10534", "10548"];
                if ($mid == "10534") {
                    projectId = "35AF4498-B2C2-E211-B6D5-005056AD02C3";
                } else if ($mid == "10548") {
                    projectId = "BB48FBA4-295C-E311-8D79-0050568001F7";
                }
                sign = md5(appId + bizId + classifyId + projectId + time) + time;
                gotoUrl = "https://c2evaluation.longfor.com/h5.html?appId=" + appId + "&bizId=" + bizId + "&classifyId=" + classifyId + "&projectId=" + projectId + "&userId=" + userId + "&sign=" + sign;
            }
            else {
                //测试环境
                mallids = ["10069", "10070", "10008"];
                if ($mid == "10008") {
                    projectId = "35AF4498-B2C2-E211-B6D5-005056AD02C3";
                } else if ($mid == "10070") {
                    projectId = "BB48FBA4-295C-E311-8D79-0050568001F7";
                }
                sign = md5(appId + bizId + classifyId + projectId + time) + time;
                gotoUrl = "https://evaluationtest.longfor.com/h5.html?appId=" + appId + "&bizId=" + bizId + "&classifyId=" + classifyId + "&projectId=" + projectId + "&userId=" + userId + "&sign=" + sign;
            }
            if ($.inArray($mid, mallids) >= 0) {
                $("#evaluateOrder").show();
                $("#evaluateOrder").attr("href", gotoUrl);
            }
        }
    }
}

var customDiscount = {
    init: function () {
        customDiscount.tghInit();
    },
    //太古汇会员消费权益，券抵扣 （互斥）
    tghInit: function () {
        var mallids = [];
        if ($SiteDomain.indexOf("m-t") < 0) {
            //正式环境
            mallids = ["11132", "11131"];
        }
        else {
            //测试环境
            mallids = ["10069", "10070", "10008"];
        }
        if ($.inArray($mid, mallids) >= 0) {

            customDiscount.handle(11, 12);
            console.log("tgh handle");
        }
    },
    handle: function (stack, unstack) {
        //单选
        $("body").on("click", "div[data-orderrecord=" + stack + "]", function () {
            if ($("div[data-orderrecord=" + unstack + "]").hasClass("cur")) {
                $("div[data-orderrecord=" + unstack + "]").removeClass("cur");
            }
        });
        //单选
        $("body").on("click", "div[data-orderrecord=" + unstack + "]", function () {
            if ($("div[data-orderrecord=" + stack + "]").hasClass("cur")) {
                $("div[data-orderrecord=" + stack + "]").removeClass("cur");
            }
        });
    }
}
//customDiscount.init();