/// <autosync enabled="true" />
/// <reference path="~/assets_v2/js/_references.js" />
/// <reference path="../data.js" />
/// <reference path="../app.js" />


;
(function ($) {
    //showOrder();

    var isTouchPad = (/hp-tablet/gi).test(navigator.appVersion);
    var ontouchstartSupported = 'ontouchstart' in window && !isTouchPad;
    var touchEvevtTag = ontouchstartSupported ? "tap" : "click";

    //function showOrder() {
    //    $('#divConfirm').show();
    //    $('#divInvoice').hide();
    //}
    //function hideOrder() {
    //    $('#divInvoice').show();
    //    $('#divConfirm').hide();
    //}

    //window.showOrder = showOrder;
    //window.hideOrder = hideOrder;
    ////支持物流
    //var hasDeliverTypeLogistics = true;

    //是否都支持自提
    var isAllStorePickup;

    //支持积分支付
    var isSupportPayTypeMemberPoint = null;
    window.payTypeDict = null;

    var userBonus = null;   //用户积分
    var totalPriceTemp;

    //获取订单信息
    function getOrderConfirm() {

        whenLength++;
        invokeAPIAsync("/Order/OrderConfirm", params, true, "get"
            , function (res) {
                if (res.m == 1) {
                    var htmlStr = '';
                    var isAllHasBonus = true;

                    isAllStorePickup = res.d.isAllSp;
                    shopGroup = {};
                    itemList = res.d.ol;
                    //商品列表
                    for (var i = 0; i < res.d.ol.length; i++) {
                        var item = res.d.ol[i];
                        if (!shopGroup.hasOwnProperty(item.sid)) {
                            shopGroup[item.sid] = {
                                sid: item.sid,
                                sName: item.sName,
                                totalPrice: 0,
                                totalBonus: 0,
                                totalQua: 0,
                                itemGroup: {},
                                allHasBonus: true           //商品都有兑换积分
                            };
                        }

                        var shop = shopGroup[item.sid];

                        if (item.b <= 0) {
                            shop.allHasBonus = false;
                            isAllHasBonus = false;
                            shop.totalBonus = 0;
                        }
                        if (shop.allHasBonus) {
                            shop.totalBonus += item.qua * parseFloat(item.b);
                        }

                        shop.totalPrice += item.qua * parseFloat(item.p);
                        shop.totalQua += item.qua;

                        //根据item聚合的sku
                        if (!shop.itemGroup.hasOwnProperty(item.iid)) {
                            shop.itemGroup[item.iid] = [];
                        }

                        shop.itemGroup[item.iid].push(i);
                    }


                    //配送方式
                    for (var i = 0; i < res.d.fl.length; i++) {
                        var freight = res.d.fl[i];
                        deliveryInfosForItem[freight.iid] = {};

                        for (var j = 0; j < freight.l.length; j++) {
                            deliveryInfosForItem[freight.iid][freight.l[j].tf] = freight.l[j];
                        }
                    }

                    //用户积分
                    if (!util.isNullOrEmpty(res.d.ub)) {
                        userBonus = res.d.ub;
                    }

                    //是否支持积分支付
                    isSupportPayTypeMemberPoint = isAllHasBonus;
                    initPayType();
                    htmlStr = shopGroupTemp.render({ shopGroup: shopGroup, orderList: itemList });
                    //$("#userAddressBox").after(htmlStr);
                    $("#shopGroupBox").html(htmlStr);

                    //控制该商品下面物流方式中的自提和物流是否显示出来
                    for (var i = 0; i < itemList.length; i++) {
                        //自提
                        if ($.inArray(1, itemList[i].dtl) == -1) {
                            $(".firstLi[data-itemid='" + itemList[i].iid + "']").hide();
                        }
                        //物流
                        if ($.inArray(2, itemList[i].dtl) == -1) {
                            $(".lastLi[data-itemid='" + itemList[i].iid + "']").hide();
                        }
                    }

                    //收货地址
                    if (res.d.addr) {
                        htmlStr = userAddressTemp.render(res.d.addr);
                        $("#userAddressBox .buyerInfoBox").html(htmlStr);
                        $("#userAddressBox .buyerInfoBox").attr("data-id", res.d.addr.id);
                    }
                    else {
                        //没有找到用户收货地址信息时，显示页面初始化时候的内容
                        var userAddressTempNull = new EJS({ text: $("#userAddressTempNull").html() }).render();;
                        $("#userAddressBox .buyerInfoBox").html(userAddressTempNull);
                        $("#userAddressBox .buyerInfoBox").attr("data-id", "");
                    }

                    //收货地址显示/隐藏
                    if (res.d.isOneExistsLogistics) {
                        $("#userAddressBox").show();
                    }
                    else {
                        $("#userAddressBox").hide();
                    }


                    //配送方式
                    $(".transportForm").each(function () {
                        var _this = $(this);

                        var _itemId = _this.attr("data-itemid");

                        var _transportForm = $(this).mobiscroll().list({
                            mode: "scroller",
                            display: "bottom",
                            lang: "zh",
                            showInput: false,
                            onSelect: function (id) {

                                var _shopId = _this.attr("data-shopid");

                                setDeliveryInfo(_shopId, _itemId, id);
                                params.deliveryTypes[_itemId] = id;

                                setOrderTotalInfo();
                                setOrderGroupTotalInfo(_shopId, _itemId, id);

                                //设置物流方式前面的红点选中
                                $(this).parent().prev().find("em").removeClass("current");
                                $(".lastLi[data-itemid='" + _itemId + "']").find("em").addClass("current");

                            }
                        });

                        $(".lastLi[data-itemid='" + _itemId + "']").bind(touchEvevtTag, function () {

                            var addrId = $("#userAddressBox .buyerInfoBox").attr("data-id") || "";
                            if (util.isNullOrEmpty(addrId)) {
                                dialog("请选择您的收货地址");
                            }
                            else {

                                //$(this).parent().find("em").removeClass("current");
                                //$(this).find("em").addClass("current");

                                var len = $(this).parent().parent().next().find("li[data-val]").length;
                                if (len > 0) {
                                    //setTimeout(function () {
                                    //    _transportForm.mobiscroll("show");
                                    //}, 100);

                                    setTimeout(function () {
                                        _transportForm.mobiscroll('show');
                                        var time = setInterval(function () {
                                            _transportForm.mobiscroll('position');
                                        }, 200);
                                        setTimeout(function () {
                                            clearInterval(time);
                                        }, 3000)
                                    }, 100);
                                }
                                else {
                                    dialog("不支持自提的商品，需要填写收货地址后选择物流配送方式");
                                }
                            }
                        });
                    });


                    setOrderTotalInfo();

                    $(".Confirm_btn").show();
                }
                else {
                    dialog(res.e, function () {
                        if (mallId == 46) {
                            homeUrl = "/MMall_v2/Home/IndexForShop?scode=tjjoycity_liangshiju";
                            window.location.href = homeUrl;
                        }
                        else {
                            app.backPage();
                        }
                    });

                }
            }, function (err) {
                dialog("加载失败，请重试");
            }, null, function () {
                whenLength--;
                if (whenLength == 0) {
                    $("#page").show();
                    hideLoading();
                }
            });
    }

    //设置物流信息
    function setDeliveryInfo(shopId, itemId, id, dom) {
        if (deliveryInfosForItem[itemId]) {
            var _deli = deliveryInfosForItem[itemId][id];
            var a = _deli.amount == 0 ? "免费" : "￥" + util.numFormat(_deli.amount, 2)
            //dom.prev().html(_deli.tfn + "(" + a + ")").attr("data-val", id);
            $(".lastLi[data-itemid='" + itemId + "']").find("span").eq(1).html("物流：" + _deli.tfn + "(" + a + ")").attr("data-val", id);
        }
    }

    //获取支付类型
    function getPayType() {
        whenLength++;
        invokeAPIAsync("/Pay/GetPayType", {
            datasource: _type
        }, true, "get"
            , function (res) {
                if (res.m == 1) {

                    payTypeDict = {};
                    for (var i = 0; i < res.d.length; i++) {
                        payTypeDict[res.d[i].pt] = res.d[i].pn;
                    }

                    initPayType();
                }
                else {
                    dialog(res.e);
                }
            }, function (err) {
                dialog("加载失败，请重试");
            }, null, function () {
                whenLength--;
                if (whenLength == 0) {
                    $("#page").show();
                    hideLoading();
                }
            });
    }

    //初始化支付方式
    function initPayType() {
        if (!payTypeDict || isSupportPayTypeMemberPoint == null) {
            return;
        }

        //支付方式
        var htmlStr = '';
        for (var k = 0; k < dataConfig.payTypeSort.length; k++) {
            var i = dataConfig.payTypeSort[k];

            //如果不支持积分支付且当前支付类别为积分支付，则跳过此支付类别
            if (!isSupportPayTypeMemberPoint && i == payTypeMemberPoint) {
                continue;
            }

            if (!payTypeDict.hasOwnProperty(i)) {
                continue;
            }

            //当前支付不是积分支付类别的时候，则需要此判断（积分支付类别的显示不考虑平台和浏览器类别）
            if (i != payTypeMemberPoint) {
                if (_type == 1 || _type == 2)//从APP中打开，则只显示支付宝或微信的APP支付
                {
                    if (i != 9 && i != 2) {
                        continue;
                    }
                }
                else {//从网站打开
                    //在微信浏览器打开，则只显示微信公众平台支付（Wap）
                    if (isFromMp == 'True') {
                        if (i != 8) {
                            continue;
                        }
                    } else {
                        //非微信内置浏览器打开，则只显示支付宝wap支付 
                        if (i != 10) {
                            continue;
                        }
                    }
                }
            }

            var ptName = payTypeDict[i];
            var className = "";
            if (dataConfig.payType[i]) {
                ptName = dataConfig.payType[i].name;
                className = dataConfig.payType[i].className;
            }
            if (i == payTypeMemberPoint) {
                ptName = ptName + (!util.isNullOrEmpty(userBonus) ? "(可用" + userBonus + "积分)" : "");
            }


            htmlStr += '<div class="payonline" data-paytype="' + i + '">' +
                            '<span class="' + className + '">' + ptName + '</span>' +
                            '<i class="choose-in"></i>' +
                       '</div>';

        }
        $("#payTypeBox").html(htmlStr);

        if (params.payType) {
            setPayType(params.payType);
        } else {
            for (var i in dataConfig.payType) {
                if (!dataConfig.payType.hasOwnProperty(i))
                    continue;
                if (dataConfig.payType[i].isDefault && payTypeDict.hasOwnProperty(i)) {
                    setPayType(i);
                }
            }
        }
    }
    var i = 0;

    //设置支付方式
    function setPayType(payType) {

        $("#payTypeBox").find("[data-paytype] .choose-in").removeClass("choose-in-cur");
        $("#payTypeBox").find("[data-paytype='" + payType + "'] .choose-in").addClass("choose-in-cur");
    }

    var totalPrice = 0;
    var totalBonus = 0;
    //设置订单金额小计
    function setOrderTotalInfo() {

        var canSubmit = true;
        totalPrice = 0;
        totalBonus = 0;
        var allHasBonus = true;
        var totalQuantity = 0;
        //总配送费用
        var del_Total = 0;
        for (var i in shopGroup) {
            if (!shopGroup.hasOwnProperty(i)) {
                continue;
            }

            //积分兑换
            if (allHasBonus && shopGroup[i].allHasBonus) {
                totalBonus += shopGroup[i].totalBonus;
            }
            else {
                allHasBonus = false;
                totalBonus = 0;
            }

            totalPrice += shopGroup[i].totalPrice;
            totalQuantity += shopGroup[i].totalQua;
        }

        //处理配送费用
        for (var i in deliveryInfosForItem) {

            var freightId = params.deliveryTypes[i];
            //选择了物流类型
            if (!util.isNullOrEmpty(freightId)) {
                try {
                    if (parseInt(freightId) === 0) {
                        totalPrice += 0;
                    }
                    else {
                        totalPrice += deliveryInfosForItem[i][freightId].amount;

                        del_Total += deliveryInfosForItem[i][freightId].amount;
                    }
                } catch (e) {
                    canSubmit = canSubmit && false;
                }
            }
            else canSubmit = canSubmit && false;
        }

        var htmlStr = totalPriceTemp.render({
            data: {
                b: totalBonus,
                q: totalQuantity,
                p: totalPrice,
                del_Total: del_Total
            }
        });
        $("#totalPriceTempBox").html(htmlStr);

        return canSubmit;
    }

    //设置商户集合订单价格小计
    function setOrderGroupTotalInfo(shopId, itemId, deliveryId) {

        var shop = shopGroup[shopId];
        var totalPriceGroup = 0;
        //该商户的所有商品总运费
        var del_Total = 0;
        for (var i in shop.itemGroup) {
            var itemG = shop.itemGroup[i];
            for (var j = 0; j < itemG.length; j++) {
                var index = itemG[j];
                var item = itemList[index];

                totalPriceGroup += item.qua * parseFloat(item.p);
            }

            if (i == itemId) {
                var del = deliveryInfosForItem[i][deliveryId];
                del_Total += del != null ? del.amount : 0;
                totalPriceGroup += del != null ? del.amount : 0;
            } else {
                var _temp = params.deliveryTypes[i]
                var del = deliveryInfosForItem[i][_temp];
                del_Total += del != null ? del.amount : 0;
                totalPriceGroup += del != null ? del.amount : 0;
            }
        }
        $("#shopGroup_" + shopId).find(".totlePrice").html("￥" + util.numFormat(totalPriceGroup, 2));
        if (del_Total > 0) {
            $("#shopGroup_" + shopId).find(".freight_money").html("（含运费￥" + util.numFormat(del_Total, 2) + "）");
        } else {
            $("#shopGroup_" + shopId).find(".freight_money").html("");
        }
    }

    var submitOrderFlag = false;
    //订单提交
    function submitOrder() {

        //让订单在提示错误信息后依然可以点击提交订单按钮
        //if (submitOrderFlag) {
        //    return;
        //}

        var data = {};
        var canSubmit = setOrderTotalInfo();
        if (!canSubmit) {
            dialog("请选择配送方式");
            return;
        }

        data.addrId = $("#userAddressBox .buyerInfoBox").attr("data-id") || "";
        data.shoppingCartIds = params.shoppingCartIdsStr;
        if (util.isNullOrEmpty(data.shoppingCartIds)) {
            data.shoppingCartIds = "";
        }
        data.invoiceTitleType = $("#invoiceType span").find("em.current").attr("data-val") || "";
        data.invoiceTitle = $("#itemInvoiceTitle .txt_com").val() || "";
        data.invoiceContent = $("#invoiceContent dd span").find("em.current").attr("data-val") || "";
        data.payType = $("#payTypeBox .choose-in-cur").parents("[data-paytype]").attr("data-paytype");

        //选购的商品
        var buyItems = [];
        _.each(itemList, function (ele, index, list) {
            var clientRemark = $("#clientRemark_" + ele.sid).val() || "";
            if (!params.deliveryTypes.hasOwnProperty(ele.iid)) {
                dialog("请选择配送方式");
                return;
            }
            //商家对应选择的配送方式
            buyItems.push({
                propertyValueIds: ele.proIds,
                productID: ele.iid,
                qiantity: ele.qua,
                clientRemark: clientRemark,
                transportFormType: params.deliveryTypes[ele.iid]
            });
        });

        if (!isAllStorePickup && util.isNullOrEmpty(data.addrId)) {

            dialog("请选择收货地址");
            return;
        }

        if (util.isNullOrEmpty(data.payType)) {

            dialog("请选择支付方式");
            return;
        }

        //积分支付
        if (data.payType == payTypeMemberPoint) {
            if (!util.isNullOrEmpty(userBonus) && userBonus < totalBonus) {

                dialog("积分不足");
                return;
            }
        }

        data.itemsStr = JSON.stringify(buyItems);

        data.guid = guid;

        submitOrderFlag = true;
        //提交
        invokeAPIAsync("/Order/OrderSubmit", data, true, "post"
            , function (res) {
                hideLoading();
                if (res.m == 1) {
                    submitOrderFlag = false;

                    goPay(res);
                }
                else {
                    dialog(res.e || "提交失败");
                    submitOrderFlag = false;
                }
            }, null, null, null);
    }

    function goPay(res) {
        var redirecturl = encodeURIComponent(domain + mallId + "/order/list");
        switch (res.d.PayType) {
            case payTypeMemberPoint://积分支付
                app.gotoPage("/Order/List");
                break;
            case payTypeWeixinPay://微信开放平台
                var payUrl = encodeURIComponent(SiteDomain + "Service/GetApi?_url=/Pay/GetPayToken&oid=" + res.d.OrderTradeID + "&pt=" + res.d.PayType + "&_token=" + _token + "&_mid=" + mallId + "&_uuid=" + _uuid + "&curl=" + redirecturl + "&murl=" + redirecturl);
                appNative.pay.weixinpay(payUrl, redirecturl);
                break;
            case mpPay://微信公众平台
                var strUrl = domain_lapp + "mmall_v2/pay/wxpay_v2?_mid=" + mallId + "&oid=" + res.d.OrderTradeID + "&orderNo=" + res.d.OrderTradeNo + "&price=" + res.d.Price;
                window.location.href = strUrl;
                break;
            case payTypeAliPayWap: //支付宝wap支付
                alipay.Pay(res.d.OrderTradeID, redirecturl, redirecturl);
                break;
            case payTypeAliPay: //支付宝客户端支付
                var payUrl = encodeURIComponent(SiteDomain + "Service/GetApi?_url=/Pay/GetPayToken&oid=" + res.d.OrderTradeID + "&pt=" + res.d.PayType + "&_token=" + _token + "&_mid=" + mallId + "&_uuid=" + _uuid + "&curl=" + redirecturl + "&murl=" + redirecturl);
                appNative.pay.alipay(payUrl, redirecturl);

                break;
        }
    }

    function Confirm() {
        this.init = function () {
            //totalPriceTemp = new EJS({ text: $("#totalPriceTemp").html() });

            ////处理物流方式参数
            //if (!util.isNullOrEmpty(params.deliveryTypes)) {
            //    var _temp = params.deliveryTypes.split(",");
            //    var _data = {};
            //    if (_temp.length > 0) {

            //        _.each(_temp, function (ele, index, list) {
            //            var _temp2 = ele.split("_");
            //            if (_temp2.length == 2) {
            //                _data[_temp2[0]] = parseFloat(_temp2[1]);
            //            }
            //        });
            //    }

            //    params.deliveryTypes = _data;
            //}
            //else {
            //    params.deliveryTypes = {};
            //}

            ////模板缓存
            //userAddressTemp = new EJS({ text: $("#userAddressTemp").html() });
            //shopGroupTemp = new EJS({ text: $("#shopGroupTemp").html() });
            //itemTemp = new EJS({ text: $("#itemTemp").html() });

            //getOrderConfirm();
            //getPayType();

            ////选择发票类型
            //$("#chooseInvoice").tapLive(function () {
            //    hideOrder();
            //});

            //收货地址选择
            $("#userAddressBox").tapLive(function () {
                var url = user_addressListUrl + "?type=1&attrId="
                    + ($("#userAddressBox [data-id]").attr("data-id") || "");
                app.gotoPage(url);
            });

            //提交订单
            $(".Confirm_btn").tapLive(function () {
                submitOrder();
            });

            //选择支付类型
            $("#payTypeBox [data-paytype]").tapLive(function () {
                var pt = $(this).attr("data-paytype");
                setPayType(pt);
            });

            //物流方式（自提按钮）
            $(".firstLi").tapLive(function () {
                //文字前面的红点选中
                $(this).parent().find("em").removeClass("current");
                $(this).find("em").addClass("current");
                //不管是否选择过非自提的物流都将物流的选择项改为“物流”两个字（可能在此以前选择过物流导致后面会有金额显示）
                $(this).next().find("span").eq(1).html("物流");

                //重新计算店铺金额合计、总订单合计、以及设置当前选中的物流为自提
                var _shopId = $(this).attr("data-shopid");
                var _itemId = $(this).attr("data-itemid");
                //默认当作选中的自提的transportFormType在下拉滚动框中是0
                var id = 0;

                //选择自提时无需设置物流信息显示
                //setDeliveryInfo(_shopId, _itemId, id);
                params.deliveryTypes[_itemId] = id;

                setOrderTotalInfo();
                setOrderGroupTotalInfo(_shopId, _itemId, id);

            });

            //商品图片和商品描述的点击跳转
            $(".linkProductDetail").tapLive(function () {
                var id = $(this).attr("data-val");
                var url = mallId + "/Product/Detail?id=" + id;
                app.gotoPage(url);
            });


            //防止在app中点击备注时，会将备注的文本框顶到屏幕外面去
            setTimeout(
    		$(".detailinfo .gm-input").bind("focus", function () {
    		    $(".confirm-scroll").height($(window).height() + "px");
    		}).bind("blur", function () {
    		    $(".confirm-scroll").height("auto");
    		}), 10000);
        }

        this.action = function () {
            totalPriceTemp = new EJS({ text: $("#totalPriceTemp").html() });

            //处理物流方式参数
            params.deliveryTypes = {};

            ////处理物流方式参数
            //if (!util.isNullOrEmpty(params.deliveryTypes)) {
            //    var _temp = params.deliveryTypes.split(",");
            //    var _data = {};
            //    if (_temp.length > 0) {

            //        _.each(_temp, function (ele, index, list) {
            //            var _temp2 = ele.split("_");
            //            if (_temp2.length == 2) {
            //                _data[_temp2[0]] = parseFloat(_temp2[1]);
            //            }
            //        });
            //    }

            //    params.deliveryTypes = _data;
            //}
            //else {
            //    params.deliveryTypes = {};
            //}

            //模板缓存
            userAddressTemp = new EJS({ text: $("#userAddressTemp").html() });
            shopGroupTemp = new EJS({ text: $("#shopGroupTemp").html() });
            itemTemp = new EJS({ text: $("#itemTemp").html() });


            getOrderConfirm();
            getPayType();
        }
    }

    window.confirm = new Confirm;

})(Zepto || jQuery);