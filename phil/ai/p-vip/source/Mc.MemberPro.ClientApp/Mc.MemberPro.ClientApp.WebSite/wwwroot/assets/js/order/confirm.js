//付费会员购买页面

(function () {

    //验证码标识
    var keyword = "";
    //在执行ajax时，不显示“加载中”提示
    var showLoadingFun = function () { }
    //操作类型：1，购买 2，续费 6，激活 8，变更卡级
    var operateType = false;//isExchangeCardLevel
    //提交订单数据
    var submitData;
    //当前是否正在处理数据
    var processing = false;
    //购买时数据
    var ConfirmData;
    //价格规格列表
    var PriceSpecList;
    //是否支持购买，默认为开放可购买
    var canBuy = true;
    //不可购买时置灰按钮文案，默认为空
    var message = "";

    //切换卡级时，获取价格规格信息
    function GetPriceSpec(_MallID, _RedeemSkuID, _CardLevelID) {
        var data = {
            MallID: $mid,
            SpecifiedSkuID: _RedeemSkuID,
            CardLevelID: _CardLevelID
        }
        invokeAPI($SiteDomain_API + "order/GetPriceSpecByCardLevel", data, {
            successCallback: function (res) {
                removePrice();
                if (res.d == null) {
                    forbidPayShow(ConfirmData);
                } else {
                    PriceSpecList = res.d.PriceSpecList;
                    operateType = res.d.OperateType;

                    if (PriceSpecList == null || PriceSpecList.length == 0) {
                        forbidPayShow(ConfirmData);
                    } else {
                        //模板数据处理
                        tempShowPrice(ConfirmData);
                    }
                }
            },
            errorCallback: function (err) {
                return null;
            }
        });

    }

    //获取付费会员配置数据
    function showInfo() {
        //获取付费会员配置基本信息
        var data = {
            MallID: $mid,
            RedeemCode: util.getQueryString("redeemCode")
        }
        invokeAPI($SiteDomain_API + "order/confirm", data, {
            successCallback: function (res) {
                if (res.d == null) {
                    document.title = "超级会员专享";
                    $("#proCateTitle").html("超级会员专享");

                    forbidUseShow();
                } else {
                    ConfirmData = res.d;
                    CardLevelList = res.d.CardLevelList;

                    //变更页面标题
                    document.title = res.d.Title;
                    var htmlStr = '<h3 class="tit font18" style="text-overflow:ellipsis;overflow:hidden;white-space:nowrap;" id="proCateTitle">' + res.d.Title + '</h3>';

                    appNative.header.onHeaderTitle(htmlStr, "", "");
                    if (util.isNullOrEmpty($("#proCateTitle").html())) {
                        $("#proCateTitle").html(res.d.Title);
                    }

                    //卡级列表为Null时，显示不可购买
                    if (res.d.CardLevelList.length == 0) {
                        forbidPayShow(res.d);
                    } else {
                        //模板数据处理
                        tempShowTitle(res.d);

                        //价格规格列表
                        GetPriceSpec($mid, res.d.RedeemSkuID, res.d.CardLevelList[0].ID);
                    }

                }
            },
            errorCallback: function (err) {
                if (!err) { return false; }
                if (err.m == 403) {
                    gotoObc();
                }
                if (err.m == 9219 || err.m == 9220) {
                    ui_ctrl.mcDialog("此兑换码不存在或已被兑换", "确定", function () {
                        var redeemCodeUrl = $SiteDomain + $mid + "/RedeemCode/Index";
                        app.gotoPage(redeemCodeUrl);
                    });

                } else {
                    ui_ctrl.showError(err.e);
                }
            }
        });
    }

    //模板数据处理 显示广告和卡级切换
    function tempShowTitle(data) {
        //广告位/头图 模板数据处理
        adData(data);

        //卡等级切换 模板数据处理
        if (ConfirmData.IsRedeemCode == false) {
            cardLevelPickerData(data);
        }
    }

    // 清空动态加载部分元素
    function removePrice(isChangeSpec) {
        if (!isChangeSpec) {
            $("#redeemTemplateDiv").remove();
            $("#skuPickerDiv").remove();
        }
        $("#skuTemplateDiv").remove();
        $("#realInfoTemplateDiv").remove();
        $("#agreementTemplateDiv").remove();
        $("#sumInfoTemplateDiv").remove();
    }

    //切换卡等级后， 显示关联模板
    function tempShowPrice(data, selectedPriceSpec) {

        var spec = selectedPriceSpec == null ? PriceSpecList[0] : selectedPriceSpec;

        if (ConfirmData.IsRedeemCode == false && selectedPriceSpec == null) {
            //价格规格选择器 模板数据处理
            skuPickerData(data);
            //兑换码入口 模板数据处理
            redeemData(data);

        }


        //VerifyBuyValid(spec);
        canBuy = spec.CanBuy;
        message = spec.BuyErrorMessage;

        //订单明细/规格 模板数据处理
        skuData(data, spec);
        //实名认证 模板数据处理
        realData(data);
        //会员协议 模板数据处理
        agreementData(data);
        //订单总计 模板数据处理
        sumInfoData(data, spec);
    }

    //暂不可用
    function forbidUseShow() {
        forbidUseData();
    }

    //不可购买
    function forbidPayShow(data) {
        adData(data);
        forbidPayData();
    }

    //广告位/头图 模板数据处理
    function adData(data) {
        var adTempHtml = adTemp(data);
        $("#divOrderInfo").append(adTempHtml);
    }

    //暂不可用 模板数据选择
    function forbidPayData() {
        var forbidPayTempHtml = forbidPayTemp();
        $("#divOrderInfo").append(forbidPayTempHtml);
    }

    //不可购买 模板数据处理
    function forbidUseData() {
        var forbidUseTempHtml = forbidUseTemp();
        $("#divOrderInfo").append(forbidUseTempHtml);
    }

    //卡等级选择 模板数据处理
    function cardLevelPickerData(data) {
        var cardLevelPickerHtml = cardLevelPicker(data);
        $("#divOrderInfo").append(cardLevelPickerHtml);
    }

    //价格规格选择 模板数据处理
    function skuPickerData() {
        var skuPickerHtml = skuPicker(PriceSpecList);
        $("#divOrderInfo").append(skuPickerHtml);

        $(".cardpay .name").each(function () {
            if ($(this).text().length >= 6) {
                $(this).css("font-size", "10px")
            } else {
                $(this).css({ "font-size": "16px" });
            }
        })
        $(".cardpay .curnum").each(function () {
            if ($(this).html().length > 4) {
                $(this).css("font-size", "20px");
                $(this).parent().css("padding-top", "7px");
            } else {
                $(this).css("font-size", "34px")
            }
        })

    }

    //实名认证 模板数据处理
    function redeemData(data) {
        if (!data.IsShowRedeemConfirm) {
            return;
        }
        var redeemTempHtml = redeemTemp(data);
        $("#divOrderInfo").append(redeemTempHtml);
    }

    //订单明细/规格 模板数据处理
    function skuData(model, spec) {

        var data = {
            priceSpec: spec,
            CardLevelID: model.CardLevelID,
            CardLevelName: model.CardLevelName,
            IsExchangeCompensate: model.IsExchangeCompensate,
            RemainMoney: model.RemainMoney,
            canBuy: canBuy,//是否可购买
            operateType: operateType,//操作类型
        }
        if (ConfirmData.IsRedeemCode) {
            data.IsRedeemCode = ConfirmData.IsRedeemCode;
            data.redeemCodeTitle = model.RedeemCodeTitle;
            data.redeemCode = model.RedeemCode;
        }

        var skuTempHtml = skuTemp(data);
        $("#divOrderInfo").append(skuTempHtml);
    }

    //实名认证 模板数据处理
    function realData(data) {
        if (!data.IsCheckIdCard) {
            return;
        }
        var realInfoTempHtml = realInfoTemp(data);
        $("#divOrderInfo").append(realInfoTempHtml);

        //处理图形验证码
        getAuthCode();
    }

    //会员协议 模板数据处理
    function agreementData(data) {
        var agreementTempHtml = agreementTemp(data);
        $("#divOrderInfo").append(agreementTempHtml);
        if (ConfirmData.AgreementSelected) {
            $("#agreementTemplateDiv").addClass("cur")
        } else {
            $("#agreementTemplateDiv").removeClass("cur")
        }
        $("#agreementTemplateDiv").click(function () {
            if ($("#agreementTemplateDiv").is(".cur")) {
                $("#agreementTemplateDiv").removeClass("cur")
            } else {
                $("#agreementTemplateDiv").addClass("cur")
            }
        })
    }

    ////操作类型：1，购买 2，续费 6，激活 8，变更卡级  
    //function VerifyBuyValid(priceSpec) {
    //    canBuy = true;
    //    message = "";

    //    switch (operateType) {
    //        case 1://初次购买
    //            {
    //                if (!priceSpec.isFirstTimeLimit && priceSpec.isRenewLimit) {
    //                    canBuy = false;
    //                    message = "仅限续费";
    //                }
    //                else if (!priceSpec.isFirstTimeLimit && priceSpec.canExchangeCard) {
    //                    canBuy = false;
    //                    message = "仅限切换卡级";
    //                }
    //                break;
    //            }
    //        case 2://续费
    //            {
    //                if (!ConfirmData.NowRebuyDayBeforeExpired) {
    //                    canBuy = false;
    //                    message = "会员有效期大于" + ConfirmData.RebuyDayBeforeExpired + "天，不可续费";
    //                }
    //                else if (!priceSpec.isRenewLimit && priceSpec.isFirstTimeLimit) {
    //                    canBuy = false;
    //                    message = "仅限初次开通";
    //                }
    //                else if (!priceSpec.isRenewLimit && priceSpec.canExchangeCard) {
    //                    canBuy = false;
    //                    message = "仅限切换卡级";
    //                }
    //                break;
    //            }
    //        case 6://激活
    //            {
    //                if (priceSpec.isFirstTimeLimit) {
    //                    canBuy = false;
    //                    message = "仅限初次开通";
    //                }
    //                else if (priceSpec.isRenewLimit) {
    //                    canBuy = false;
    //                    message = "仅限续费";
    //                }
    //                else if (priceSpec.canExchangeCard) {
    //                    canBuy = false;
    //                    message = "仅限切换卡级";
    //                }
    //                break;
    //            }
    //        case 8://变更卡级
    //            {
    //                var nowExchangeBool = false;
    //                if (ConfirmData.ExchangeCardList != null && ConfirmData.ExchangeCardList.length > 0) {
    //                    for (var i = 0; i < ConfirmData.ExchangeCardList.length; i++) {
    //                        if (ConfirmData.ExchangeCardList[i] == priceSpec.CardLevelID) {
    //                            nowExchangeBool = true;
    //                        }
    //                    }
    //                }

    //                if (!ConfirmData.NowExchangeCardBeforeExpired) {
    //                    canBuy = false;
    //                    message = "当前卡过期前不支持购买此卡";
    //                }
    //                else if (!ConfirmData.NowExchangeCardUnderPeriod) {
    //                    canBuy = false;
    //                    message = "卡有效期大于" + ConfirmData.ExchangeDayBeforeExpired + " 天，不支持购买此卡";
    //                }
    //                else if (!nowExchangeBool) {
    //                    canBuy = false;
    //                    message = "当前卡过期前不支持购买此卡";
    //                }

    //                else if (!priceSpec.canExchangeCard && priceSpec.isFirstTimeLimit) {
    //                    canBuy = false;
    //                    message = "仅限初次开通";
    //                }
    //                else if (!priceSpec.canExchangeCard && priceSpec.isRenewLimit) {
    //                    canBuy = false;
    //                    message = "仅限续费";
    //                }
    //                break;
    //            }
    //        default:
    //    }
    //    if (canBuy) {
    //        if (!priceSpec.isValidSku) {
    //            canBuy = false;
    //            message = "此规格已失效";
    //        }
    //        else if (priceSpec.isSaleCountLimit) {
    //            canBuy = false;
    //            message = "限购" + priceSpec.SaleCountLimit + "次";
    //        }
    //    }

    //}

    //订单总计 模板数据处理
    function sumInfoData(confirmData, priceSpec) {
        //需支付总计,实际抵扣金额
        var cashToPay = 0;
        var cashDiscount = confirmData.RemainMoney;
        if (priceSpec.isUnderEvent) {
            cashToPay = priceSpec.CashPrice;
        }
        else {
            cashToPay = priceSpec.OriginalPrice;
        }

        if (confirmData.IsExchangeCompensate && operateType == 8) {
            var disCountCash = (cashToPay * 1000 - confirmData.RemainMoney * 1000) / 1000;
            if (disCountCash < 0) {
                cashDiscount = parseFloat(cashToPay);
                cashToPay = "0.00";
            }
            else {
                cashDiscount = parseFloat(confirmData.RemainMoney);
                cashToPay = parseFloat(disCountCash);
            }
        }

        var data = {
            priceSpec: priceSpec,//当前选中的价格规格

            IsRedeemCode: ConfirmData.IsRedeemCode,//是否正在兑换码兑换
            operateType: operateType,//操作类型
            canBuy: canBuy,//是否可购买
            message: message,//不可购买时，置灰按钮文案

            CardLevelName: confirmData.CardLevelName,//当前生效中卡级名称

            IsExchangeCompensate: confirmData.IsExchangeCompensate,//是否开启补偿

            cashToPay: util.numFormatWithRounding(cashToPay, 2),//需支付金额
            cashDiscount: util.numFormatWithRounding(cashDiscount, 2),//抵扣金额

        }

        var sumInfoTempHtml = sumInfoTemp(data);
        $("#divOrderInfo").append(sumInfoTempHtml);

        if (!(data.canBuy && data.IsExchangeCompensate && data.operateType == 8 && !data.IsRedeemCode)) {
            $("#totalSpan").css("top", "15px");
        }


    }
    //模板数据处理 END

    //处理图形验证码
    function getAuthCode() {
        var data = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "VCode/GetVCode", data, {
            showLoadingFun: showLoadingFun,
            successCallback: function (res) {
                keyword = res.d.Keyword;
                $("#img_GraphicVCode").attr("src", res.d.Image);
            }
        });
    }

    //获取并检查用户提交数据
    function checkData() {
        var data = {
            MallID: $mid,
            Keyword: keyword,
            SkuID: $("#txt_SkuID").val(),
            EnableTime: $("#span_EnableTime").data("time"),
            ExpireTime: $("#span_ExpireTime").data("time")
        }
        if (ConfirmData.IsRedeemCode) {
            data.RedeemCode = $("#txt_RedeemCode").val();
        }
        //需要实名认证
        if (ConfirmData.IsCheckIdCard) {
            data.RealName = $("#txt_RealName").val();
            data.IDNumber = $("#txt_IDNumber").val();
            data.VCode = $("#txt_VCode").val();
            if (util.isNullOrEmpty(data.RealName)) {
                ui_ctrl.mcDialog("请输入真实姓名");
                return false;
            }
            if (util.isNullOrEmpty(data.IDNumber)) {
                ui_ctrl.mcDialog("请输入真实身份证号");
                return false;
            }
            if (util.isNullOrEmpty(data.VCode)) {
                ui_ctrl.mcDialog("请输入图形验证码");
                return false;
            }
        }

        //是否勾选用户协议
        if (!$("#agreementTemplateDiv").is(".cur")) {
            ui_ctrl.mcDialog("请先勾选同意" + ConfirmData.AgreementName);
            return false;
        }
        data.BusinessSourceID = util.getQueryString('_ops_id');//业务来源
        data.BusinessSourceData = util.getQueryString('_ops_data');//业务自定义数据
        data.RedirectURL = util.getQueryString('redirectURL');//第三方回调URL

        submitData = data;

        return true;
    }

    //跳转支付
    function goPay(payOrderID) {
        var goPayUrl = domain_goPay + "?id=" + payOrderID;
        app.gotoPage(goPayUrl);
    }

    //兑换码兑换成功后，直接跳转到支付结果页面
    function goPayResult(orderNo) {
        var confirmUrl = $SiteDomain + $mid + "/order/payresult?orderNo=" + orderNo;

        app.gotoPage(confirmUrl);
    }

    //去开卡
    function gotoObc() {
        ui_ctrl.mcConfirm("会员卡开通有一定延迟，如已申请开卡，麻烦耐心等待！", "请先开通商场会员卡", function () {
            //var redirectUrl = $SiteDomain + $mid + "/home/index";
            app.gotoPage($ObcWaitUrl);
        }, "去开通", function () { app.backPage(); }, "返回");
    }

    //提交订单
    function submit() {
        if (processing) {
            ui_ctrl.mcDialog("当前正在提交订单，请勿重复操作");
            return false;
        }
        if (!checkData()) {
            return false;
        }
        processing = true;
        invokeAPI($SiteDomain_API + "order/submit", submitData, {
            successCallback: function (res) {
                processing = false;
                if (ConfirmData.IsRedeemCode || util.isNullOrEmpty(res.d.PayOrderId)) {
                    goPayResult(res.d.OrderNo)
                } else {
                    goPay(res.d.PayOrderId);
                }
            },
            errorCallback: function (err) {
                processing = false;
                if (!err) { return false; }

                if (err.m == 9202) {
                    goPay(err.d.PayOrderId);
                }
                else if (err.m == 403) {
                    gotoObc();
                }
                else {
                    ui_ctrl.showError(err.e);
                }
            }
        });
    }

    function confirm() {
        this.init = function () {
            //刷新图形验证码
            $(document).tapDelegate("#refreshVCode", getAuthCode);
            //提交订单
            $(document).tapDelegate("#btn_Submit", submit);
            //卡级选择
            $(document).tapDelegate(".cardLevelPickerUI", function () {

                //重置卡级选中状态
                $(this).addClass("cur").siblings().removeClass("cur");

                var index = $(this)[0].id;
                var cardLevel = ConfirmData.CardLevelList[index];

                GetPriceSpec($mid, 0, cardLevel.ID);

            });

            //价格规格选择
            $(document).tapDelegate(".skuPickerUl", function () {

                //重置价格规格选中状态
                $("#skuPickerDiv").children().each(function () {
                    $(this).children().attr('class', 'inner skuPickerUl');
                });
                $(this).attr('class', 'inner skuPickerUl cur');

                var spec = PriceSpecList[$(this)[0].id];

                removePrice(true);

                tempShowPrice(ConfirmData, spec);

            });

        }

        this.action = function () {
            forbidUseTemp = doT.template($('#forbidUseTemplate').html());
            forbidPayTemp = doT.template($('#forbidPayTemplate').html());

            adTemp = doT.template($('#adTemplate').html());
            cardLevelPicker = doT.template($('#cardLevelPicker').html());
            skuPicker = doT.template($('#skuPicker').html());
            redeemTemp = doT.template($('#redeemTemplate').html());
            skuTemp = doT.template($('#skuTemplate').html());
            sumInfoTemp = doT.template($('#sumInfoTemplate').html());
            realInfoTemp = doT.template($('#realInfoTemplate').html());
            agreementTemp = doT.template($('#agreementTemplate').html());

            $("#divOrderInfo").html("");
            //获取相关信息并展示
            showInfo();
        }
    }

    window.confirm = new confirm;
})();