/// <autosync enabled="true" />
/// <reference path="~/assets_v2/js/_references.js" />
/// <reference path="../data.js" />
/// <reference path="../app.js" />

(function ($) {
    var isTouchPad = (/hp-tablet/gi).test(navigator.appVersion);
    var ontouchstartSupported = 'ontouchstart' in window && !isTouchPad;
    var touchEvevtTag = ontouchstartSupported ? "tap" : "click";

    //是否都支持自提
    var isAllStorePickup;

    //是否存在至少一个需要物流的商品
    var isOneExistsLogistics;

    //是否需要填写清关信息
    var hasCustomClear = false;

    var shopGroup;
    var itemList;

    ////支持积分支付
    //var isSupportPayTypeMemberPoint = null;
    ////支持金额支付
    //var isSupportPayTypePrice = null;
    window.payTypeDict = null;

    var userBonus = null;   //用户积分
    var totalPriceTemp;

    //获取订单信息
    function getOrderConfirm() {
        whenLength++;
        invokeAPIAsync("/Order/OrderConfirm", params, true, "post", function (res) {
            //设置收货地址
            setAddress(res.d);

            var htmlStr = '';
            //var isAllHasBonus = true;
            //var isAllHasPrice = true;

            isAllStorePickup = res.d.judge.isAllSp;
            isOneExistsLogistics = res.d.judge.isOneExistsLogistics;
            hasCustomClear = res.d.judge.HasCustomClear;
            shopGroup = {};//商户聚合（key：shopID）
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
                        itemGroup: {},                 //此商户所属的商品集合（key：productID）
                        deliveryGroup: [],             //此商户所属的运输方式聚合
                        channelGroup: {},//此商户下的渠道集合
                    };
                }
                var shop = shopGroup[item.sid];
                //商户总积分计算
                if (((item.et & 2) == 2 || item.et == 4) && item.b > 0) {
                    shop.totalBonus += item.qua * parseFloat(item.b);
                }
                //商户总金额计算
                if (((item.et & 1) == 1 || item.et == 4) && item.p > 0) {
                    shop.totalPrice += item.qua * parseFloat(item.p);
                }
                //商户总商品数量
                shop.totalQua += item.qua;

                //根据item聚合的sku
                if (!shop.itemGroup.hasOwnProperty(item.iid)) {
                    shop.itemGroup[item.iid] = [];
                }
                shop.itemGroup[item.iid].push(i);
            }

            //渠道+配送方式
            for (var i = 0; i < res.d.fl.length; i++) {
                var freight = res.d.fl[i];
                if (freight.sid <= 0) { //表示有商品仅支持物流，且用户未选择收货地址，所以此处直接提示用户
                    dialog("抱歉，有选中商品不支持自提，请先填写收货地址");
                    return;
                }

                //获取渠道名称
                var channelName = shopGroup[freight.sid].sName;//默认渠道名称为商户名称，用户商场自建商品无渠道的情况
                if (freight.cid != 0) {
                    for (var z = 0; z < itemList.length; z++) {
                        if (itemList[z].sid == shopGroup[freight.sid].sid && itemList[z].iid == freight.iidList[0]) {
                            channelName = itemList[z].cName;
                        }
                    }
                }

                if (!shopGroup[freight.sid].channelGroup.hasOwnProperty(freight.cid)) {
                    shopGroup[freight.sid].channelGroup[freight.cid] = {
                        cid:freight.cid,
                        cName: channelName,
                        deliveryGroup: [],             //此渠道所属的运输方式聚合
                    };
                }
                shopGroup[freight.sid].channelGroup[freight.cid].deliveryGroup.push(freight);
                //商户配送方式聚合 START
                shopGroup[freight.sid].deliveryGroup.push(freight);
                //商户配送方式聚合 END

                //配送方式处理 START
                deliveryInfosForItem[freight.deliverKey] = {};
                for (var j = 0; j < freight.l.length; j++) {
                    deliveryInfosForItem[freight.deliverKey][freight.l[j].tf] = freight.l[j];
                }
                //配送方式处理 END
            }

            //配送方式
            for (var i = 0; i < res.d.fl.length; i++) {
                //var freight = res.d.fl[i];
                //if (freight.sid <= 0) { //表示有商品仅支持物流，且用户未选择收货地址，所以此处直接提示用户
                //    dialog("抱歉，有选中商品不支持自提，请先填写收货地址");
                //    return;
                //}

                ////商户配送方式聚合 START
                //shopGroup[freight.sid].deliveryGroup.push(freight);
                ////商户配送方式聚合 END

                ////配送方式处理 START
                //deliveryInfosForItem[freight.deliverKey] = {};
                //for (var j = 0; j < freight.l.length; j++) {
                //    deliveryInfosForItem[freight.deliverKey][freight.l[j].tf] = freight.l[j];
                //}
                ////配送方式处理 END
            }

            window.shop = shop;

            //配送方式-原始数据
            rawDeliveryInfosForItem = res.d.fl;

            //用户积分
            if (!util.isNullOrEmpty(res.d.judge.UserBonus)) {
                userBonus = res.d.judge.UserBonus;
            }

            //清关信息展示及自动填写
            setCustomClear(hasCustomClear);

            ////是否支持积分支付
            //isSupportPayTypeMemberPoint = isAllHasBonus;
            ////是否支持金额支付
            //isSupportPayTypePrice = isAllHasPrice;
            htmlStr = shopGroupTemp.render({ shopGroup: shopGroup, itemList: itemList });
            $("#shopGroupBox").html(htmlStr);
            
            //设置配送方式默认选中及选择事件绑定
            setTransportForm();
            ////设置订单金额小计
            //setOrderTotalInfo();
            //展示 提交订单 按钮
            $("#btn_submitOrder").show();
        }, function (err) {
            //限购进入，直接提示后返回上一页
            if (typeof (err.m) != "undefined" && (err.m == 803 || err.m == 800)) {
                dialog(err.e, function () {
                    app.backPage();
                });
            }
            else {
                dialog(errMsg(err));
            }
        }, null, function () {
            whenLength--;
            if (whenLength == 0) {
                $("#page").show();
                hideLoading();
            }
        });
    }

    //设置配送方式默认选中及选择事件绑定
    function setTransportForm() {
        for (var i = 0; i < rawDeliveryInfosForItem.length; i++) {
            var deliveryItem = rawDeliveryInfosForItem[i];
            //如果一条运费中聚合了多个商品，则每个商品配置的配送方式肯定一样，所以只取第一个商品出来比较就行
            var item = confirm.getItemByID(deliveryItem.iidList[0]);
            //物流和自提都显示
            if ($.inArray(1, item.dtl) != -1 && $.inArray(2, item.dtl) != -1) {
                $(".firstLi[data-deliverykey='" + deliveryItem.deliverKey + "']").closest('.transportForm').attr('default-value', [0, 0]);
            }
            //只显示物流
            else if ($.inArray(1, item.dtl) == -1) {
                //获取物流中第一个物流方式，并将其作为默认选中
                $(".firstLi[data-deliverykey='" + deliveryItem.deliverKey + "']").closest('.transportForm').attr('default-value', [0, deliveryItem.l[0].tf]);
                $(".firstLi[data-deliverykey='" + deliveryItem.deliverKey + "']").remove();
            }
            //只显示自提
            else if ($.inArray(2, item.dtl) == -1) {
                $(".firstLi[data-deliverykey='" + deliveryItem.deliverKey + "']").closest('.transportForm').attr('default-value', [0, 0]);
                $(".lastLi[data-deliverykey='" + deliveryItem.deliverKey + "']").remove();
            }
        }
        //配送方式选择事件绑定
        $(".transportForm").each(function () {
            var _this = $(this);
            var _deliverykey = _this.attr("data-deliverykey");

            if (_this.attr('default-value') == null) return;
            var defaultVal = _this.attr('default-value').split(',');
            var _transportForm = _this.mobiscroll().list({
                mode: "scroller",
                display: "bottom",
                lang: "zh",
                defaultValue: defaultVal,
                showInput: false,
                onInit: function (inst) {
                    //注：mobiscroll版本从2.14降为2.7，为了解决部分新华为手机在弹出滚动窗后点击无效的问题，
                    //但是确认订单页面有默认选中操作会报错，此处没有细究，临时用setTimeout解决
                    setTimeout(function () {
                        //默认第一次进来选中defaultVal
                        tf = inst.getValue()[1];
 
                        var _shopId = _this.attr("data-shopid");

                        if (deliveryInfosForItem[_deliverykey] && deliveryInfosForItem[_deliverykey][tf]) {
                            setDeliveryInfo(_shopId, _deliverykey, tf);
                        }
                        params.deliveryTypes[_deliverykey] = tf;

                        setOrderTotalInfo();
                        setOrderGroupTotalInfo(_shopId, _deliverykey, tf);
                    },300)
                },
                onSelect: function (tf) {
                    tf = tf.replace(/\s/ig, '').split('')[1];
                    var _shopId = _this.attr("data-shopid");
                    setDeliveryInfo(_shopId, _deliverykey, tf);
                    params.deliveryTypes[_deliverykey] = tf;

                    setOrderTotalInfo();
                    setOrderGroupTotalInfo(_shopId, _deliverykey, tf);
                },
            });
            $(".js-selectway[data-deliverykey='" + _deliverykey + "']").bind("click", function () {
                if (params.deliveryTypes[_deliverykey] >= 1) {
                    var addrId = $("#userAddressBox .buyerInfoBox").attr("data-id") || "";
                    if (util.isNullOrEmpty(addrId)) {
                        dialog("请选择您的收货地址");
                        return;
                    }
                    var len = $(this).next().find("li[data-val]").length;
                    if (len = 0) {
                        dialog("不支持自提的商品，需要填写收货地址后选择物流配送方式");
                        return;
                    }
                }

                for (var i = 0; i < rawDeliveryInfosForItem.length; i++) {
                    var deliveryItem = rawDeliveryInfosForItem[i];
                    if (deliveryItem.deliverKey != _deliverykey) {
                        continue;
                    }
                    //如果一条运费中聚合了多个商品，则每个商品配置的配送方式肯定一样，所以只取第一个商品出来比较就行
                    var item = confirm.getItemByID(deliveryItem.iidList[0]);
                    //查看当前选中的商品支持的配置方式（length=1是自提，=2是自提和物流）
                    if (item.dtl.length == 2) {
                        var addrId = $("#userAddressBox .buyerInfoBox").attr("data-id") || "";
                        if (util.isNullOrEmpty(addrId)) {
                            dialog("如果要将更改配送方式，请先选择您的收货地址");
                            return false;
                        }
                    }
                }

                setTimeout(function () {
                    _transportForm.mobiscroll('show');
                    var time = setInterval(function () {
                        _transportForm.mobiscroll('position');
                    }, 200);
                    setTimeout(function () {
                        clearInterval(time);
                    }, 3000)
                }, 100);
            });
        });
    }

    //设置收货地址
    function setAddress(data) {
        //收货地址
        if (data.addr) {
            htmlStr = userAddressTemp.render(data.addr);
            $("#userAddressBox .buyerInfoBox").html(htmlStr);
            $("#userAddressBox .buyerInfoBox").attr("data-id", data.addr.id);
        }
        else {
            //没有找到用户收货地址信息时，显示页面初始化时候的内容
            var userAddressTempNull = new EJS({ text: $("#userAddressTempNull").html() }).render();
            $("#userAddressBox .buyerInfoBox").html(userAddressTempNull);
            $("#userAddressBox .buyerInfoBox").attr("data-id", "");
        }

        //收货地址显示/隐藏
        if (data.judge.isOneExistsLogistics) {
            $("#userAddressBox").show();
        }
        else {
            $("#userAddressBox").hide();
        }
    }

    //设置物流信息
    function setDeliveryInfo(shopId, deliverykey, tf) {
        if (deliveryInfosForItem[deliverykey]) {
            var _deli = deliveryInfosForItem[deliverykey][tf];
            if (!_deli) {
                dialog("请选择您的收货地址");
                return;
            }
            //显示人名币
            var a = _deli.amount == 0 ? "（免费）" : '<span><em class="f-priceIn">' + util.numFormat(_deli.amount, 2) + '</em>元</span>';
            $(".js-selectway[data-deliverykey='" + deliverykey + "']").find("p").html(_deli.tfn + a).attr("data-val", tf);
        }
    }

    //清关信息展示及自动填写（如果之前填写过的话）
    function setCustomClear(hasCustomClear) {
        if (!hasCustomClear) {
            return
        }
        invokeAPIAsync("/UserInfo/GetCustomClearanceInfoByUid", null, true, "post", function (res) {
            hideLoading();
            if (res.m == 1 && res.d) {
                $("#txtIdentityName").val(res.d.IdentityName);
                $("#txtIdentityNo").val(res.d.IdentityNo);
            }
        });
        $("#div_customClear").show();
    }

    var i = 0;

    var totalPrice = 0;
    var totalBonus = 0;
    //设置订单金额小计
    function setOrderTotalInfo() {
        var canSubmit = true;
        totalPrice = 0;
        totalBonus = 0;
        var totalQuantity = 0;
        //总配送金额
        var del_TotalPrice = 0;
        //总配送积分
        var del_TotalBonus = 0;
        for (var i in shopGroup) {
            if (!shopGroup.hasOwnProperty(i)) {
                continue;
            }
            //积分兑换
            totalBonus += shopGroup[i].totalBonus;
            //金额兑换
            totalPrice += shopGroup[i].totalPrice;
            //购买数量
            totalQuantity += shopGroup[i].totalQua;
        }

        //处理配送费用
        for (var i in deliveryInfosForItem) {
            var tf = params.deliveryTypes[i];
            //选择了物流类型
            if (!util.isNullOrEmpty(tf)) {
                try {
                    totalPrice += deliveryInfosForItem[i][tf].amount;
                    totalBonus += deliveryInfosForItem[i][tf].amountToBonus;

                    del_TotalBonus += deliveryInfosForItem[i][tf].amountToBonus;
                    del_TotalPrice += deliveryInfosForItem[i][tf].amount;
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
                del_TotalPrice: del_TotalPrice,
                del_TotalBonus: del_TotalBonus,
                //isSupportPayTypeMemberPoint: isSupportPayTypeMemberPoint
            }
        });
        $("#totalPriceTempBox").html(htmlStr);

        return canSubmit;
    }

    //设置商户集合订单价格小计
    function setOrderGroupTotalInfo(shopId, deliverykey, tf) {
        var shop = shopGroup[shopId];
        //商户的商品金额总计
        var itemTotalPrice = 0;
        //商品的商品积分总计
        var itemTotalBonus = 0;

        //商户的所有商品总计
        var del_Total = 0;
        for (var i in shop.itemGroup) {
            var itemG = shop.itemGroup[i];
            for (var j = 0; j < itemG.length; j++) {
                var index = itemG[j];
                var item = itemList[index];

                itemTotalPrice += item.qua * parseFloat(item.p);
                itemTotalBonus += item.qua * parseFloat(item.b);
            }
        }
        //商户的运费总计
        var deliveryTotalPrice = 0;
        for (var j in shop.deliveryGroup) {
            var deliveryItem = shop.deliveryGroup[j];
            if (deliveryItem.deliverKey == deliverykey) {
                var del = deliveryInfosForItem[deliveryItem.deliverKey][tf];
                deliveryTotalPrice += del != null ? del.amount : 0;
            } else {
                var _temp = params.deliveryTypes[deliveryItem.deliverKey]
                var del = deliveryInfosForItem[deliveryItem.deliverKey][_temp];
                deliveryTotalPrice += del != null ? del.amount : 0;
            }
        }

        $("#shopGroup_" + shopId).find(".itemTotalPrice").html(util.numFormat(itemTotalPrice, 2));
        $("#shopGroup_" + shopId).find(".itemTotalBonus").html(util.numFormat(itemTotalBonus, 0));
        $("#shopGroup_" + shopId).find(".deliveryTotalPrice").html(util.numFormat(deliveryTotalPrice, 2));
    }

    var submitOrderFlag = false;
    //订单提交
    function submitOrder() {
        if (submitOrderFlag) {
            dialog("请勿重复提交订单");
            return;
        }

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

        //真实姓名
        data.identityName = $("#txtIdentityName").val() || "";
        //身份证号
        data.identityNo = $("#txtIdentityNo").val() || "";

        //若有商品开启了清关信息填写，则必须要填写真实姓名和身份证号
        if (hasCustomClear) {
            if (util.isNullOrEmpty(data.identityName)) {
                dialog("请填写真实姓名（购买的商品中，需要过海关）");
                $("#txtIdentityName").focus;
                return;
            }
            if (util.isNullOrEmpty(data.identityNo)) {
                dialog("请填写身份证号（购买的商品中，需要过海关）");
                $("#txtIdentityNo").focus;
                return;
            }
        }

        //若填写了真实姓名和身份证号，则必须对其格式进行验证
        if (!util.isNullOrEmpty(data.identityName)) {
            //验证真实姓名是否符合要求的格式（2到20位汉字）
            reg = /^[\u4E00-\u9FA5]{2,20}$/;
            if (!reg.test(data.identityName)) {
                dialog("您输入的真实姓名不正确，请重新输入");
                ("#txtIdentityName").focus;
                return;
            }
        }
        if (!util.isNullOrEmpty(data.identityNo)) {
            //验证身份证号是否符合要求的格式
            var checkCardResult = checkCard("txtIdentityNo");
            if (!checkCardResult) {
                return;
            }
        }

        //选购的商品
        var buyItems = [];
        _.each(itemList, function (ele, index, list) {
            var clientRemark = $("#clientRemark_" + ele.sid).val() || "";
            //处理用户选择的配送方式
            var transportFormType = -1;
            _.each(rawDeliveryInfosForItem, function (deliveryItem, index) {
                if ($.inArray(ele.iid, deliveryItem.iidList) > -1) {
                    transportFormType = params.deliveryTypes[deliveryItem.deliverKey];
                    return false;//跳出本 each 循环
                }
            });
            //商家对应选择的配送方式
            buyItems.push({
                propertyValueIds: ele.proIds,
                productID: ele.iid,
                qiantity: ele.qua,
                clientRemark: clientRemark,
                transportFormType: transportFormType
            });
        });

        if (isOneExistsLogistics && util.isNullOrEmpty(data.addrId)) {
            dialog("请选择收货地址");
            return;
        }

        //需要用积分抵扣则判断用户积分是否充足
        if (totalBonus > 0 && totalBonus > userBonus) {
            dialog("积分不足（总共需要积分：" + totalBonus + ",您当前积分：" + userBonus + "）");
            return;
        }
        data.itemsStr = JSON.stringify(buyItems);
        data.guid = guid;
        data.type = _type;
        submitOrderFlag = true;
        //提交
        invokeAPIAsync("/Order/OrderSubmit", data, true, "post", function (res) {
            hideLoading();
            submitOrderFlag = false;
            goPay(res);
        }, function (err) {
            submitOrderFlag = false;
            if (typeof (err.m) != "undefined" && (err.m == 3 || err.m == 800)) {
                dialog(err.e, function () {
                    var homeUrl = domain + mallId;
                    app.gotoPage(homeUrl);
                });
                return;
            }
            //会员权限专用提示
            else if (typeof (err.m) != "undefined" && err.m == 50004) {
                //lib.mcDialogNoBold('以下卡等级可购买', '', function () { });

                var str = "<h2 class='font12' style='text-align: center;' >" + err.e + "</h2>";
                var yesBtn ="<h2 class='font16'>以下卡等级可购买</h2>"

                $mcAlert(str, yesBtn, function () { }, "确定");
                

                //ui_ctrl.mcDialogCustom(str, "确定", function () { }, "", function () { });
                return;
            }
            dialog(errMsg(err));
        });
    }

    //跳转支付
    function goPay(res) {
        var goPayUrl = domain_goPay + "?id=" + res.d.PayOrderID;
        //仅积分抵扣（没有支付方式、有积分抵扣、处于已支付状态）
        if (res.d.PayType == 0 && res.d.MemberPay && res.d.OrderPayStatus == 2) {
            var _urlPayResult = urlPayResult + "?shoppingTradeNo=" + res.d.OrderTradeNo;
            app.gotoPage(_urlPayResult);
        }
        else {
            app.gotoPage(goPayUrl);
        }
    }

    function Confirm() {
        this.init = function () {
            //收货地址选择
            $("#userAddressBox").tapLive(function () {
                var url = user_addressListUrl + "?type=1&attrId="
                    + ($("#userAddressBox [data-id]").attr("data-id") || "") + "&callbackUrl=" + encodeURIComponent(window.location.href);
                app.gotoPage(url);
            });

            //提交订单
            $("#btn_submitOrder").tapLive(function () {
                submitOrder();
            });

            //商品图片和商品描述的点击跳转
            $(".linkProductDetail").tapLive(function () {
                var id = $(this).attr("data-val");
                var url = urlProductDetail + "?id=" + id;
                app.gotoPage(url);
            });
        }

        this.action = function () {
            totalPriceTemp = new EJS({ text: $("#totalPriceTemp").html() });

            //处理物流方式参数（商户聚合）
            params.deliveryTypes = {};

            //模板缓存
            userAddressTemp = new EJS({ text: $("#userAddressTemp").html() });
            shopGroupTemp = new EJS({ text: $("#shopGroupTemp").html() });
            itemTemp = new EJS({ text: $("#itemTemp").html() });

            getOrderConfirm();
        }

        //根据商品ID获取对应的商品实体
        //itemID：商品ID
        this.getItemByID = function (itemID) {
            var item;
            for (var itemIndex = 0; itemIndex < itemList.length; itemIndex++) {
                if (itemList[itemIndex].iid == itemID) {
                    item = itemList[itemIndex];
                    break;
                }
            }
            return item;
        }

        //根据商品ID数组获取对应的商品实体数组
        //iidList：商品ID数组
        this.getItemListByiidsList = function (iidList) {
            var d_itemList = [];
            if (!iidList || iidList.length == 0) {
                return d_itemList;
            }

            for (var i = 0; i < iidList.length; i++) {
                for (var j = 0; j < itemList.length; j++) {
                    if (itemList[j].iid == iidList[i]) {
                        d_itemList.push(itemList[j]);
                    }
                }
            }
            return d_itemList;
        }
    }

    window.confirm = new Confirm;

})(Zepto || jQuery);