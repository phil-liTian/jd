var Edit = function () {
    /* 输入正整数 */
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }
    /* 输入正整数和0 */
    var PositiveZeroInteger = function (value) {
        var reg = /^[0-9]\d*$/;
        return !reg.test(value);
    }
    /*大于0的小数 */
    var Positive = function (value) {
        var parnt = /^\d+(?:\.\d{1,2})?$/;//  /^(\d|[1-9]\d+)(\.\d+)?$/;
        return !parnt.exec(value)
    }
    /* 商家数据 */
    var ShopList = {};
    /* 已选择商户ID集合 */
    var ShopIDList = "";
    /* 已选择业态ID集合 */
    var CommercialTypeIDList = "";
    /* 已选择街区ID集合 */
    var StreetIDs = "";
    /* 修改时以选择商户 */
    var ModifyJoinShopList = {};
    /* 修改时以选择业态 */
    var ModifyJoinYeTaiList = {};
    var lotterySelected = {};
    /* 提交数据 */
    var FormSubmit = function () {

    }
    /* 每日参与时段操作 */
    var OpDPTList = function () {
        //新增时段
        $("#btn_AddTime1").click(function (e) {
            $("#div_PartTime2").show();
            $("#btn_AddTime1").hide();
            $("#btn_AddTime2").hide();

        });
        //新增时段
        $("#btn_AddTime2").click(function (e) {
            $("#div_PartTime1").show();
            $("#btn_AddTime1").hide();
            $("#btn_AddTime2").hide();
        });
        $("#btn_DeleteTime1").click(function (e) {
            $("#btn_AddTime2").show();
            $("#div_PartTime1").hide();
            $("#txt_TimeBegin1").val("");
            $("#txt_TimeEnd1").val("");
            if ($("#div_PartTime2").is(":hidden")) {
                doChecked('ck_IsSetDPTList', false);
            }
        });
        $("#btn_DeleteTime2").click(function (e) {
            $("#btn_AddTime1").show();
            $("#div_PartTime2").hide();
            $("#txt_TimeBegin2").val("");
            $("#txt_TimeEnd2").val("");
            if ($("#div_PartTime1").is(":hidden")) {
                doChecked('ck_IsSetDPTList', false);
            }
        });
    }
    /* 获取参与时段 */
    var GetWeekList = function () {
        var WeekList = [];
        $($("input[name='weekDay']:checked")).each(function (index, item) {
            WeekList.push(Number($(this).val()));
        });
        return WeekList;
    }
    /* 设置每日参与时段 */
    var GetDPTList = function () {
        var dptlist = [];
        if ($("#ck_IsSetDPTList").is(":checked")) {
            if ($("#txt_TimeBegin1").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin1").val() + ":00");
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd1").val() + ":59");
                dptlist.push(dailyPartTime);
            }
            if ($("#txt_TimeBegin2").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val() + ":00");
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val() + ":59");
                dptlist.push(dailyPartTime);
            }
        }
        return dptlist;
    };
    /* 判断每日参与时段重复 */
    var GetDPTListRepeat = function () {
        if ($("#ck_IsSetDPTList").is(":checked")) {
            if ($("#txt_TimeBegin1").val().length > 0) {
                var dailyPartTime1 = {};
                dailyPartTime1.TimeBegin = CharReplace($("#txt_TimeBegin1").val() + ":00");
                dailyPartTime1.TimeEnd = CharReplace($("#txt_TimeEnd1").val() + ":59");
                if (dailyPartTime1.TimeBegin > dailyPartTime1.TimeEnd) {
                    $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                    $('#divShow').modal('show');
                    return false;
                }
                if ($("#txt_TimeBegin2").val().length > 0) {
                    var dailyPartTime = {};
                    dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val() + ":00");
                    dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val() + ":59");
                    if (dailyPartTime.TimeBegin > dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeBegin >= dailyPartTime.TimeBegin && dailyPartTime1.TimeBegin <= dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeEnd >= dailyPartTime.TimeBegin && dailyPartTime1.TimeEnd < dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeBegin <= dailyPartTime.TimeBegin && dailyPartTime1.TimeEnd >= dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                }

            }
            if ($("#txt_TimeBegin2").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val());
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val());
                if (dailyPartTime.TimeBegin > dailyPartTime.TimeEnd) {
                    $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                    $('#divShow').modal('show');
                    return false;
                }
            }
        }
        return true;
    };
    /* 替换时分秒里面的字母 */
    var CharReplace = function (strValue) {
        if (strValue != "") {
            return strValue.replace(/h/g, 0).replace(/m/g, 0).replace(/s/g, 0);
        } else {
            return strValue;
        }
    }
    /* 基础规则信息必填 */
    var BasicRequired = function () {
        var form = {};
        form.ID = $("#hidIBRID").val();
        form.MallID = $("#hidMallID").val();
        form.GroupID = $("#hidMGroupID").val();
        form.LevelType = $("#hidLevelType").val();
        form.Sort = $("#txt_Sort").val();
        /* 活动名称 */
        form.Name = $("#txt_BaseName").val().trim();
        if (form.Name == "") {
            return checkNoShow("请填写活动名称");
        }
        /* 列表图片 */
        if ($("#PictureOne").val().replace(/\s/g, "") == "") {
            return checkNoShow("请选择列表图片");
        }
        form.PictureOne = $("#PictureOne").val();

        form.UseRank = $("#cb_UseRank").is(":checked");

        /* 活动时间 */
        if ($("#txtEnableTime").val().replace(/\s/g, "") == "") {
            return checkNoShow("请选择活动时间");
        }
        var enableTimeArr = $("#txtEnableTime").val().split("~");
        if (enableTimeArr.length == 2) {
            form.EnableBeginTime = enableTimeArr[0];
            form.EnableEndTime = enableTimeArr[1];
        }
        /* 展示时间 */
        if ($("#txtShowTime").val().replace(/\s/g, "") == "") {
            return checkNoShow("请选择展示时间");
        }
        var showTimeArr = $("#txtShowTime").val().split("~");
        if (showTimeArr.length == 2) {
            form.ShowBeginTime = showTimeArr[0];
            form.ShowEndTime = showTimeArr[1];
        }
        /* 活动说明 */
        if ($("#txt_Explain").val().replace(/\s/g, "") == "") {
            return checkNoShow("请填写活动说明");
        }
        form.Explain = $("#txt_Explain").val().replace(/"/g, "'");
        // form.Explain = window.filterXSSVal(form.Explain);
        /*获取计算规则*/
        var radio_Rule = $('input[name="ckCalculationBaseRule"]:checked').val();
        switch (radio_Rule) {
            case "1":
                form.IsActivityHeapConsume = true;
                form.IsEverydayHeapConsume = false;
                form.IsSingleConsume = false;
                break;
            case "2":
                form.IsActivityHeapConsume = false;
                form.IsEverydayHeapConsume = true;
                form.IsSingleConsume = false;
                break;
            case "3":
                form.IsActivityHeapConsume = false;
                form.IsEverydayHeapConsume = false;
                form.IsSingleConsume = true;
                break;
        }

        /* 参与时段 */
        var getWeekList = GetWeekList();
        if (getWeekList.length == 0) {
            return checkNoShow("请选择参与时段");
        }
        form.WeekList = getWeekList;

        /* 设置每日参与时段 */
        if ($("#ck_IsSetDPTList").is(":checked") && GetDPTList().length < 1) {
            return checkNoShow("请选择每日参与时段");
        }
        /*获取每日时段的值*/
        if ($("#ck_IsSetDPTList").is(":checked")) {
            form.IsSetDPTList = true;
            /*每日交叉值*/
            var repeatDPT = GetDPTListRepeat();
            if (!repeatDPT) {
                $("#btnSave").attr("disabled", false);
                return false;
            }
            form.DPTList = GetDPTList();


        } else {
            form.IsSetDPTList = false;
            form.DPTList = [];
        }

        /* 计算方式 */
        if ($("#cb_ConsumeQuota").is(":checked") == false && $("#cb_IsConsumeNumber").is(":checked") == false) {
            return checkNoShow("请选择计算方式");
        }
        /* 按消费金额 */
        if ($("#cb_ConsumeQuota").is(":checked") == true) {
            form.IsConsumeQuota = true;
            var radio_cb_CalculationRule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_cb_CalculationRule) {
                case "1":
                    form.IsConsumeMoney = true;
                    break;
                case "2":
                    form.IsConsumeScore = true;
                    break;
            }
        }
        /* 按消费笔数*/
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            form.IsConsumeNumber = true;
        }
        /* 额外参与机会 */
        if ($("#cb_IsExtraChance").is(":checked")) {
            form.IsExtraChance = true;
            form.ExtraChanceExplain = $("#txt_ExtraChanceExplain").val();
            if (form.ExtraChanceExplain.replace(/\s/g, "") == "") {
                return checkNoShow("请输入额外机会获得说明");
            }
        }
        /* 选择商场 */
        if (isGroupMode) {
            form.JoinMallList = groupIncentiveGlobalMasl.joinMallList;
            if (!form.JoinMallList || form.JoinMallList.length <= 0) {
                return checkNoShow("请选择参与商场");
            }
        }

        /* 规则层级 */
        var ruleLevel = $("#sel_RuleLevel").val();
        form.RuleLevel = ruleLevel;
        if (isGroupMode) {
            //2商家；3业态；
            var isNotAllowedSave = false;
            var warningText = "";
            if (ruleLevel == "2" || ruleLevel == "3") {
                var warningTypeText = ruleLevel == "2" ? "商户" : (ruleLevel == "3" ? "业态" : "");
                // 每个商场都必须选择业态或商户
                groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
                    if (!mall.selectIDs || mall.selectIDs.length <= 0) {
                        isNotAllowedSave = true;
                        warningText += "[" + mall.Name + "]";
                    }
                });
                warningText += warningTypeText;
            }
            if (isNotAllowedSave) {
                return checkNoShow("请选择" + warningText + "数据");
            }
            switch (ruleLevel) {
                case "2":
                    form.JoinShopList = GetSelShopListForGroup();
                    break;
                case "3":
                    form.JoinYeTaiList = GetSelYeTaiListForGroup();
                    break;
            }
        } else {
            //2商家；3业态；
            if (ruleLevel == "2" && Edit.ShopIDList == "") {
                return checkNoShow("请选择规则层级商户数据");
            }
            if (ruleLevel == "3" && Edit.CommercialTypeIDList == "") {
                return checkNoShow("请选择规则层级业态数据");
            }
            if (ruleLevel == "4" && Edit.StreetIDs == "") {
                return checkNoShow("请选择规则层级街区数据");
            }

            switch (ruleLevel) {
                case "2":
                    form.JoinShopList = GetSelShopList();
                    break;
                case "3":
                    form.JoinYeTaiList = GetSelYeTaiList();
                    break;
                case "4":
                    form.JoinStreetList = GetSelStreetList();
                    break;
            }
        }
        return form;
    };
    /* 验证不通过时的提示展示操作 */
    var checkNoShow = function (msg) {
        $("#divMsg2").html(msg);
        $('#divShow').modal('show');
        $("#btnSave").attr("disabled", false);
        return false;
    };
    /* 获取选择商家数据 */
    var GetSelShopList = function () {
        var JoinShopList = [];
        $(Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',')).each(function (index, item) {
            var JoinShop = {};
            JoinShop.ID = item;
            $(Edit.ShopList.data).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinShop.Name = item0.Name;
                    JoinShop.Logo = item0.Logo;
                }
            });
            JoinShopList.push(JoinShop);
        });
        return JoinShopList;
    }
    /* 获取选择的业态数据 */
    var GetSelYeTaiList = function () {
        var JoinYeTaiList = [];
        $(Edit.CommercialTypeIDList.substring(0, Edit.CommercialTypeIDList.length - 1).split(',')).each(function (index, item) {
            var JoinYeTai = {};
            JoinYeTai.ID = item;
            $(Edit.ShopList.data2).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinYeTai.Name = item0.Name;
                }
            });
            JoinYeTaiList.push(JoinYeTai);
        });
        return JoinYeTaiList;
    }
    /* 获取选择的街区数据 */
    var GetSelStreetList = function () {
        var JoinStreetList = [];
        $(Edit.StreetIDs.substring(0, Edit.StreetIDs.length - 1).split(',')).each(function (index, item) {
            var JoinStreet = {};
            JoinStreet.ID = item;
            $(Edit.ShopList.data3).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinStreet.Name = item0.Name;
                }
            });
            JoinStreetList.push(JoinStreet);
        });
        return JoinStreetList;
    }
    /* 获取选择商家数据 - 集团版 */
    var GetSelShopListForGroup = function () {
        var JoinShopList = [];
        groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
            mall.selectIDs.forEach(function (item) {
                var JoinShop = {
                    ID: item,
                    MallID: mall.ID
                };
                var shopList = groupIncentiveShopGlobalMasl.busines_shopListGroup.find(x => x.ID === mall.ID);
                if (shopList && shopList.busines_shopList && shopList.busines_shopList.Data) {
                    var shopItem = shopList.busines_shopList.Data.find(x => x.ID === Number(item));
                    if (shopItem) {
                        JoinShop.Name = shopItem.Name;
                        JoinShop.Logo = shopItem.Logo;
                    }
                }
                JoinShopList.push(JoinShop);
            })
        });
        return JoinShopList;
    }
    /* 获取选择业态数据 - 集团版 */
    var GetSelYeTaiListForGroup = function () {
        var JoinYeTaiList = [];
        groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
            mall.selectIDs.forEach(function (item) {
                var JoinShop = {
                    ID: item,
                    MallID: mall.ID
                };
                var shopList = groupIncentiveShopGlobalMasl.busines_shopListGroup.find(x => x.ID === mall.ID);
                if (shopList && shopList.busines_shopList && shopList.busines_shopList.Data2) {
                    var yeTaiItem = shopList.busines_shopList.Data2.find(x => x.ID === Number(item));
                    if (yeTaiItem) {
                        JoinShop.Name = yeTaiItem.Name;
                    }
                }
                JoinYeTaiList.push(JoinShop);
            })
        });
        return JoinYeTaiList;
    }
    /* 满赠要求 */
    var IncentiveR = function () {
        /*按消费额度*/
        if ($("#cb_ConsumeQuota").is(":checked") == true) {
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            if ($("#txt_ConsumeMoney").val().replace(/\s/g, "") == "" || $("#txt_ConsumeMoney").val().replace(/\s/g, "") == "0") {
                if (radio_Rule == "1") {
                    return checkNoShow("请填消费金额");
                } else {
                    return checkNoShow("请填消费积分");
                }
            }
        }
        /*按消费笔数*/
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            if ($("#txt_ConsumeNumber").val().replace(/\s/g, "") == "" || $("#txt_ConsumeNumber").val().replace(/\s/g, "") == "0") {
                return checkNoShow("请填消费笔数");
            }
        }

        return true;
    };
    /* 会员限制 */
    var GetCardTypeList = function () {
        var CardTypeList = [];
        $($("input[name='ckb_CardType']:checked")).each(function (index, item) {
            var cardType = {};
            cardType.ID = $(this).val();
            cardType.Name = $(this)[0].dirName;
            CardTypeList.push(cardType);
        });
        return CardTypeList;
    }
    /* 高级规则信息必填 */
    var BasicRuleRequired = function () {
        var form = {};
        form.MallID = $("#hidMallID").val();
        form.GroupID = $("#hidMGroupID").val();
        form.IBRID = $("#hidIBRID").val();
        form.ID = $("#hidRuleID").val();
        /* 活动名称 */
        if ($("#txt_RuleName").val().replace(/\s/g, "") == "") {
            return checkNoShow("请填写规则名称");
        }
        form.Name = $("#txt_RuleName").val().replace(/\s/g, "");
        /* 满赠要求 */
        if (!IncentiveR()) {
            $("#btnSave").attr("disabled", false);
            return false;
        }
        /* 消费金额 */
        var isAdot = false;
        if ($("#cb_ConsumeQuota").is(":checked") == true) {
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_Rule) {
                case "1":
                    if ($("#txt_ConsumeMoney").val().replace(/\s/g, "") == "" || Number($("#txt_ConsumeMoney").val().replace(/\s/g, "")) <= 0) {
                        checkNoShow("请填写消费金额值");
                        isAdot = true;
                    }
                    form.ConsumeMoney = parseFloat($("#txt_ConsumeMoney").val());
                    form.ConsumeMoneyMax = $("#txt_ConsumeMoneyMax").val();
                    break;
                case "2":
                    if ($("#txt_ConsumeMoney").val().replace(/\s/g, "") == "" || Number($("#txt_ConsumeMoney").val().replace(/\s/g, "")) <= 0) {
                        checkNoShow("请填写消费积分值");
                        isAdot = true;
                    }
                    form.ConsumeScore = parseFloat($("#txt_ConsumeMoney").val());
                    form.ConsumeScoreMax = $("#txt_ConsumeMoneyMax").val();
                    break;
            }
        }
        /*消费金额必填*/
        if (isAdot) {
            return false;
        }

        /* 消费笔数 */
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            if ($("#txt_ConsumeNumber").val().replace(/\s/g, "") == "" || Number($("#txt_ConsumeNumber").val().replace(/\s/g, "")) < 1) {
                return checkNoShow("请填写消费笔数");
            }
            form.ConsumeNumber = parseInt($("#txt_ConsumeNumber").val());
            form.ConsumeNumberMax = $("#txt_ConsumeNumberMax").val();
        }

        //消费要求中，填写了小于等于值，但是比 大于等于值 要小
        if (form.ConsumeMoneyMax > 0 && form.ConsumeMoneyMax < form.ConsumeMoney) {
            return checkNoShow("消费金额的上限值不能小于下限值");
        }
        if (form.ConsumeScoreMax > 0 && form.ConsumeScoreMax < form.ConsumeScore) {
            return checkNoShow("消费积分的上限值不能小于下限值");
        }
        if (form.ConsumeNumberMax > 0 && form.ConsumeNumberMax < form.ConsumeNumber) {
            return checkNoShow("消费笔数的上限值不能小于下限值");
        }


        /* 参与名额 */
        if ($("#txt_JoinCount").val().replace(/\s/g, "") == "" || Number($("#txt_JoinCount").val().replace(/\s/g, "")) < 1) {
            //当编辑时，允许将参与名额改为0
            if (form.IBRID <= 0) {
                return checkNoShow("请填写参与名额");
            }
        }
        form.JoinCount = $("#txt_JoinCount").val().replace(/\s/g, "");
        //隐藏参与名额
        form.HideJoinCount = $("#ckb_HideJoinCount").is(':checked');

        /* 会员限制 */
        if (!isGroupMode) {
            var getCardTypeList = GetCardTypeList();
            if (getCardTypeList.length < 1) {
                return checkNoShow("请选择会员限制");
            }
            form.JoinCardTypeList = getCardTypeList;
            if (getCardTypeList.length == Number($("#hidCardTypeLength").val())) {
                form.IsAllCardType = true;
            } else {
                form.IsAllCardType = false;
            }
        }

        /* 参与活动小票*/
        var ra_JoinActivityTicket = $('input[name="ra_JoinActivityTicket"]:checked').val();
        form.JoinActivityTicket = ra_JoinActivityTicket;

        /* 扣减积分 */
        if ($("#cb_IsPwdForVerify").is(":checked") == true && ($("#txt_SubtractScore").val().replace(/\s/g, "") == "" || Number($("#txt_SubtractScore").val().replace(/\s/g, "")) < 1)) {
            return checkNoShow("请填写扣减积分值");
        }
        if ($("#cb_IsPwdForVerify").is(":checked") == true) {
            /* 扣减积分 */
            form.IsSubtractScore = true;
            form.SubtractScore = $("#txt_SubtractScore").val().replace(/\s/g, "");
        }
        /* 参与限制 每日2,活动期间3 */
        form.JoinCountLimit = $("#sel_JoinCountLimit").val();
        form.JoinLimitCount = Number($("#txt_JoinLimitCount").val());
        if (form.JoinCountLimit != "1" && form.JoinLimitCount == 0 && !$("#cb_IsExtraChance").is(":checked")) {
            return checkNoShow("当前不支持额外参与机会，参与次数必须大于0");
        }
        /* 每次领取数量 */
        form.ReceiveLimit = $("#sel_ReceiveLimitType").val();
        if (form.ReceiveLimit == "3" && ($("#txt_ReceiveLimitCount").val().replace(/\s/g, "") == "" || $("#txt_ReceiveLimitCount").val().replace(/\s/g, "") == "0")) {
            return checkNoShow("请填写领取数量限制");
        }
        form.ReceiveLimitCount = $("#txt_ReceiveLimitCount").val();
        /* 赠送内容 */
        if ($("#ck_IsSendScore").is(":checked") == false && $("#ck_IsSendLottery").is(":checked") == false && $("#ck_IsSendCoupon").is(":checked") == false) {
            return checkNoShow("请选择赠送内容");
        }
        /* 赠送内容积分 */
        if ($("#ck_IsSendScore").is(":checked") == true) {
            form.IsSendScore = true;
            if ($("#txt_SendScore").val().replace(/\s/g, "") == "" || Number($("#txt_SendScore").val().replace(/\s/g, "")) < 1) {
                return checkNoShow("请填写赠送积分值");
            }
            form.SendScore = $("#txt_SendScore").val();
        }
        /* 赠送内容抽奖机会 */
        if ($("#ck_IsSendLottery").is(":checked") == true) {
            form.IsSendLottery = true;
            //判断是否选择了抽奖
            var selLotterList = GetSelLotteryList();
            if (selLotterList.length < 1) {
                return checkNoShow("请选择抽奖");
            }
            form.JoinLotteryList = selLotterList;
        }
        /* 赠送内容券 */
        if ($("#ck_IsSendCoupon").is(":checked") == true) {
            form.IsSendCoupon = true;
            //判断是否选择了券
            var selCouponList = GetSelCouponList();
            if (selCouponList.length < 1) {
                return checkNoShow("请选择需要投放的券");
            }
            form.JoinCouponList = selCouponList;
        }
        /*满赠要求 设置了最小值时，每次领取数量只能设置为“每人每次只可领一份(2)”*/
        if (form.ReceiveLimit != 2) {
            if (form.ConsumeMoneyMax > 0 || form.ConsumeScoreMax > 0 || form.ConsumeNumberMax > 0) {
                return checkNoShow("您在“满赠要求”设置了小于等于规则，“每次领取数量”只支持选择“每人每次只可领一份”");
            }
        }

        //权重排序
        form.Rank = $("#txt_Rank").val();

        return form;
    };
    /* 获取已选择的券 */
    var GetSelCouponList = function () {
        var selCouponList = [];
        $("#div_CouponList tbody tr").each(function (i, tr) {
            var couponRule = {
                GUID: $(tr).find('input[data-name="GUID"]').val(),
                CVRID: $(tr).find('input[data-name="CVRID"]').val(),
                Name: $(tr).find('span[data-name="td_CVName"]').text(),
                Type: $(tr).find('input[data-name="Type"]').val(),
                SendCount: $(tr).find('input[data-name="sendCount"]').val(),
                PICMID: $(tr).find('input[data-name="PICMID"]').val(),
                BeforSendCount: $(tr).find('input[data-name="BeforSendCount"]').val()
            };
            selCouponList.push(couponRule);
        });
        return selCouponList;
    };
    /* 打开选择券的弹层 */
    var ShowSelectCouponModal = function () { // TODO: 增加集团券的获取方式
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        $("#hxTitle").html("选择券");
        //$("#div_Modal_LotteryList").html("");
        App.blockUI(pageContent, false);
                App.unblockUI(pageContent);
                $("#div_Modal_SelectCoupon").css("zIndex", 999999);
                $('#div_Modal_SelectCoupon').modal('show');
        // var postUrl = Menu.siteUrl_Coupon + "api/coupon/CVRuleTemp/SelCVRule/List?";
        // if (isGroupMode) {
        //     postUrl += "mallID=0&mGroupID=" + $("#hidMGroupID").val();
        // } else {
        //     postUrl += "mallid=" + Menu.mallID;
        // }
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: postUrl,
        //     success: function (res) {
        //         $("#div_Modal_CouponList").html(res);
        //         App.unblockUI(pageContent);

        //         // 关键修复：禁用第一个模态框的 enforceFocus，避免影响 iframe 中的输入框
        //         var $prizeDivModal = $('#prizeDiv').data('bs.modal');
        //         if ($prizeDivModal) {
        //             $(document).off('focusin.bs.modal');
        //         }


        //         $("#div_Modal_SelectCoupon").css("zIndex", 999999);
        //         $('#div_Modal_SelectCoupon').modal('show');
        //     },
        //     error: function (res) {
        //         ShowError("加载数据失败!");
        //         App.unblockUI(pageContent);
        //     }
        // });
    };
    /* 打开选择抽奖的弹层 */
    //var ShowSelectLotteryModal = function () {
    //    //加载数据加载中图标
    //    var pageContent = $('#div_LotteryList');
    //    App.blockUI(pageContent, false);
    //    $("#div_Modal_CouponList").html("");
    //    $.ajax({
    //        type: "Get",
    //        xhrFields: { withCredentials: true },
    //        url: Menu.siteUrl_Lottery + "LotteryTemp/SelLottery/List?mallid=" + Menu.mallID,
    //        success: function (res) {
    //            $("#div_Modal_LotteryList").html(res);
    //            App.unblockUI(pageContent);
    //            $("#div_Modal_SelectLottery").css("zIndex", 999999);
    //            $('#div_Modal_SelectLottery').modal('show');
    //        },
    //        error: function (res) {
    //            ShowError("加载数据失败!");
    //            App.unblockUI(pageContent);
    //        }
    //    });
    //};
    // 初始化抽奖机会组件
    var initLottery = function () {
        var $iframe = $("#iframeLotteryPage");
        $iframe.attr("src", Menu.Site_MP_Lottery_V2 + "a/commpage/game?mallID=" + Menu.mallID + "&channelNo=26&key=" + Math.random());
        $iframe.on('load', function (e) {
            var LuckDrawType = 1;
            e.target.contentWindow.postMessage(
                {
                    type: "mp-pagemessage",
                    fromSource: { LuckDrawType }
                },
                "*"
            );
        });
        window.addEventListener("message", e => {
            let { type, fromSource, searchData } = e.data;
            if (type === "mp-gamemessage") {
                lotterySelected = {
                    LotteryType: searchData.LotteryType,
                    LotteryTypeName: fromSource.LotteryTypeName,
                    LotteryID: fromSource.LotteryID,
                    LotteryName: fromSource.LotteryName,
                    StartTime: fromSource.StarTime,
                    EndTime: fromSource.EndTime,
                    LotteryTime: fromSource.LotteryTime,
                    LotteryUrl: fromSource.Url
                }
            }
        });
    };
    /* 打开选择V2抽奖的弹层 */
    var ShowSelectLotteryV2Modal = function () {
        $("#div_Modal_SelectLottery").modal("show");
    };

    /* 保存选择的券数据*/
    var SaveSelectCouponToPage = function () {
        var trIdName = "tr_CouponRule_ls_";
        //获取已经选择的券规则数据
        // var CouponRuleInfo = confirmOn();
        var CouponRuleInfo = document.getElementById('iFrame').contentWindow.confirmOn();
        if (CouponRuleInfo == "") {
            return;
        }
        //判断当前的券是否已经选择过
        var couponList = GetSelCouponList();
        if (couponList.length > 0) {
            for (var index in couponList) {
                if (couponList[index].CVRID == CouponRuleInfo.ID) {
                    $("#divMsg2").html("已经选择过相同的券");
                    $('#divShow').modal('show');
                    return;
                }
            }
        }
        if (couponList.length > 9) {
            $("#divMsg2").html("最多选择10张券");
            $('#divShow').modal('show');
        }

        var partakeCount = $("#txt_JoinCount").val();
        //判断选择的券是否库存充足
        if (CouponRuleInfo.StoreOverCount < Number(partakeCount)) {
            $("#divMsg2").html("您选择的券，可用库存不足，请选择可用库存大于或等于【" + Number(partakeCount) + "】的券");
            $('#divShow').modal('show');
            return;
        }

        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", trIdName + CouponRuleInfo.ID);
        html.find('td:eq(0)').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(1) span').html(CouponRuleInfo.Name);
        //html.find('td:eq(2)').html(CouponRuleInfo.YXQ);
        html.find('td:eq(2)').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(3) span').html(CouponRuleInfo.StoreOverCount);
        html.find('td:eq(4) span').html(Number(partakeCount));
        html.find('td:eq(4) span').attr("id", "td_StoreC" + CouponRuleInfo.ID);
        html.find('td:eq(5)').html("--");
        html.find('td:eq(6) span').html(CouponRuleInfo.MallOrShopName);
        html.find('td:eq(7)').html(CouponRuleInfo.IsPwdForVerify == true ? "是" : "否");
        html.find('td:eq(8) input:eq(0)').attr("id", "td_SendCount" + CouponRuleInfo.ID);
        html.find('td:eq(8) input:eq(0)').blur(function () {
            SendCountChange("td_StoreC" + CouponRuleInfo.ID, "td_SendCount" + CouponRuleInfo.ID);
        });
        html.find('td:eq(8) input:eq(1)').attr("value", CouponRuleInfo.ID);
        html.find('td:eq(8) input:eq(2)').attr("value", CouponRuleInfo.Type);
        html.find('td:eq(9) a:eq(0)').click(function () {
            DeleteCoupon((trIdName + CouponRuleInfo.ID), 0, true);
        });
        $("#tbody_CouponList").append(html);
        $('#div_Modal_SelectCoupon').modal('hide');
    };
    /* 获取已经选择的抽奖数据 */
    var GetSelLotteryList = function () {
        var selLotteyrList = [];
        $("#div_LotteryList tbody tr").each(function (i, tr) {
            var LotteryRule = {
                BIID: $(tr).find('span[data-name="td_lotteryID"]').text(),
                Name: $(tr).find('span[data-name="td_lotteryName"]').text(),
                SendCount: $(tr).find('input[data-name="td_LotteryChance"]').val(),
                LotteryType: $(tr).find('input[data-name="LotteryType"]').val(),
                Version: $(tr).find('input[data-name="Version"]').val(),
                LotteryUrl: $(tr).find('input[data-name="LotteryUrl"]').val()
            };
            selLotteyrList.push(LotteryRule);
        });
        return selLotteyrList;
    };
    /* 保存选择的抽奖数据V2 */
    var SaveSelectLotterToPageV2 = function () {
        //获取选择的抽奖数据
        if (lotterySelected == null || lotterySelected == {} || lotterySelected == undefined) {
            return;
        }

        var trIdName = "tr_LotteryRule_ls_";

        //判断当前的抽奖是否已经选择过
        var lotteryList = GetSelLotteryList();
        if (lotteryList.length > 0) {
            for (var index in lotteryList) {
                if (lotteryList[index].BIID == lotterySelected.LotteryID && lotteryList[index].LotteryType == lotterySelected.LotteryType) {
                    $("#divMsg2").html("已经选择过相同的抽奖");
                    $('#divShow').modal('show');
                    return;
                }
            }
        }

        //判断抽奖时间是否能覆盖满赠活动时间
        var txtenableTime = $("#txtEnableTime").val();
        if (txtenableTime != "") {
            var enableArr = txtenableTime.split("~");
            if (enableArr.length == 2) {
                var startTime = new Date(enableArr[0]);
                var endTime = new Date(enableArr[1]);
                var lotteryDisplayBegin = new Date(lotterySelected.StartTime);
                var lotteryDisplayEnd = new Date(lotterySelected.EndTime);
                if (!(lotteryDisplayBegin <= startTime && lotteryDisplayEnd >= endTime)) {
                    $("#divMsg2").html("您选择的抽奖在满赠活动时无法抽奖");
                    $('#divShow').modal('show');
                    return;
                }
            }
        }
        var html = $($("#template_Lottery").text()).clone();
        html.attr("id", trIdName + lotterySelected.LotteryID);
        html.find('td:eq(0) span').html(lotterySelected.LotteryTypeName);
        html.find('td:eq(1) span').html(lotterySelected.LotteryID);
        html.find('td:eq(2) span').html(lotterySelected.LotteryName);
        html.find('td:eq(3) span').html(util.dateFormat(lotterySelected.StartTime, "yyyy-MM-dd HH:mm:ss") + "至" + util.dateFormat(lotterySelected.EndTime, "yyyy-MM-dd HH:mm:ss"));
        html.find('td:eq(4) input:eq(1)').attr("value", lotterySelected.LotteryType);
        //新版抽奖
        html.find('td:eq(4) input:eq(2)').attr("value", 2);
        //抽奖url（C端点击跳转）
        html.find('td:eq(4) input:eq(3)').attr("value", lotterySelected.LotteryUrl);
        html.find('td:eq(5)').html("正常");
        html.find('td:eq(6) a:eq(0)').click(function () {
            DeleteLottery((trIdName + lotterySelected.LotteryID), lotterySelected.LotteryID, true);
        });
        $("#tbody_LotteryList").append(html);
        $('#div_Modal_SelectLottery').modal('hide');
    };

    /* 保存选择的抽奖数据 */
    //var SaveSelectLotterToPage = function () {
    //    var trIdName = "tr_LotteryRule_ls_";
    //    //获取已经选择的券规则数据
    //    var LotteryInfo = lotteryConfirmOn();
    //    if (LotteryInfo == "") {
    //        return; //
    //    }
    //    //判断当前的抽奖是否已经选择过
    //    var lotteryList = GetSelLotteryList();
    //    if (lotteryList.length > 0) {
    //        for (var index in lotteryList) {
    //            if (lotteryList[index].BIID == LotteryInfo.ID) {
    //                $("#divMsg2").html("已经选择过相同的抽奖");
    //                $('#divShow').modal('show');
    //                return;
    //            }
    //        }
    //    }

    //    //判断抽奖时间是否能覆盖满赠活动时间
    //    var txtenableTime = $("#txtEnableTime").val();
    //    if (txtenableTime != "") {
    //        var enableArr = txtenableTime.split("~");
    //        if (enableArr.length == 2) {
    //            var startTime = new Date(enableArr[0]);
    //            var endTime = new Date(enableArr[1]);
    //            var lotteryDisplayBegin = new Date(LotteryInfo.DisplayTimeBegin);
    //            var lotteryDisplayEnd = new Date(LotteryInfo.DisplayTimeEnd);
    //            if (!(lotteryDisplayBegin <= startTime && lotteryDisplayEnd >= endTime)) {
    //                $("#divMsg2").html("您选择的抽奖在满赠活动时无法抽奖");
    //                $('#divShow').modal('show');
    //                return;
    //            }
    //        }
    //    }
    //    var html = $($("#template_Lottery").text()).clone();
    //    html.attr("id", trIdName + LotteryInfo.ID);
    //    html.find('td:eq(0) span').html(LotteryInfo.TypeName);
    //    html.find('td:eq(1) span').html(LotteryInfo.ID);
    //    html.find('td:eq(2) span').html(LotteryInfo.Name);
    //    html.find('td:eq(3) span').html(util.dateFormat(LotteryInfo.DisplayTimeBegin, "yyyy-MM-dd HH:mm:ss") + "至" + util.dateFormat(LotteryInfo.DisplayTimeEnd, "yyyy-MM-dd HH:mm:ss"));
    //    html.find('td:eq(4) input:eq(1)').attr("value", LotteryInfo.Type);
    //    html.find('td:eq(5)').html("正常");
    //    html.find('td:eq(6) a:eq(0)').click(function () {
    //        DeleteLottery((trIdName + LotteryInfo.ID), LotteryInfo.ID, true);
    //    });
    //    $("#tbody_LotteryList").append(html);
    //    $('#div_Modal_SelectLottery').modal('hide');
    //};
    /* 删除抽奖 */
    var DeleteLottery = function (trId, id, isLocal) {
        if (confirm("一旦删除后不可恢复，确认删除吗？")) {
            if (isLocal) {
                $("#" + trId).remove();
                //LoadRuleList();
            } else {
                /* 删除抽奖数据 */
                var pageContent = $('#spShowTitle');
                App.blockUI(pageContent, false);
                var postData = {
                    baseRuleId: $("#hidIBRID").val(),
                    ruleId: $("#hidRuleID").val(),
                    putID: id,
                    mid: $("#hidMallID").val(),
                    isLotteryOrCoupon: true
                };
                $.ajax({
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    url: "/api/incentive/Incentive/DelIncentiveByPutID",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code != 1) {
                            $("#divMsg2").html(res.Message);
                            $("#divShow").modal('show');
                        } else {
                            $("#" + trId).remove();
                            LoadRuleList();
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });
            }
        }
    };
    /* 删除券 */
    var DeleteCoupon = function (trId, id, isLocal) {
        if (!isOnlyView && confirm("一旦删除后不可恢复，确认删除吗？")) {
            if (isLocal) {
                $("#" + trId).remove();
                //LoadRuleList();
            } else {
                /* 删除抽奖数据 */
                var pageContent = $('#spShowTitle');
                App.blockUI(pageContent, false);
                var postData = {
                    baseRuleId: $("#hidIBRID").val(),
                    ruleId: $("#hidRuleID").val(),
                    putID: id,
                    mid: $("#hidMallID").val(),
                    isLotteryOrCoupon: false
                };
                $.ajax({
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    url: "/api/incentive/Incentive/DelIncentiveByPutID",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code != 1) {
                            $("#divMsg2").html(res.Message);
                            $('#divShow').modal('show');
                        } else {
                            $("#" + trId).remove();
                            LoadRuleList();
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                    }
                });
            }
        }
    };
    /* 图片上传 */
    var handleImage = function () {
        App.uploadifive("BGPictureOneUploadify", "上传", 56, 25, "divBGPhotoUploadDiv", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileType.toLowerCase() != "jpg" && resJSON.fileType.toLowerCase() != "png") {
                        ShowError("图片格式不正确,仅支持jpg与png,请重新上传");
                        return false;
                    } else {
                        var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            debugger
                            if (pw != 750 || ph != 340) {
                                ShowError("请上传750像素*340像素的图片");
                                return false;
                            }
                            var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 640, 1);
                            $("#imgPictureOne").attr("src", src);
                            $("#PictureOne").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    /* 操作多选按钮 */
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    }
    /*初始化商家选择控件*/
    var InitShopList = function (JoinShopList) {
        Edit.ShopIDList = "";
        if (!jQuery.isEmptyObject(Edit.ShopList)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(Edit.ShopList.data2).each(function (index, item) {
                html += "<optgroup label='" + item.ID + "' text='" + item.Name + "'>";
                $(Edit.ShopList.data).each(function (index2, item2) {
                    if (item2.mct.ID == item.ID) {
                        //判断是否为修改时的初始化
                        if (jQuery.isEmptyObject(JoinShopList)) {
                            html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                        } else {
                            //判断当前商户是否为已经选择过的
                            $(JoinShopList).each(function (index3, item3) {
                                if (item3.ID == item2.ID) {
                                    isCheck = true;
                                }
                            });
                            //判断当前商户是否需要设置为选中状态
                            if (isCheck) {
                                html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                isCheck = false;
                            } else {
                                html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                            }
                        }
                    }
                });
                html += "</optgroup>";
            });
            $("#dll_Shop").html(html);
            //初始化商户选择控件
            $('#dll_Shop').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，存入集合
                    Edit.ShopIDList += t + ",";

                    // CVE.ShopVerification();
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合

                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            Edit.ShopIDList = Edit.ShopIDList.replace(item + ",", "");
                        });
                    }
                    else {
                        Edit.ShopIDList = Edit.ShopIDList.replace(t + ",", "");
                    }
                    //CVE.ShopVerification();
                }
            });
        }
    }
    /*初始化业态选择控件*/
    var InitCommercialType = function (JoinCommercialType) {
        Edit.CommercialTypeIDList = "";
        if (!jQuery.isEmptyObject(Edit.ShopList)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(Edit.ShopList.data2).each(function (index, item) {
                if (jQuery.isEmptyObject(JoinCommercialType)) {
                    html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                } else {
                    $(JoinCommercialType).each(function (index3, item3) {
                        if (item3.ID == item.ID) {
                            isCheck = true;
                        }
                    });
                    //判断当前业态是否需要设置为选中状态
                    if (isCheck) {
                        html += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                        isCheck = false;
                    } else {
                        html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    }
                }
            });
            $("#dll_CommercialType").html(html);
            //初始化商户选择控件
            $('#dll_CommercialType').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得业态ID，存入集合
                    Edit.CommercialTypeIDList += t + ",";

                    //CVE.ShopVerification();
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合

                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            Edit.CommercialTypeIDList = Edit.CommercialTypeIDList.replace(item + ",", "");
                        });
                    }
                    else {
                        Edit.CommercialTypeIDList = Edit.CommercialTypeIDList.replace(t + ",", "");
                    }
                }
            });

        }
    }
    /*初始化街区选择控件*/
    var InitStreet = function (StreetList) {
        Edit.StreetIDs = "";
        if (!jQuery.isEmptyObject(Edit.StreetIDs)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(Edit.ShopList.data3).each(function (index, item) {
                if (jQuery.isEmptyObject(StreetList)) {
                    html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                } else {
                    $(StreetList).each(function (index3, item3) {
                        if (item3.ID == item.ID) {
                            isCheck = true;
                        }
                    });
                    //判断当前业态是否需要设置为选中状态
                    if (isCheck) {
                        html += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                        isCheck = false;
                    } else {
                        html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    }
                }
            });
            $("#dll_Street").html(html);
            //初始化商户选择控件
            $('#dll_Street').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得业态ID，存入集合
                    Edit.StreetIDs += t + ",";

                    //CVE.ShopVerification();
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合

                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            Edit.StreetIDs = Edit.StreetIDs.replace(item + ",", "");
                        });
                    }
                    else {
                        Edit.StreetIDs = Edit.StreetIDs.replace(t + ",", "");
                    }
                }
            });
        }
    }

    /*初始化商家选择控件 - 集团版*/
    var InitShopListForGroup = function (JoinShopList) {
        groupIncentiveShopGlobalMasl.busines_mallList = [];
        groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
            item.selectIDs = [];
            if (JoinShopList && JoinShopList.length > 0) {
                JoinShopList.filter(x => x.MallID === item.ID).forEach(function (itemShop, index) {
                    item.selectIDs.push(itemShop.ID);
                });
            }
            groupIncentiveShopGlobalMasl.busines_mallList.push(item);
        });
        groupIncentiveShopGlobalMasl.ruleType = groupIncentiveShopGlobalMasl.ruleTypeShop;
        groupIncentiveShopGlobalMasl.init();
        setSelectShopNum(groupIncentiveShopGlobalMasl.busines_mallList);
    }
    /*初始化业态选择控件 - 集团版*/
    var InitCommercialTypeForGroup = function (JoinCommercialType) {
        groupIncentiveShopGlobalMasl.busines_mallList = [];
        groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
            item.selectIDs = [];
            if (JoinCommercialType && JoinCommercialType.length > 0) {
                JoinCommercialType.filter(x => x.MallID === item.ID).forEach(function (itemYeTai, index) {
                    item.selectIDs.push(itemYeTai.ID);
                });
            }
            groupIncentiveShopGlobalMasl.busines_mallList.push(item);
        });
        groupIncentiveShopGlobalMasl.ruleType = groupIncentiveShopGlobalMasl.ruleTypeYeTai;
        groupIncentiveShopGlobalMasl.init();
        setSelectShopNum(groupIncentiveShopGlobalMasl.busines_mallList);
    }
    var setSelectShopNum = function (busines_mallList) {
        var shopNum = 0;
        busines_mallList.forEach(function (item) {
            shopNum += item.selectIDs.length;
        });
        $("#selectedShopCount").text(shopNum);
    };

    /* 修改时规则层级变化 */
    var ruleLevelUpChange = function () {
        var dict = $("#sel_RuleLevel").val();
        switch (dict) {
            case "1":
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "2":
                if (isGroupMode) {
                    InitShopListForGroup(Edit.ModifyJoinShopList);
                } else {
                    InitShopList(Edit.ModifyJoinShopList);
                    IsSelShopIDList(Edit.ModifyJoinShopList);
                }
                $("#divShop_2").show();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "3":
                if (isGroupMode) {
                    InitCommercialTypeForGroup(Edit.ModifyJoinYeTaiList);
                } else {
                    InitCommercialType(Edit.ModifyJoinYeTaiList);
                    IsSelCommercialType(Edit.ModifyJoinYeTaiList);
                }
                $("#divShop_2").hide();
                $("#divCommercialType_3").show();
                $("#divStreet_3").hide();
                break;
            case "4":
                if (isGroupMode) {
                    // 集团层无街区
                } else {
                    InitStreet(Edit.ModifyJoinStreetList)
                    IsSelStreet(Edit.ModifyJoinStreetList)
                }
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").show();
                break;

        }
    };
    /* 已选择商户数据 */
    var IsSelShopIDList = function (ModifyJoinShopList) {
        if (!jQuery.isEmptyObject(ModifyJoinShopList)) {
            var _shopIdList = "";
            $(ModifyJoinShopList).each(function (index3, item3) {
                _shopIdList += item3.ID + ",";
            });
            Edit.ShopIDList = _shopIdList;
        }
    };
    /* 已选择业态数据 */
    var IsSelCommercialType = function (yeTaiTaiLis) {
        if (!jQuery.isEmptyObject(yeTaiTaiLis)) {
            var _yeTaiIdList = "";
            $(yeTaiTaiLis).each(function (index3, item3) {
                _yeTaiIdList += item3.ID + ",";
            });
            //if (_yeTaiIdList != "") {
            //    _yeTaiIdList = _yeTaiIdList.substr(1);
            //}
            Edit.CommercialTypeIDList = _yeTaiIdList;
        }
    };

    /* 已选择街区数据 */
    var IsSelStreet = function (streetList) {
        if (!jQuery.isEmptyObject(streetList)) {
            var _streetIdList = "";
            $(streetList).each(function (index3, item3) {
                _streetIdList += item3.ID + ",";
            });
            Edit.StreetIDs = _streetIdList;
        }
    };

    /* 规则层级变更 */
    var ruleLevelChange = function () {
        var dict = $("#sel_RuleLevel").val();
        switch (dict) {
            case "1":
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "2":
                InitShopList(null);
                $("#divShop_2").show();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "3":
                InitCommercialType(null);
                $("#divShop_2").hide();
                $("#divCommercialType_3").show();
                $("#divStreet_3").hide();
                break;
            case "4":
                InitStreet(null)
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").show();
                break;
        }
    }
    /* 规则层级变更 - 集团版 */
    var ruleLevelChangeForGroup = function () {
        var dict = $("#sel_RuleLevel").val();
        $("#selectedShopCount").text("0");
        switch (dict) {
            case "1":
                $("#selectShopModal").hide();
                $("#selectedRuleType").text("全部商户");
                break;
            case "2":
                if (!groupIncentiveGlobalMasl.joinMallList || groupIncentiveGlobalMasl.joinMallList.length <= 0) {
                    $("#sel_RuleLevel").val("1");
                    return checkNoShow("请选择参与商场");
                }
                InitShopListForGroup(null);
                $("#selectShopModal").show();
                $("#selectedRuleType").text("商户");
                break;
            case "3":
                if (!groupIncentiveGlobalMasl.joinMallList || groupIncentiveGlobalMasl.joinMallList.length <= 0) {
                    $("#sel_RuleLevel").val("1");
                    return checkNoShow("请选择参与商场");
                }
                InitCommercialTypeForGroup(null);
                $("#selectShopModal").show();
                $("#selectedRuleType").text("业态");
                break;
        }
    }
    /* 保存基础规则信息 */
    var SaveBasicRule = function () {
        var formData = BasicRequired();
        //判断规则内容是否存在
        if (formData != false) {
            if ($("#tbRuleContent").html().replace(/\s/g, "") == "") {
                $("#divMsg2").html("请填写规则内容数据");
                $('#divShow').modal('show');
                App.unblockUI(pageContent);
                return false;
            }
            var pageContent = $("#divSetRule");
            App.blockUI(pageContent, false);
            var rqData = {
                entity: formData
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData.entity),
                contentType: 'application/json',
                url: "/api/incentive/Incentive/PostEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.Code != 1) {
                            $("#divMsg2").html(res.Message);
                            $('#divShow').modal('show');
                            $("#btn_Save").attr("disabled", false);
                        } else {
                            /* 跳转到列表 */
                            if (formData.MallID <= 0 && formData.GroupID > 0) {
                                window.location.href = window.ENV.SiteProxy+"/Group/Incentive/List?mGroupID=" + formData.GroupID + "&__its=1";
                            } else {
                                window.location.href = window.ENV.SiteProxy+"/Incentive/List?mallID=" + $("#hidMallID").val() + "&__its=1";
                            }
                        }
                    } else {
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }
    /* 保存高级规则 */
    var SaveRule = function () {
        var pageContent = $("#sel_ReceiveLimitType");
        $("#btnSave").attr("disabled", true);
        App.blockUI(pageContent, false);
        var formBaseData = BasicRequired();
        if (formBaseData != false) {
            var formData = BasicRuleRequired();
            if (formData != false) {
                var rqData = {
                    IbrId: $("#hidIBRID").val(),
                    Entity: formBaseData,
                    RuleEn: formData,
                    JoinCount: $("#hidJoinCount").val()
                };
                $.ajax({
                    type: "POST",
                    data: JSON.stringify(rqData),
                    contentType: 'application/json',
                    url: "/api/incentive/Incentive/PostRuleAdd",
                    success: function (res) {
                        $("#btnSave").attr("disabled", false);
                        App.unblockUI(pageContent);
                        if (res != null && res != "") {
                            if (res.Code != 1) {
                                //alert(res.mess);
                                $("#hidIBRID").val(res.Data.IbrId);
                                $("#divMsg2").html(res.Message);
                                $('#divShow').modal('show');
                                $("#btn_Save").attr("disabled", false);
                                if (res.isAllFail == false) {
                                    $("#prizeDiv").modal('hide');
                                    LoadRuleList();
                                }
                            } else {
                                $("#hidIBRID").val(res.Data.IbrId);
                                $("#divMsg2").html("保存成功");
                                $('#divShow').modal('show');
                                $("#btn_Save").attr("disabled", false);
                                //alert("保存成功！");
                                $("#prizeDiv").modal('hide');
                                LoadRuleList();
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        $("#btnSave").attr("disabled", false);
                    }
                });
            }
            App.unblockUI(pageContent);
        }
        App.unblockUI(pageContent);
    }
    /* 加载高级规则信息 */
    var LoadRuleList = function () {
        if ($("#hidIBRID").val() != "" && Number($("#hidIBRID").val()) > 0) {
            var pageContent = $('#formInfo');
            App.blockUI(pageContent, false);
            $("#tbRuleContent").html("");
            var postData = {
                mallID: $("#hidMallID").val(), // 集团版不需要mallID参数
                ibrId: $("#hidIBRID").val()
            };
            var postUrl = "/api/incentive/Incentive/GetRuleList";
            if (isGroupMode) {
                postData.mGroupID = $("#hidMGroupID").val();
                postUrl = "/api/incentive/Group/Incentive/GetRuleList";
            }
            var queryString = $.param(postData);
            postUrl += (postUrl.indexOf('?') === -1 ? '?' : '&') + queryString;
            $.ajax({
                type: "POST",
                contentType: 'application/json',
                url: postUrl,
                success: function (res) {
                    if (res.Code==1) {
                        $("#hidRuleCount").val(res.Data.Data.length);
                        var trIdName = "tr_RuleContent_tr_";
                        $("#tbRuleContent").html("");
                        if (res.Data.Data.length > 0) {
                            res.Data.Data.forEach(function (ruleItem) {
                                var html = $($("#template_RuleContent").text()).clone();
                                html.attr("id", trIdName + ruleItem.ID);
                                html.find('td:eq(0) span').html(ruleItem.Name);
                                html.find('td:eq(0) span').attr("data-original-title", ruleItem.Name);
                                /* 满赠要求描述 开始 */
                                html.find('td:eq(1)').html(ruleItem.IncentiveAsk);
                                /* 满赠要求结束 */
                                if (!ruleItem.IsDraft) {
                                    html.find('td:eq(2)').html(ruleItem.StateDesc);
                                } else {
                                    html.find('td:eq(2)').html("草稿");
                                }
                                html.find('td:eq(3) a:eq(0)').html(ruleItem.Rank);
                                html.find('td:eq(3) a:eq(0)').click(function () {
                                    editRankShow(ruleItem.ID, this);
                                });
                                html.find('td:eq(4) a:eq(0)').click(function () {
                                    EditRule(ruleItem.ID);
                                });
                                if ($("#hidIsStart").val() == "1")//未开始
                                {
                                    html.find('td:eq(4) a:eq(1)').click(function () {
                                        DelRule(ruleItem.ID);
                                    });
                                } else {
                                    html.find('td:eq(4) a:eq(1)').attr("style", "display:none");
                                }
                                $("#tbRuleContent").append(html);
                            })
                        }
                        $('.cvr-tooltip').tooltip();
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    //修改子规则权重排序弹窗
    var iar_that;
    var editRankShow = function (id, e) {
        iar_that = e;
        $("#txt_update_Rank").val($(iar_that).text());
        $("#txt_update_Rank").data("id", id);
        $("#divUpdateRank").modal('show');
    }

    //修改子规则权重排序
    var editRank = function () {
        var rank = $("#txt_update_Rank").val();
        var id = $("#txt_update_Rank").data("id");

        var pageContent = $('#btn_rank_save');
        App.blockUI(pageContent, false);

        var data = {
            MallID: $("#hidMallID").val(),
            MGroupID: $("#hidMGroupID").val(),
            IARID: id,
            Rank: rank
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(data),
            contentType: 'application/json',
            url: "/api/incentive/Incentive/UpdateRank",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    $("#divUpdateRank").modal('hide');
                    App.showTips("操作成功", 3000);
                    $(iar_that).html(rank);
                }
                else {
                    App.showTips(res.Message, 10000);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 日期加减天数 */
    var getNewDay = function (dateTemp, days, isPlus) {
        var strData = dateTemp.substring(0, 10);
        var time = dateTemp.substring(10);
        var dateTempArr = strData.split("-");
        var nDate = new Date(dateTempArr[1] + '-' + dateTempArr[2] + '-' + dateTempArr[0]); //转换为MM-DD-YYYY格式    
        var millSeconds = 0;
        if (isPlus) {
            millSeconds = Math.abs(nDate) + (days * 24 * 60 * 60 * 1000);
        } else {
            millSeconds = Math.abs(nDate) - (days * 24 * 60 * 60 * 1000);
        }
        var rDate = new Date(millSeconds);
        var year = rDate.getFullYear();
        var month = rDate.getMonth() + 1;
        if (month < 10) month = "0" + month;
        var date = rDate.getDate();
        if (date < 10) date = "0" + date;
        return (year + "-" + month + "-" + date + time);
    }
    /* 查询基础规则 */
    var GetBaseRule = function () {
        if ($("#hidIBRID").val() == "0") {
            ClearRule(null, 0);
        } else {
            var pageContent = $('#btnAddRuleContent');
            App.blockUI(pageContent, false);
            var postData = {
                birid: $("#hidIBRID").val()
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json',
                url: "/api/incentive/Incentive/GetBaseRuleByID",
                success: function (res) {
                    if (res.Code==1) {
                        ClearRule(res.data, 1);
                    }
                    App.unblockUI(pageContent);
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }
    /* 清空高级规则 */
    var ClearRule = function (data, isadd) {
        isEnable(false);
        $(".modal-backdrop").removeClass("modal-backdrop");
        $("#hidRuleID").val(0);
        $("#txt_RuleName").val("");
        $("#txt_ConsumeMoney").val("");
        $("#txt_ConsumeMoneyMax").val("");
        $("#txt_ConsumeNumber").val("");
        $("#txt_ConsumeNumberMax").val("");
        $("#txt_JoinCount").val("");
        $("#txt_Rank").val("");
        $("#sp_JoinOver").html("");
        $("#hidJoinCount").val(0);
        //隐藏参与名额取消选中
        if ($("#ckb_HideJoinCount").is(":checked") == true) {
            $("#ckb_HideJoinCount").click();
        }
        consumeMoreSettingRestore();    //还原 满赠要求 更多设置
        if (isadd == 1) {
            //与数据库中保存的值对比
            if (data.IsConsumeQuota) {
                if ($("#cb_ConsumeQuota").is(":checked") == false) {
                    $("#cb_ConsumeQuota").click();
                }
                $("#divIsConsumeMoney").show();
                if (data.IsConsumeMoney) {
                    if ($("#cb_CalculationRule1").is(":checked") == false) {
                        $("#cb_CalculationRule1").click();
                        $("#cb_CalculationRule2").parent().attr("class", "");
                        $("#cb_CalculationRule1").parent().attr("class", "checked");
                    }
                    $("#sp_ConsumeQuota").html("消费金额大于等于");
                    $("#txt_ConsumeMoney").val("");
                    $("#txt_ConsumeMoneyMax").val("");
                    $("#sp_Amount").show();
                } else if (data.IsConsumeScore) {
                    if ($("#cb_CalculationRule2").is(":checked") == false) {
                        $("#cb_CalculationRule2").click();
                        $("#cb_CalculationRule1").parent().attr("class", "");
                        $("#cb_CalculationRule2").parent().attr("class", "checked")
                    }
                    $("#sp_ConsumeQuota").html("消费积分大于等于");
                    $("#txt_ConsumeMoney").val("");
                    $("#txt_ConsumeMoneyMax").val("");
                    $("#sp_Amount").hide();
                }
            } else {
                if ($("#cb_ConsumeQuota").is(":checked") == true) {
                    $("#cb_ConsumeQuota").click();
                }
            }
            if (data.IsConsumeNumber) {
                if ($("#cb_IsConsumeNumber").is(":checked") == false) {
                    $("#cb_IsConsumeNumber").click();
                }
                $("#txt_ConsumeNumber").val("");
                if (data.IsConsumeQuota) {
                    $("#sp_qie").show();
                } else {
                    $("#sp_qie").hide();
                }
                $("#ConsumeNumberDiv").show();
            } else {
                if ($("#cb_IsConsumeNumber").is(":checked") == true) {
                    $("#cb_IsConsumeNumber").click();
                }
                $("#ConsumeNumberDiv").hide();
                $("#sp_qie").hide();
            }
        } else {
            if ($("#cb_ConsumeQuota").is(":checked") == true) {
                $("#divIsConsumeMoney").show();
                var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
                switch (radio_Rule) {
                    case "1":
                        $("#sp_ConsumeQuota").html("消费金额大于等于");
                        $("#txt_ConsumeMoney").val("");
                        $("#txt_ConsumeMoneyMax").val("");
                        $("#sp_Amount").show();
                        break;
                    case "2":
                        $("#sp_ConsumeQuota").html("消费积分大于等于");
                        $("#txt_ConsumeMoney").val("");
                        $("#txt_ConsumeMoneyMax").val("");
                        $("#sp_Amount").hide();
                        break;
                }
            }
            /* 按消费笔数 */
            if ($("#cb_IsConsumeNumber").is(":checked") == true) {

                $("#txt_ConsumeNumber").val("");
                if ($("#cb_ConsumeQuota").is(":checked") == true) {
                    $("#sp_qie").show();
                } else {
                    $("#sp_qie").hide();
                }
                $("#ConsumeNumberDiv").show();
            }

        }
        if ($("#cb_IsPwdForVerify").is(":checked") == true) {
            $("#cb_IsPwdForVerify").click();
        }
        $("#txt_SubtractScore").val("");
        $("#txt_JoinLimitCount").val("");
        $("#txt_ReceiveLimitCount").val("");
        if ($("#ck_IsSendScore").is(":checked") == true) {
            $("#ck_IsSendScore").click();
        }
        $("#txt_SendScore").val("");
        if ($("#ck_IsSendLottery").is(":checked") == true) {
            $("#ck_IsSendLottery").click();
        }
        $("#tbody_LotteryList").html("");

        if ($("#ck_IsSendCoupon").is(":checked") == true) {
            $("#ck_IsSendCoupon").click();
        }
        //参与活动小票清空，默认选择第一个-活动期间小票
        $($("input[name='ra_JoinActivityTicket']")).each(function (index, item) {
            if (index == 0) {
                if ($(this).is(":checked") == false) {
                    $(this).click();
                }
                $(this).parent().attr("class", "checked");
            }
            else {
                if ($(this).is(":checked") == true) {
                    $(this).click();
                }
                $(this).parent().attr("class", "");
            }
        });

        $("#tbody_CouponList").html("");
    };
    /* 文本框不可用 */
    var isEnable = function (flag) {
        $("#prizeDiv input").attr("disabled", flag);
        $("#prizeDiv select").attr("disabled", flag);
        $("#cb_IsPwdForVerify").attr("disabled", flag);
        if (flag) {
            $("#sel_IsSubtractScore").addClass("deactivate");
        } else {
            $("#sel_IsSubtractScore").removeClass("deactivate");
        }
    }

    /*显示高级规则*/
    var showRule = function (data, data1, data2) {
        ClearRule();
        $("#hidRuleID").val(data.ID);
        $("#txt_RuleName").val(data.Name);
        //满赠要求拼接 如果按消费额度
        if ($("#cb_ConsumeQuota").is(":checked") == true) {
            $("#divIsConsumeMoney").show();
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_Rule) {
                case "1":
                    $("#sp_ConsumeQuota").html("消费金额大于等于");
                    $("#txt_ConsumeMoney").val(data.ConsumeMoney);
                    $("#txt_ConsumeMoneyMax").val(data.ConsumeMoneyMax);
                    $("#sp_Amount").show();
                    break;
                case "2":
                    $("#sp_ConsumeQuota").html("消费积分大于等于");
                    $("#txt_ConsumeMoney").val(data.ConsumeScore);
                    $("#txt_ConsumeMoneyMax").val(data.ConsumeScoreMax);
                    $("#sp_Amount").hide();
                    break;
            }
        }
        /* 按消费笔数 */
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            if ($("#cb_ConsumeQuota").is(":checked") == true) {
                $("#sp_qie").show();
            } else {
                $("#sp_qie").hide();
            }
            $("#txt_ConsumeNumber").val(data.ConsumeNumber);
            $("#txt_ConsumeNumberMax").val(data.ConsumeNumberMax);
            $("#ConsumeNumberDiv").show();
        }
        //设置过小于等于，则直接显示“更多设置”
        if (data.ConsumeMoneyMax > 0 || data.ConsumeScoreMax > 0 || data.ConsumeNumberMax > 0) {
            consumeMoreSettingClick();
        }

        $("#txt_JoinCount").val(data.JoinCount);
        $("#hidJoinCount").val(data.JoinCount);
        $("#sp_JoinOver").html("(当前已参与名额:" + (data.JoinCount - data.StoreOverJoinCount) + ")");
        //隐藏参与名额
        if (data.HideJoinCount == true != $("#ckb_HideJoinCount").is(":checked")) {
            $("#ckb_HideJoinCount").click();
        }

        $("#txt_Rank").val(data.Rank);
        /* 会员卡限制 */
        $($("input[name='ckb_CardType']")).each(function (index, item) {
            var checkValue = $(this).val();
            var isCheck = false;
            data.JoinCardTypeList.forEach(function (item1) {
                if (checkValue == item1.ID) {
                    isCheck = true;
                }
            });
            if (isCheck) {
                if ($(this).is(":checked") == false) {
                    $(this).click();
                }
            } else {
                if ($(this).is(":checked") == true) {
                    $(this).click();
                }
            }
        });
        /* 会员卡数量 */
        //$("#hidCardTypeLength").val(data.JoinCardTypeList.length);
        /*扣减积分*/
        if (data.IsSubtractScore == true) {
            if ($("#cb_IsPwdForVerify").is(":checked") == false) {
                $("#cb_IsPwdForVerify").click();
            }
            $("#txt_SubtractScore").val(data.SubtractScore);
        } else {
            if ($("#cb_IsPwdForVerify").is(":checked") == true) {
                $("#cb_IsPwdForVerify").click();
            }
            $("#txt_SubtractScore").val("");
        }

        /* 参与活动小票 */
        if (data.JoinActivityTicket > 0) {
            $($("input[name='ra_JoinActivityTicket']")).each(function (index, item) {
                var checkValue = $(this).val();
                var checkedClass = data.JoinActivityTicket == checkValue ? "checked" : "";

                $(this).attr("checked", data.JoinActivityTicket == checkValue).trigger("change");
                $(this).parent().attr("class", checkedClass);
            });
        }

        /* 参与限制 */
        $("#sel_JoinCountLimit").val(data.JoinCountLimit);
        switch (data.JoinCountLimit + "") {
            case "1":
                $("#sel_JoinCountLimit_Div").hide();
                $("#txt_JoinLimitCount").val("0");
                break;
            case "2":
                $("#sel_JoinCountLimit_Div").show();
                $("#txt_JoinLimitCount").val(data.JoinLimitCount);
                $("#sp_JoinLimitCount").html("活动期间，每人每天至多参与");
                break;
            case "3":
                $("#sel_JoinCountLimit_Div").show();
                $("#txt_JoinLimitCount").val(data.JoinLimitCount);
                $("#sp_JoinLimitCount").html("活动期间，每人总共至多参与");
                break;
        }
        /* 每日领取数量 */
        $("#sel_ReceiveLimitType").val(data.ReceiveLimit);
        $("#txt_ReceiveLimitCount").val(data.ReceiveLimitCount);
        $("#sel_ReceiveLimitType").change();
        /* 赠送内容 */
        /* 积分 */
        if (data.IsSendScore == true) {
            if ($("#ck_IsSendScore").is(":checked") == false) {
                $("#ck_IsSendScore").click();
            }
            $("#txt_SendScore").val(data.SendScore);
            $("#IsSendScore_Div").show();
        } else {
            if ($("#ck_IsSendScore").is(":checked") == true) {
                $("#ck_IsSendScore").click();
            }
            $("#txt_SendScore").val("");
            $("#IsSendScore_Div").hide();
        }
        /* 抽奖 */
        if (data.IsSendLottery) {
            if ($("#ck_IsSendLottery").is(":checked") == false) {
                $("#ck_IsSendLottery").click();
            }
            //查找抽奖数据
            GetRuleLotteryList(data2);
            $("#div_IsSendLottery").show();
            $("#divIsSendLottery").show();
        } else {
            if ($("#ck_IsSendLottery").is(":checked") == true) {
                $("#ck_IsSendLottery").click();
            }
            $("#div_IsSendLottery").hide();
            $("#divIsSendLottery").hide();
        }
        /* 卡券 */
        if (data.IsSendCoupon) {
            if ($("#ck_IsSendCoupon").is(":checked") == false) {
                $("#ck_IsSendCoupon").click();
            }
            //查找券数据
            GetRuleCouponList(data1);
            $("#div_ck_IsSendCoupon").show();
            $("#divck_IsSendCoupon").show();
        } else {
            if ($("#ck_IsSendCoupon").is(":checked") == true) {
                $("#ck_IsSendCoupon").click();
            }
            $("#div_ck_IsSendCoupon").hide();
            $("#divck_IsSendCoupon").hide();
        }

        if ($("#hidIsStart").val() == "0") {
            isEnable(true);
            $("#btnSave").attr("disabled", false);
        }
        $("#txt_JoinCount").attr("disabled", false);
        $("#ckb_HideJoinCount").attr("disabled", false);
        $("#prizeDiv").modal('show');

    };
    /* 编辑高级规则 */
    var EditRule = function (id) {
        var postData = {
            ruleId: id
        };
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            url: "/api/incentive/Incentive/GetRuleById?ruleId="+id,
            success: function (res) {
                showRule(res.Data.Data, res.Data.Data1, res.Data.Data2);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }
    /* 单次发放量修改 */
    var SendCountChange = function (td_StoreC, td_SendCount) {
        if ($("#" + td_SendCount).val() != null && $("#" + td_SendCount).val() != "" && $("#" + td_SendCount).val() != "0") {
            if (Number($("#" + td_SendCount).val()) > 20) {
                $("#divMsg2").html("单次发放量最多20,输入过大,单次发放量重置为1");
                $('#divShow').modal('show');
                $("#" + td_SendCount).val("1");
                $("#" + td_StoreC).html($("#txt_JoinCount").val());
            } else {
                var maxCount = Number($("#" + td_SendCount).val()) * Number($("#txt_JoinCount").val());
                $("#" + td_StoreC).html(maxCount);
            }
        } else {
            $("#" + td_SendCount).val("1");
        }
    };
    /* 显示券 */
    var GetRuleCouponList = function (data) {
        var trIdName = "tr_CouponRule_ls_";
        $("#tbody_CouponList").html("");
        if (data.length > 0) {
            data.forEach(function (CouponRuleInfo) {
                var html = $($("#template_CouponRuleInfoEdit").text()).clone();
                html.attr("id", trIdName + CouponRuleInfo.ID);
                html.find('td:eq(0)').html(CouponRuleInfo.RuleNo);
                html.find('td:eq(1) span').html(CouponRuleInfo.Name);
                //html.find('td:eq(2)').html(CouponRuleInfo.YXQ);
                html.find('td:eq(2)').html(CouponRuleInfo.StoreCount);
                html.find('td:eq(3) span').html(CouponRuleInfo.StoreOverCount);
                html.find('td:eq(4) span').html(CouponRuleInfo.PutStoreCount);
                html.find('td:eq(4) span').attr("id", "td_StoreC" + CouponRuleInfo.ID);
                html.find('td:eq(5)').html(CouponRuleInfo.PutStoreOverCount);
                html.find('td:eq(6) span').html(CouponRuleInfo.MallOrShopName);
                html.find('td:eq(7)').html(CouponRuleInfo.IsPwdForVerify == true ? "是" : "否");
                html.find('td:eq(8) input:eq(0)').attr("value", CouponRuleInfo.SendCount);
                html.find('td:eq(8) input:eq(0)').attr("id", "td_SendCount" + CouponRuleInfo.ID);
                html.find('td:eq(8) input:eq(0)').blur(function () {
                    SendCountChange("td_StoreC" + CouponRuleInfo.ID, "td_SendCount" + CouponRuleInfo.ID);
                });
                html.find('td:eq(8) input:eq(1)').attr("value", CouponRuleInfo.ID);
                html.find('td:eq(8) input:eq(2)').attr("value", CouponRuleInfo.Type);
                html.find('td:eq(8) input:eq(3)').attr("value", CouponRuleInfo.PICMID);
                html.find('td:eq(8) input:eq(4)').attr("value", CouponRuleInfo.SendCount);
                html.find('td:eq(8) input:eq(5)').attr("value", CouponRuleInfo.GUID);
                if (!isOnlyView) {
                    html.find('td:eq(9) a:eq(0)').click(function () {
                        DeleteCoupon((trIdName + CouponRuleInfo.ID), CouponRuleInfo.PICMID, false);
                    });
                }
                $("#tbody_CouponList").append(html);
            })
        }

    };
    /* 显示抽奖 */
    var GetRuleLotteryList = function (data) {
        var trIdName = "tr_LotteryRule_ls_";
        $("#tbody_LotteryList").html("");
        data.forEach(function (LotteryInfo) {
            var html = $($("#template_Lottery").text()).clone();
            html.attr("id", trIdName + LotteryInfo.ID);
            html.find('td:eq(0) span').html(LotteryInfo.TypeName);
            html.find('td:eq(1) span').html(LotteryInfo.ID);
            html.find('td:eq(2) span').html(LotteryInfo.LotteryName);
            html.find('td:eq(3) span').html(util.dateFormat(LotteryInfo.DisplayTimeBegin, "yyyy-MM-dd HH:mm:ss") + "至" + util.dateFormat(LotteryInfo.DisplayTimeEnd, "yyyy-MM-dd HH:mm:ss"));
            html.find('td:eq(4) input:eq(0)').attr("value", LotteryInfo.SendCount);
            html.find('td:eq(4) input:eq(1)').attr("value", LotteryInfo.LotteryType);
            html.find('td:eq(4) input:eq(2)').attr("value", LotteryInfo.Version);
            html.find('td:eq(4) input:eq(3)').attr("value", LotteryInfo.LotteryUrl);
            html.find('td:eq(5)').html(LotteryInfo.StatusDesc);
            html.find('td:eq(6) a:eq(0)').click(function () {
                DeleteLottery((trIdName + LotteryInfo.ID), LotteryInfo.ID);
            });
            $("#tbody_LotteryList").append(html);
        });
    };
    /* 删除高级规则 */
    var DelRule = function (ruleId) {
        if (confirm("一旦删除后不可恢复，确认删除吗")) {
            //加载等待
            var pageContent = $('#prizeDiv');
            App.blockUI(pageContent, false);
            var postData = {
                ruleId: ruleId,
                baseRuleId: $("#hidIBRID").val()
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json',
                url: "/api/incentive/Incentive/DelAdvancedRule",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code != 1) {
                        $("#divMsg2").html(res.Message);
                        $('#divShow').modal('show');
                    } else {
                        LoadRuleList();
                        $("#divMsg2").html("删除成功!");
                        $('#divShow').modal('show');
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });

        }
    }
    /* 高级规则 - 满赠要求 - 更多设置 点击事件 */
    var consumeMoreSettingClick = function () {
        $("#div_moreSetting").hide();
        $("#div_moreSettingTit").show();

        $("#sp_ConsumeQuotaMax").show();
        $("#txt_ConsumeMoneyMax").show();
        $("#divIsConsumeMoney").removeClass("consumeMoney");

        $("#sp_qie").removeClass("consumeQie");

        $("#sp_ConsumeNumberMax").show();
        $("#txt_ConsumeNumberMax").show();
        $("#ConsumeNumberDiv").removeClass("consumeNumber");
    };
    /* 高级规则 - 满赠要求 - 更多设置 还原 */
    var consumeMoreSettingRestore = function () {
        $("#div_moreSetting").show();
        $("#div_moreSettingTit").hide();

        $("#sp_ConsumeQuotaMax").hide();
        $("#txt_ConsumeMoneyMax").hide();
        $("#divIsConsumeMoney").removeClass("consumeMoney").addClass("consumeMoney");

        $("#sp_qie").removeClass("consumeQie").addClass("consumeQie");

        $("#sp_ConsumeNumberMax").hide();
        $("#txt_ConsumeNumberMax").hide();
        $("#ConsumeNumberDiv").removeClass("consumeNumber").addClass("consumeNumber");
    };
    /* 初始化 */
    var handForm = function () {
        /* 设置每日参与时段选择变更 */
        $("#ck_IsSetDPTList").bind("change", function () {
            if ($("#ck_IsSetDPTList").is(":checked")) {
                $("#div_PartTime1").show();
                $("#btn_AddTime1").show();
                $("#div_PartTime2").hide();
            } else {
                $("#div_PartTime1").hide();
                $("#div_PartTime2").hide();
                $("#txt_TimeBegin1").val("");
                $("#txt_TimeEnd1").val("");
                $("#txt_TimeBegin2").val("");
                $("#txt_TimeEnd2").val("");
            }
        });
        /* 活动时间 */
        $('#txtEnableTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            //if ($("#hidIsStart").val() == "1" && picker.startDate.format('YYYY-MM-DD HH:mm:ss') < $("#hidCurrentTime").val()) {
            //    $("#divMsg2").html("活动时间不能小于当前时间");
            //    $('#divShow').modal('show');
            //} else {
            $('#txtShowTime').val(getNewDay(picker.startDate.format('YYYY-MM-DD HH:mm:ss'), 1, false) + '~' + getNewDay(picker.endDate.format('YYYY-MM-DD HH:mm:ss'), 1, true));
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            //}
        });
        /* 活动展示时间 */
        $('#txtShowTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            var enableTime = $('#txtEnableTime').val();
            if (enableTime != "") {
                var enableTimeArr = enableTime.split('~');
                if (enableTimeArr.length == 2) {
                    if (enableTimeArr[0] < picker.startDate.format('YYYY-MM-DD HH:mm:ss') || enableTimeArr[1] > picker.endDate.format('YYYY-MM-DD HH:mm:ss')) {
                        $("#divMsg2").html("活动展示开始时间不能大于活动开始时间并且展示结束时间不能小于活动结束时间");
                        $('#divShow').modal('show');
                    } else {
                        $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                    }
                } else {
                    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                }
            } else {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            }
        });

        /* 按消费额度sp_qie */
        $("#cb_ConsumeQuota").bind("change", function () {
            if ($("#cb_ConsumeQuota").is(":checked") == true) {
                $("#divIsConsumeMoney").show();
                $("#ConsumeQuotaDiv").show();
                if ($("#cb_IsConsumeNumber").is(":checked") == true) {
                    $("#sp_qie").show();
                }
                $("#cb_CalculationRule1").click();
            } else {
                $("#ConsumeQuotaDiv").hide();
                $("#divIsConsumeMoney").hide();
            }
        });
        /* 参与商场选择变更 */
        $('#mallModal').on('hide.bs.modal', function () {
            var ruleLevel = $("#sel_RuleLevel").val();
            if (ruleLevel === "2" || ruleLevel === "3") {
                var busines_mallList = [];
                groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
                    var selectedBusinesMall = groupIncentiveShopGlobalMasl.busines_mallList.find(x => x.ID == item.ID)
                    if (selectedBusinesMall) {
                        busines_mallList.push(selectedBusinesMall);
                    } else {
                        item.selectIDs = [];
                        busines_mallList.push(item);
                    }
                });

                setSelectShopNum(busines_mallList);
                groupIncentiveShopGlobalMasl.busines_mallList = busines_mallList;
                
                groupIncentiveShopGlobalMasl.init();
            }
        })
        /* 规则层级变更 */
        $("#sel_RuleLevel").bind("change", function () {
            if (isGroupMode) {
                ruleLevelChangeForGroup();
            } else {
                ruleLevelChange();
            }
        });
        /* 选择单笔消费变更时 */
        $(".cb_CalculationBaseRule_class").bind("change", function () {
            if ($("#cb_IsSingleConsume").is(":checked") == true) {
                if ($("#cb_IsConsumeNumber").is(":checked")) {
                    $("#cb_IsConsumeNumber").click();
                }
                $("#cb_IsConsumeNumber").attr("disabled", true);
            } else {
                $("#cb_IsConsumeNumber").attr("disabled", false);
            }
        });
        /* 消费笔数 */
        $("#cb_IsConsumeNumber").bind("change", function () {
            if ($("#cb_IsConsumeNumber").is(":checked") == true) {
                $("#ConsumeNumberDiv").show();
                if ($("#cb_ConsumeQuota").is(":checked") == true) {
                    $("#sp_qie").show();
                } else {
                    $("#sp_qie").hide();
                }
            } else {
                $("#ConsumeNumberDiv").hide();
                $("#sp_qie").hide();
            }
        });
        /* 计算方式按消费额度 变更时 */
        $(".cb_CalculationRuleClass").bind("change", function () {
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_Rule) {
                case "1":
                    $("#sp_ConsumeQuota").html("消费金额大于等于");
                    $("#sp_Amount").show();
                    break;
                case "2":
                    $("#sp_ConsumeQuota").html("消费积分大于等于");
                    $("#sp_Amount").hide();
                    break;
            }
        });
        /* 打开券选择页面 */
        $("#btn_Coupon").click(function () {
            var joinCount = $("#txt_JoinCount").val();
            if (joinCount == "" || Number(txt_JoinCount) < 1) {
                $("#divMsg2").html("请先输入参与名额！");
                $('#divShow').modal('show');
            } else {
                ShowSelectCouponModal();
            }
        });
        /* 打开抽奖选择页面 */
        $("#btn_Lottery").click(function () {
            //ShowSelectLotteryModal();
            //V2抽奖
            ShowSelectLotteryV2Modal();
        });
        /* 保存选择的券 */
        $("#btn_Modal_SelectCoupon").click(function () {
            SaveSelectCouponToPage();
        });
        /* 保存选择的抽奖 */
        $("#btn_Modal_SelectLottery").click(function () {
            SaveSelectLotterToPageV2();
        })
        /* 扣减积分值选择变更 */
        $("#sel_IsSubtractScore").bind("change", function () {
            if ($("#cb_IsPwdForVerify").is(":checked") == true) {
                $("#isSubtractScoreDiv").show();
            } else {
                $("#isSubtractScoreDiv").hide();
            }
        });
        /* 支持额外参与机会值选择变更 */
        $("#sel_IsExtraChance").bind("change", function () {
            if ($("#cb_IsExtraChance").is(":checked") == true) {
                $("#div_ExtraChanceExplain").show();
            } else {
                $("#div_ExtraChanceExplain").hide();
            }
        });
        /* 是否赠送积分 */
        $("#ck_IsSendScore").bind("change", function () {
            if ($("#ck_IsSendScore").is(":checked")) {
                $("#IsSendScore_Div").show();
            } else {
                $("#IsSendScore_Div").hide();
            }
        });
        /* 是否赠送抽奖机会 */
        $("#ck_IsSendLottery").bind("change", function () {
            if ($("#ck_IsSendLottery").is(":checked")) {
                $("#div_IsSendLottery").show();
                $("#divIsSendLottery").show();
            } else {
                $("#div_IsSendLottery").hide();
                $("#divIsSendLottery").hide();
            }
        });
        /* 是否赠送券 */
        $("#ck_IsSendCoupon").bind("change", function () {
            if ($("#ck_IsSendCoupon").is(":checked")) {
                $("#div_ck_IsSendCoupon").show();
                $("#divck_IsSendCoupon").show();
            } else {
                $("#div_ck_IsSendCoupon").hide();
                $("#divck_IsSendCoupon").hide();
            }
        });
        /* 时间设置按钮 */
        OpDPTList();
        /* 基础规则保存 */
        $("#btn_Save").click(function () {
            SaveBasicRule();
        });
        /* 参与限制 */
        $("#sel_JoinCountLimit").bind("change", function () {
            var sel_Value = $("#sel_JoinCountLimit").val();
            //2每日 3活动期间
            switch (sel_Value) {
                case "2":
                    $("#txt_JoinLimitCount").val(1);
                    $("#sp_JoinLimitCount").html("活动期间，每人每天至多参与");
                    $("#sel_JoinCountLimit_Div").show();
                    break;
                case "3":
                    $("#txt_JoinLimitCount").val(1);
                    $("#sp_JoinLimitCount").html("活动期间，每人总共至多参与");
                    $("#sel_JoinCountLimit_Div").show();
                    break;
                default:
                    $("#txt_JoinLimitCount").val(0);
                    $("#sel_JoinCountLimit_Div").hide();
                    break;
            }
        });
        /* 每次领取数量 */
        $(document).delegate("#sel_ReceiveLimitType", "change", function () {
            var sel_Value = $("#sel_ReceiveLimitType").val();
            if (sel_Value != "2") {
                //当设置了满赠要求的最小值时，每次领取数量只能设置“每人每次只可领一份”
                if ($("#txt_ConsumeMoneyMax").val() > 0 || $("txt_ConsumeNumberMax").val() > 0) {
                    $("#sel_ReceiveLimitType").val(2);
                    return checkNoShow("您在“满赠要求”设置了小于等于规则，“每次领取数量”只支持选择“每人每次只可领一份”");
                }
            }
            switch (sel_Value) {
                case "1":
                case "2":
                    $("#sel_ReceiveLimit_Div").hide();
                    break;
                case "3":
                    $("#sel_ReceiveLimit_Div").show();
                    break;
            }
        });
        /* 保存高级规则信息 */
        $("#btnSave").click(function () {
            SaveRule();
        });
        /* 新增规则内容 */
        $("#btnAddRuleContent").click(function () {
            if (BasicRequired()) {
                if (Number($("#hidRuleCount").val() > 19)) {
                    $("#divMsg2").html("最多增加20个高级规则");
                    $('#divShow').modal('show');
                } else {
                    ClearRule();
                    $("#prizeDiv").modal('show');
                }
            }
        });
        /* 返回到列表 */
        $("#btn_Reset").click(function () {
            if ($("#hidMallID").val() <= 0 && $("#hidMGroupID").val() > 0) {
                window.location.href = window.ENV.SiteProxy+"/Group/Incentive/List?mGroupID=" + $("#hidMGroupID").val() + "&__its=1&groupID=1";
            } else {
                window.location.href = window.ENV.SiteProxy+"/Incentive/List?mallID=" + $("#hidMallID").val() + "&__its=1&groupID=1";
            }
        });
        Inputmask("hh:mm").mask($(".inputmask"));
        LoadRuleList();

        //参与次数输入限制
        PositiveJoinLimitCount();

        /* 高级规则 - 满赠要求 - 更多设置 点击事件 */
        $(document).delegate("#a_moreSetting", "click", consumeMoreSettingClick);

        //高级规则 - 权重编辑 - 保存按钮 点击事件
        $(document).delegate("#btn_rank_save", "click", editRank);
    }

    //修改 禁用
    var editDisabled = function () {
        if (isNotEdit) { return; }

        $("ul[class='ms-list'] li").each(function (index, item) {
            $(item).css("cursor", "not-allowed");
        });
        $("ul[class='ms-list'] li").click(function () {
            return false;
        });
        $(".ms-optgroup-label").each(function (index, item) {
            $(item).unbind("click");
        });
    }

    var onlyViewDisabled = function () {
        if (!isOnlyView) { return; }
        $('#btnAddRuleContent').hide();
        $('#uploadifive-BGPictureOneUploadify').hide();
        $('#div_ck_IsSendCoupon').hide();
        $('#formInfo input, #formInfo select, #formInfo textarea').each(function (item) {
            if ($(this).attr("id") == "txt_LinkUrl") {
                return true;
            }
            $(this).attr("disabled", "disabled");
        });
    }

    /* 参与次数输入限制 */
    var PositiveJoinLimitCount = function () {
        $(document).delegate("#txt_JoinLimitCount", "keyup blur", function () {
            var value = $(this).val();

            var reg = /^[1-9]\d*$/;
            //开启额外参与，则支持设置0，否则至少为1
            if ($("#cb_IsExtraChance").is(":checked")) {
                reg = /^[0-9]\d*$/;
            }
            if (!reg.test(value)) {
                $(this).val("");
            }
        });
    };

    //复制链接
    var copyLinkUrl = function () {
        $("#txt_LinkUrl").select();
        document.execCommand("Copy");
        alert("满赠地址复制成功");
    };

    return {
        init: function () {
            handForm();
            initLottery();
            handleImage();
            // Edit.ShopList = ShopList;
            // Edit.ModifyJoinShopList = ModifyJoinShopList;
            // Edit.ModifyJoinYeTaiList = ModifyJoinYeTaiList;
            Edit.EditRule = EditRule;
            Edit.LoadRuleList = LoadRuleList;
            Edit.PositiveInteger = PositiveInteger;
            Edit.PositiveZeroInteger = PositiveZeroInteger;
            Edit.Positive = Positive;
            onlyViewDisabled();
        },
        ruleLevelUpChange: ruleLevelUpChange,
        DelRule: DelRule,
        editDisabled: editDisabled,
        copyLinkUrl: copyLinkUrl,
    }
}();