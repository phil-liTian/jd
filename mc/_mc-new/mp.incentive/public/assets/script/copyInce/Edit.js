var Edit = function () {
    /* 已选择高级规则集合 */
    var seniorRuleList = [];

    /** 加载规则内容信息 **/
    var loadSeniorRule = function () {
        //先去查询高级规则
        var pageContent = $('#tbRuleContent');
        App.blockUI(pageContent, false);
        $("#tbRuleContent").html("");
        var postData = {
            mallID: Tools.GetParam("mallID"),
            baseId: Tools.GetParam("baseId")
        };
        var postUrl = "/api/incentive/GiveGift/GetRuleList";
        if (isGroupMode) {
            postData.mallID = 0;
            postData.mGroupID = Tools.GetParam("mGroupID");
            postUrl = "/api/incentive/Group/GiveGift/GetRuleList";
        }
        var queryString = $.param(postData);
        postUrl += (postUrl.indexOf('?') === -1 ? '?' : '&') + queryString;
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            url: postUrl,
            success: function (res) {
                if (res.Code==1) {
                    //复制过来的所有规则信息
                    seniorRuleList = res.Data.SeniorData;

                    var trIdName = "tr_RuleContent_tr_";
                    $("#tbRuleContent").html("");
                    if (res.Data.Data.length > 0) {
                        res.Data.Data.forEach(function (ruleItem) {
                            var html = $($("#Senior_Temp").text()).clone();
                            html.attr("id", trIdName + ruleItem.ID);
                            html.find('td:eq(0) span').html(ruleItem.Name);
                            html.find('td:eq(0) span').attr("data-original-title", ruleItem.Name);
                            html.find('td:eq(1)').html(ruleItem.IncentiveAsk);
                            html.find('td:eq(2)').html(ruleItem.StateDesc);
                            html.find('td:eq(3) a:eq(0)').html(ruleItem.Rank);
                            html.find('td:eq(3) a:eq(0)').click(function () {
                                editRankShow(ruleItem.ID, this);
                            });
                            html.find('td:eq(4) a:eq(0)').click(function () {
                                editRule(ruleItem.ID);
                            });
                            html.find('td:eq(4) a:eq(1)').click(function () {
                                delRule(ruleItem.ID);
                            });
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
    };

    /* 加载规则内容列表 */
    var loadSeniorRuleList = function () {
        var trIdName = "tr_RuleContent_tr_";
        $("#tbRuleContent").html("");
        if (seniorRuleList.length > 0) {
            seniorRuleList.forEach(function (ruleItem) {
                var html = $($("#Senior_Temp").text()).clone();
                html.attr("id", trIdName + ruleItem.ID);
                html.find('td:eq(0) span').html(ruleItem.Name);
                html.find('td:eq(0) span').attr("data-original-title", ruleItem.Name);
                /* 满赠要求描述 开始 */
                var _isPass = true;
                var _IncentiveYaoQiu = "";
                if ($("#cb_ConsumeQuota").is(":checked")) {
                    if ($("#cb_CalculationRule1").is(":checked")) {
                        if (ruleItem.ConsumeMoneyMax == 0) {
                            _IncentiveYaoQiu = "金额满" + ruleItem.ConsumeMoney + "元";
                        }
                        else {
                            _IncentiveYaoQiu = "金额" + ruleItem.ConsumeMoney + "-" + ruleItem.ConsumeMoneyMax + "元";
                        }
                        if (ruleItem.ConsumeMoney == "" || Number(ruleItem.ConsumeMoney) == 0) {
                            _isPass = false;
                        }
                    } else if ($("#cb_CalculationRule2").is(":checked")) {
                        if (ruleItem.ConsumeScoreMax == 0) {
                            _IncentiveYaoQiu = "积分满" + ruleItem.ConsumeScore + "积分";
                        }
                        else {
                            _IncentiveYaoQiu = "积分" + ruleItem.ConsumeScore + "-" + ruleItem.ConsumeScoreMax + "积分";
                        }
                        if (ruleItem.ConsumeScore == "" || Number(ruleItem.ConsumeScore) == 0) {
                            _isPass = false;
                        }
                    }
                }
                if ($("#cb_IsConsumeNumber").is(":checked")) {
                    if (_IncentiveYaoQiu && _IncentiveYaoQiu.length > 0) {
                        _IncentiveYaoQiu += ",且";
                    }
                    if (ruleItem.ConsumeNumberMax == 0) {
                        _IncentiveYaoQiu = _IncentiveYaoQiu + "笔数满" + ruleItem.ConsumeNumber + "笔";
                    }
                    else {
                        _IncentiveYaoQiu = _IncentiveYaoQiu + "笔数" + ruleItem.ConsumeNumber + "-" + ruleItem.ConsumeNumberMax + "笔";
                    }
                    if (ruleItem.ConsumeNumber == "" || Number(ruleItem.ConsumeNumber) == 0) {
                        _isPass = false;
                    }
                }
                html.find('td:eq(1)').html(_IncentiveYaoQiu);
                /* 满赠要求描述 结束 */

                // 1. true: 选择券类型且选择了券列表
                var isSendCouponAndHasItems = ruleItem.IsSendCoupon && ruleItem.JoinCouponList && ruleItem.JoinCouponList.length > 0;
                // 2. true: 选择了抽奖机会类型且选择了抽奖机会列表
                var isSendLotteryAndHasItems = ruleItem.IsSendLottery && ruleItem.JoinLotteryList && ruleItem.JoinLotteryList.length > 0;
                // 3. true: 选择了积分类型且填写了有效的积分值
                var isSendScoreAndHasValue = ruleItem.IsSendScore && ruleItem.SendScore > 0;
                // 4. true: 满赠规则标记为正常规则, 即至少选择了一项赠送类型且为有效值
                var isNormalRule = _isPass && (isSendCouponAndHasItems || isSendLotteryAndHasItems || isSendScoreAndHasValue);
                if (isNormalRule) {
                    html.find('td:eq(2)').html("正常");
                } else {
                    html.find('td:eq(2)').html("草稿");
                }
                html.find('td:eq(3) a:eq(0)').html(ruleItem.Rank);
                html.find('td:eq(3) a:eq(0)').click(function () {
                    editRankShow(ruleItem.ID, this);
                });
                html.find('td:eq(4) a:eq(0)').click(function () {
                    editRule(ruleItem.ID);
                });
                html.find('td:eq(4) a:eq(1)').click(function () {
                    delRule(ruleItem.ID);
                });
                $("#tbRuleContent").append(html);
            })
        }
        $('.cvr-tooltip').tooltip();
    };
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

        $("#divUpdateRank").modal('hide');
        $(iar_that).html(rank);

        var seniorRule = seniorRuleList.find(x => x.ID == id);
        if (seniorRule != null) {
            seniorRule.Rank = rank;
        }

        //var pageContent = $('#btn_rank_save');
        //App.blockUI(pageContent, false);

        //var data = {
        //    MallID: $("#hidMallID").val(),
        //    MGroupID: $("#hidMGroupID").val(),
        //    IARID: id,
        //    Rank: rank
        //}
        //$.ajax({
        //    type: "POST",
        //    data: data,
        //    url: "/Incentive/UpdateRank",
        //    success: function (res) {
        //        App.unblockUI(pageContent);
        //        if (res.Code == 1) {
        //            $("#divUpdateRank").modal('hide');
        //            App.showTips("操作成功", 3000);
        //            $(iar_that).html(rank);

        //            var seniorRule = seniorRuleList.find(x => x.ID == id);
        //            if (seniorRule != null) {
        //                seniorRule.Rank = rank;
        //            }
        //        }
        //        else {
        //            App.showTips(res.Message, 10000);
        //        }
        //    },
        //    error: function (res) {
        //        App.unblockUI(pageContent);
        //    }
        //});
    }

    /* 编辑高级规则信息 copyId:高级规则ID;IsEdit:是否已二次编辑 */
    var editRule = function (copyId) {
        //清空数据
        clearSeniorRule();
        //从seniorRuleList数组中找到选择的项,然后展示
        var seniorRule = seniorRuleList.find(x => x.ID == copyId);
        if (seniorRule != null) {
            //显示数据
            $("#hidRuleID").val(seniorRule.ID);
            $("#txt_RuleName").val(seniorRule.Name);
            $("#txt_Rank").val(seniorRule.Rank);
            /* 满赠要求开始 */
            if ($("#cb_ConsumeQuota").is(":checked")) {
                if ($("#cb_CalculationRule1").is(":checked")) {
                    //消费金额
                    $("#sp_ConsumeQuota").html("消费金额大于等于");
                    $("#txt_ConsumeMoney").val(seniorRule.ConsumeMoney);
                    $("#txt_ConsumeMoneyMax").val(seniorRule.ConsumeMoneyMax);
                    $("#sp_Amount").show();
                }
                if ($("#cb_CalculationRule2").is(":checked")) {
                    //消费积分
                    $("#sp_ConsumeQuota").html("消费积分大于等于");
                    $("#txt_ConsumeMoney").val(seniorRule.ConsumeScore);
                    $("#txt_ConsumeMoneyMax").val(seniorRule.ConsumeScoreMax);
                    $("#sp_Amount").hide();
                }
                $("#divIsConsumeMoney").show();
            }
            // 满赠要求中消费笔数
            if ($("#cb_IsConsumeNumber").is(":checked")) {
                if ($("#cb_ConsumeQuota").is(":checked")) {
                    $("#sp_qie").show();
                }
                $("#txt_ConsumeNumber").val(seniorRule.ConsumeNumber);
                $("#txt_ConsumeNumberMax").val(seniorRule.ConsumeNumberMax);
                $("#ConsumeNumberDiv").show();
            }
            //设置过小于等于，则直接显示“更多设置”
            if (seniorRule.ConsumeMoneyMax > 0 || seniorRule.ConsumeScoreMax > 0 || seniorRule.ConsumeNumberMax > 0) {
                consumeMoreSettingClick();
            }
            /* 满赠要求结束 */

            /* 参与名额 */
            $("#txt_JoinCount").val(seniorRule.JoinCount);
            //隐藏参与名额
            if (seniorRule.HideJoinCount != $("#ckb_HideJoinCount").is(":checked")) {
                $("#ckb_HideJoinCount").click();
            }

            /* 会员限制 */
            if (!isGroupMode) {
                $($("input[name='ckb_CardType']")).each(function (index, item) {
                    var checkValue = $(this).val();
                    var isCheck = false;
                    seniorRule.JoinCardTypeList.forEach(function (item1) {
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
            }
            //扣减积分
            if (seniorRule.IsSubtractScore) {
                if ($("#cb_IsPwdForVerify").is(":checked") == false) {
                    $("#cb_IsPwdForVerify").click();
                }
                //扣减积分制
                $("#txt_SubtractScore").val(seniorRule.SubtractScore);
                $("#isSubtractScoreDiv").show();
            }

            /* 参与活动小票 */
            if (seniorRule.JoinActivityTicket > 0) {
                $($("input[name='ra_JoinActivityTicket']")).each(function (index, item) {
                    var checkValue = $(this).val();
                    var checkedClass = seniorRule.JoinActivityTicket == checkValue ? "checked" : "";

                    $(this).attr("checked", seniorRule.JoinActivityTicket == checkValue).trigger("change");
                    $(this).parent().attr("class", checkedClass);
                });
            }


            //参与限制
            $("#sel_JoinCountLimit").val(seniorRule.JoinCountLimit);
            switch (seniorRule.JoinCountLimit + "") {
                case "1":
                    $("#sel_JoinCountLimit_Div").hide();
                    $("#txt_JoinLimitCount").val("0");
                    break;
                case "2":
                    $("#sel_JoinCountLimit_Div").show();
                    $("#txt_JoinLimitCount").val(seniorRule.JoinLimitCount);
                    $("#sp_JoinLimitCount").html("活动期间，每人每天至多参与");
                    break;
                case "3":
                    $("#sel_JoinCountLimit_Div").show();
                    $("#txt_JoinLimitCount").val(seniorRule.JoinLimitCount);
                    $("#sp_JoinLimitCount").html("活动期间，每人总共至多参与");
                    break;
            }
            /* 每日领取数量 */
            $("#sel_ReceiveLimitType").val(seniorRule.ReceiveLimit);
            $("#txt_ReceiveLimitCount").val(seniorRule.ReceiveLimitCount);
            $("#sel_ReceiveLimitType").change();
            //赠送内容 1、积分
            if (seniorRule.IsSendScore) {
                if ($("#ck_IsSendScore").is(":checked") == false) { $("#ck_IsSendScore").click(); }
                $("#IsSendScore_Div").show();
                $("#txt_SendScore").val(seniorRule.SendScore);
            }
            // 赠送内容 2、抽奖机会
            if (seniorRule.IsSendLottery) {
                if ($("#ck_IsSendLottery").is(":checked") == false) { $("#ck_IsSendLottery").click(); }
                //选择的抽奖
                $("#tbody_LotteryList").html("");
                var trIdName = "tr_LotteryRule_ls_";
                seniorRule.JoinLotteryList.forEach(function (item) {
                    var html = $($("#template_Lottery").text()).clone();
                    html.attr("id", trIdName + item.BIID);
                    html.find('td:eq(0) span').html(item.TypeName);
                    html.find('td:eq(1) span').html(item.BIID);
                    html.find('td:eq(2) span').html(item.Name);
                    html.find('td:eq(3) span').html(item.YXQ);
                    html.find('td:eq(4) input:eq(0)').attr("value", item.SendCount);
                    html.find('td:eq(4) input:eq(1)').attr("value", item.LotteryType);
                    html.find('td:eq(4) input:eq(2)').attr("value", item.Version);
                    html.find('td:eq(4) input:eq(3)').attr("value", item.LotteryUrl);
                    html.find('td:eq(5)').html("正常");
                    html.find('td:eq(6) a:eq(0)').click(function () {
                        DeleteLottery((trIdName + item.BIID), item.BIID, true);
                    });
                    $("#tbody_LotteryList").append(html);
                });

                $("#div_IsSendLottery").show();
                $("#divIsSendLottery").show();
            }
            //赠送内容 3、券
            if (seniorRule.IsSendCoupon) {
                if ($("#ck_IsSendCoupon").is(":checked") == false) { $("#ck_IsSendCoupon").click(); }
                //选择的券
                $("#tbody_CouponList").append("");
                var trIdName = "tr_CouponRule_ls_";
                seniorRule.JoinCouponList.forEach(function (item) {
                    var html = $($("#template_CouponRuleInfo").text()).clone();
                    html.attr("id", trIdName + item.CVRID);
                    html.find('td:eq(0) span').html(item.CvrNo);
                    html.find('td:eq(1) span').html(item.Name);
                    html.find('td:eq(2) span').html(item.StoreCount);
                    html.find('td:eq(3) span').html(item.StoreOverCount);
                    html.find('td:eq(4) span').html(item.PutCount);
                    html.find('td:eq(4) span').attr("id", "td_StoreC" + item.CVRID);
                    html.find('td:eq(5)').html("--");
                    html.find('td:eq(6) span').html(item.SendUser);
                    html.find('td:eq(7) span').html(item.IsSupportPwd);
                    //html.find('td:eq(8) input:eq(0)').html(item.SendCount);
                    html.find('td:eq(8) input:eq(0)').val(item.SendCount);
                    html.find('td:eq(8) input:eq(0)').attr("id", "td_SendCount" + item.CVRID);
                    html.find('td:eq(8) input:eq(0)').blur(function () {
                        SendCountChange("td_StoreC" + item.CVRID, "td_SendCount" + item.CVRID);
                    });
                    html.find('td:eq(8) input:eq(1)').attr("value", item.CVRID);
                    html.find('td:eq(8) input:eq(2)').attr("value", item.Type);
                    html.find('td:eq(9) a:eq(0)').click(function () {
                        DeleteCoupon((trIdName + item.CVRID), 0, true);
                    });
                    $("#tbody_CouponList").append(html);
                });

                $("#div_ck_IsSendCoupon").show();
                $("#divck_IsSendCoupon").show();
            }
        }

        $("#seniorModelDiv").modal('show');
    };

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

    /* 保存规则内容 */
    var saveSeniorRule = function () {
        var getSeniorRule = declareSeniorRule();
        if (getSeniorRule != false) {
            var _seniorRuleList = [];
            _seniorRuleList.push(getSeniorRule);
            seniorRuleList.forEach(function (item) {
                if (item.ID != getSeniorRule.ID) {
                    _seniorRuleList.push(item);
                }
            });
            seniorRuleList = _seniorRuleList;

            $("#btnSave").attr("disabled", false);
            loadSeniorRuleList();
            $("#seniorModelDiv").modal('hide');
        }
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

    /* 保存选择的抽奖数据 */
    var SaveSelectLotterToPageV2 = function () {
        //获取选择的抽奖数据
        if (lotterySelected == null || lotterySelected == {} || lotterySelected == undefined || lotterySelected.LotteryID <= 0) {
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
        html.find('td:eq(0) span').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(1) span').html(CouponRuleInfo.Name);
        html.find('td:eq(2) span').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(3) span').html(CouponRuleInfo.StoreOverCount);
        html.find('td:eq(4) span').html(Number(partakeCount));
        html.find('td:eq(4) span').attr("id", "td_StoreC" + CouponRuleInfo.ID);
        html.find('td:eq(5)').html("--");
        html.find('td:eq(6) span').html(CouponRuleInfo.MallOrShopName);
        html.find('td:eq(7) span').html(CouponRuleInfo.IsPwdForVerify == true ? "是" : "否");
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
    }

    /* 获取已选择的券 */
    var GetSelCouponList = function () {
        var selCouponList = [];
        $("#div_CouponList tbody tr").each(function (i, tr) {
            var couponRule = {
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

    /* 判断当前高级规则是否有效并且获得当前高级规则信息 */
    var declareSeniorRule = function () {
        var seniorRule = {};
        $("#btnSave").attr("disabled", true);
        seniorRule.MallID = Tools.GetParam("mallID");
        seniorRule.GroupID = Tools.GetParam("mGroupID");
        /* 如果是新增规则内容 已基础规则ID加上随机数 */
        if ($("#hidRuleID").val() == "" || $("#hidRuleID").val() == "0") {
            seniorRule.ID = (new Date()).valueOf();
        } else {
            seniorRule.ID = $("#hidRuleID").val();
        }
        if ($("#txt_RuleName").val().replace(/\s/g, "") == "") {
            $("#divMsg2").html("请填写规则名称");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        seniorRule.Name = $("#txt_RuleName").val().replace(/\s/g, "");
        /* 满赠要求 按照消费额度 */
        if ($("#cb_ConsumeQuota").is(":checked")) {
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            if ($("#txt_ConsumeMoney").val().replace(/\s/g, "") == "" || $("#txt_ConsumeMoney").val().replace(/\s/g, "") == "0") {
                if (radio_Rule == "1") {
                    $("#divMsg2").html("请填消费金额");
                } else {
                    $("#divMsg2").html("请填消费积分");
                }
                $("#btnSave").attr("disabled", false);
                $('#divShow').modal('show');
                return false;
            }
            if (radio_Rule == "1") {
                seniorRule.ConsumeMoney = parseFloat($("#txt_ConsumeMoney").val().replace(/\s/g, ""));
                seniorRule.ConsumeMoneyMax = $("#txt_ConsumeMoneyMax").val().replace(/\s/g, "");
            } else {
                seniorRule.ConsumeScore = parseFloat($("#txt_ConsumeMoney").val().replace(/\s/g, ""));
                seniorRule.ConsumeScoreMax = $("#txt_ConsumeMoneyMax").val().replace(/\s/g, "");
            }
        }
        /* 满赠要求 按消费笔数*/
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            if ($("#txt_ConsumeNumber").val().replace(/\s/g, "") == "" || $("#txt_ConsumeNumber").val().replace(/\s/g, "") == "0") {
                $("#divMsg2").html("请填消费笔数");
                $('#divShow').modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            seniorRule.ConsumeNumber = parseInt($("#txt_ConsumeNumber").val().replace(/\s/g, ""));
            seniorRule.ConsumeNumberMax = $("#txt_ConsumeNumberMax").val().replace(/\s/g, "");
        }

        //消费要求中，填写了小于等于值，但是比 大于等于值 要小
        if (seniorRule.ConsumeMoneyMax > 0 && seniorRule.ConsumeMoneyMax < seniorRule.ConsumeMoney) {
            $("#divMsg2").html("消费金额的上限值不能小于下限值");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if (seniorRule.ConsumeScoreMax > 0 && seniorRule.ConsumeScoreMax < seniorRule.ConsumeScore) {
            $("#divMsg2").html("消费积分的上限值不能小于下限值");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if (seniorRule.ConsumeNumberMax > 0 && seniorRule.ConsumeNumberMax < seniorRule.ConsumeNumber) {
            $("#divMsg2").html("消费笔数的上限值不能小于下限值");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }

        /* 参与名额 */
        if ($("#txt_JoinCount").val().replace(/\s/g, "") == "" || Number($("#txt_JoinCount").val().replace(/\s/g, "")) < 1) {
            $("#divMsg2").html("请填写参与名额");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        seniorRule.JoinCount = $("#txt_JoinCount").val().replace(/\s/g, "");
        //隐藏参与名额
        seniorRule.HideJoinCount = $("#ckb_HideJoinCount").is(':checked');

        /* 会员限制 */
        if (!isGroupMode) {
            var cardTypeList = [];
            $($("input[name='ckb_CardType']:checked")).each(function (index, item) {
                var cardType = {};
                cardType.ID = $(this).val();
                cardType.Name = $(this)[0].dirName;
                cardTypeList.push(cardType);
            });
            if (cardTypeList.length < 1) {
                $("#divMsg2").html("请选择会员限制");
                $('#divShow').modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            seniorRule.JoinCardTypeList = cardTypeList;
            if (cardTypeList.length == Number($("#hidCardTypeLength").val())) {
                seniorRule.IsAllCardType = true;
            } else {
                seniorRule.IsAllCardType = false;
            }
        }

        /* 参与活动小票*/
        var ra_JoinActivityTicket = $('input[name="ra_JoinActivityTicket"]:checked').val();
        seniorRule.JoinActivityTicket = ra_JoinActivityTicket;

        /* 扣减积分 */
        if ($("#cb_IsPwdForVerify").is(":checked") == true && ($("#txt_SubtractScore").val().replace(/\s/g, "") == "" || Number($("#txt_SubtractScore").val().replace(/\s/g, "")) < 1)) {
            $("#divMsg2").html("请填写扣减积分值");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        seniorRule.IsSubtractScore = $("#cb_IsPwdForVerify").is(":checked");
        if ($("#cb_IsPwdForVerify").is(":checked")) {
            seniorRule.SubtractScore = $("#txt_SubtractScore").val().replace(/\s/g, "");
        }
        /* 参与限制 */
        seniorRule.JoinCountLimit = $("#sel_JoinCountLimit").val();
        if ($("#sel_JoinCountLimit").val() != "1") {
            seniorRule.JoinLimitCount = $("#txt_JoinLimitCount").val();
        }
        /* 每次领取数量 */
        seniorRule.ReceiveLimit = $("#sel_ReceiveLimitType").val();
        if (seniorRule.ReceiveLimit == "3" && ($("#txt_ReceiveLimitCount").val().replace(/\s/g, "") == "" || $("#txt_ReceiveLimitCount").val().replace(/\s/g, "") == "0")) {
            $("#divMsg2").html("请填写领取数量限制");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        seniorRule.ReceiveLimitCount = $("#txt_ReceiveLimitCount").val();
        /* 赠送内容 1、积分 */
        seniorRule.IsSendScore = $("#ck_IsSendScore").is(":checked");
        if ($("#ck_IsSendScore").is(":checked")) {
            if ($("#txt_SendScore").val().replace(/\s/g, "") == "" || Number($("#txt_SendScore").val().replace(/\s/g, "")) < 1) {
                $("#divMsg2").html("请填写赠送积分值");
                $('#divShow').modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            seniorRule.SendScore = $("#txt_SendScore").val();
        }
        /* 赠送内容 2、抽奖机会 */
        seniorRule.IsSendLottery = $("#ck_IsSendLottery").is(":checked");
        if ($("#ck_IsSendLottery").is(":checked")) {
            var index = 0;
            var selLotteyrList = [];
            $("#div_LotteryList tbody tr").each(function (i, tr) {
                index++;
                var LotteryRule = {
                    BIID: $(tr).find('span[data-name="td_lotteryID"]').text(),
                    Name: $(tr).find('span[data-name="td_lotteryName"]').text(),
                    TypeName: $(tr).find('span[data-name="td_TypeName"]').text(),
                    SendCount: $(tr).find('input[data-name="td_LotteryChance"]').val(),
                    YXQ: $(tr).find('span[data-name="td_lotteryYxq"]').text(),
                    LotteryType: $(tr).find('input[data-name="LotteryType"]').val(),
                    Version: $(tr).find('input[data-name="Version"]').val(),
                    LotteryUrl: $(tr).find('input[data-name="LotteryUrl"]').val()
                };
                if ($(tr).find('input[data-name="td_LotteryChance"]').val() == "" || $(tr).find('input[data-name="td_LotteryChance"]').val() == "0") {
                    //抽奖机会未填写
                    $("#divMsg2").html("第" + index + "行抽奖机会未填写");
                    $('#divShow').modal('show');
                    $("#btnSave").attr("disabled", false);
                    return false;
                }
                selLotteyrList.push(LotteryRule);
            });
            seniorRule.JoinLotteryList = selLotteyrList;
        }
        /* 赠送内容 3、券 */
        seniorRule.IsSendCoupon = $("#ck_IsSendCoupon").is(":checked");
        if ($("#ck_IsSendCoupon").is(":checked")) {
            var selCouponList = []; var index = 0;
            $("#div_CouponList tbody tr").each(function (i, tr) {
                index++;
                var couponRule = {
                    CvrNo: $(tr).find('span[data-name="spCvrNo"]').text(),//券编号
                    CVRID: $(tr).find('input[data-name="CVRID"]').val(),//券ID
                    Name: $(tr).find('span[data-name="td_CVName"]').text(),//券名称
                    Type: $(tr).find('input[data-name="Type"]').val(),//券类型
                    SendCount: $(tr).find('input[data-name="sendCount"]').val(),//单词发放数量
                    PICMID: $(tr).find('input[data-name="PICMID"]').val(),//投放ID
                    StoreCount: $(tr).find('span[data-name="td_StoreCount"]').text(),//库存
                    StoreOverCount: $(tr).find('span[data-name="td_KYStoreCount"]').text(),//可用
                    PutCount: $(tr).find('span[data-name="td_PutCount"]').text(),//投放量
                    SendUser: $(tr).find('span[data-name="td_IssuingParty"]').text(),//发放方
                    IsSupportPwd: $(tr).find('span[data-name="td_IsSupportPwd"]').text(),//是否支持口令验证
                };
                /* 单词发放数量是否已经填写 */
                if ($(tr).find('input[data-name="sendCount"]').val() == "" || $(tr).find('input[data-name="sendCount"]').val() == "0") {
                    //券的单词发放数量未填写
                    $("#divMsg2").html("第" + index + "行单词发放数量未填写");
                    $('#divShow').modal('show');
                    $("#btnSave").attr("disabled", false);
                    return false;
                }
                selCouponList.push(couponRule);
            });
            seniorRule.JoinCouponList = selCouponList;
        }

        /*如果赠送内容都没选择*/
        if ($("#ck_IsSendScore").is(":checked") == false && $("#ck_IsSendLottery").is(":checked") == false && $("#ck_IsSendCoupon").is(":checked") == false) {
            $("#divMsg2").html("赠送内容未选择");
            $('#divShow').modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }

        /*满赠要求 设置了最小值时，每次领取数量只能设置为“每人每次只可领一份(2)”*/
        if (seniorRule.ReceiveLimit != 2) {
            if (seniorRule.ConsumeMoneyMax > 0 || seniorRule.ConsumeScoreMax > 0 || seniorRule.ConsumeNumberMax > 0) {
                $("#divMsg2").html("您在“满赠要求”设置了小于等于规则，“每次领取数量”只支持选择“每人每次只可领一份”");
                $('#divShow').modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
        }

        seniorRule.Rank = $("#txt_Rank").val();

        return seniorRule;
    };

    /* 满赠要求显示,通过基础信息选择显示 */
    var showDemand = function () {
        consumeMoreSettingRestore();    //还原 满赠要求 更多设置

        //消费额度是否选择
        if ($("#cb_ConsumeQuota").is(":checked")) {
            if ($("#cb_CalculationRule1").is(":checked")) {
                //消费金额
                $("#sp_ConsumeQuota").html("消费金额大于等于");
            }
            if ($("#cb_CalculationRule2").is(":checked")) {
                //消费积分
                $("#sp_ConsumeQuota").html("消费积分大于等于");
            }
            $("#txt_ConsumeMoney").val("");
            $("#txt_ConsumeMoneyMax").val("");
            $("#divIsConsumeMoney").show();
        }
        //消费笔数
        if ($("#cb_IsConsumeNumber").is(":checked")) {
            if ($("#cb_ConsumeQuota").is(":checked")) {
                $("#sp_qie").show();
            }
            $("#txt_ConsumeNumber").val("");
            $("#txt_ConsumeNumberMax").val("");
            $("#ConsumeNumberDiv").show();
        }
    }

    /* 显示高级规则之前先把之前的选择置为空 */
    var clearSeniorRule = function () {
        $("#hidRuleID").val(0);
        /* 规则名称 */
        $("#txt_RuleName").val("");
        $("#txt_Rank").val("");
        /** 满赠要求**/
        showDemand();
        //参与名额
        $("#txt_JoinCount").val("");
        //当前已参与名额
        $("#sp_JoinOver").html("");
        //隐藏参与名额取消选中
        if ($("#ckb_HideJoinCount").is(":checked") == true) {
            $("#ckb_HideJoinCount").click();
        }
        $("#txt_ConsumeMoney").val("");
        $("#txt_ConsumeMoneyMax").val("");
        //会员卡限制
        $($("input[name='ckb_CardType']")).each(function (index, item) {
            if ($(this).is(":checked") == false) {
                $(this).click();
            }
        });
        //扣减积分
        if ($("#cb_IsPwdForVerify").is(":checked") == true) {
            $("#cb_IsPwdForVerify").click();
        }
        $("#isSubtractScoreDiv").hide();
        $("#txt_SubtractScore").val(0);
        //参与限制 无参与菜熟限制
        $("#sel_JoinCountLimit").val(1)
        $("#sel_JoinCountLimit_Div").hide();
        $("#txt_JoinLimitCount").val(0);
        //每次领取数量
        $("#sel_ReceiveLimitType").val(1);
        $("#sel_ReceiveLimit_Div").hide();
        //赠送内容 1、积分
        if ($("#ck_IsSendScore").is(":checked")) { $("#ck_IsSendScore").click(); }
        $("#IsSendScore_Div").hide();
        $("#txt_SendScore").val(0);
        //2、抽奖机会
        if ($("#ck_IsSendLottery").is(":checked")) { $("#ck_IsSendLottery").click(); }
        $("#div_IsSendLottery").hide(); $("#divIsSendLottery").hide(); $("#tbody_LotteryList").html("");
        //3、券
        if ($("#ck_IsSendCoupon").is(":checked")) { $("#ck_IsSendCoupon").click(); }
        $("#div_ck_IsSendCoupon").hide(); $("#divck_IsSendCoupon").hide(); $("#tbody_CouponList").html("");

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
    };

    /* 删除高级规则 */
    var delRule = function (copyId) {
        $("#divDelMsg2").html("确定删除吗？");
        $("#divDelShow").modal('show');
        $("#btnDelSure").unbind().click(function () {
            /* 从数据中找到，并删除 */
            var _seniorRuleList = [];
            seniorRuleList.forEach(function (item) {
                if (item.ID != copyId) {
                    _seniorRuleList.push(item);
                }
            });
            seniorRuleList = _seniorRuleList;
            loadSeniorRuleList();
            $("#divDelShow").modal('hide');
            $("#divMsg2").html("删除成功!");
            $("#divShow").modal('show');
        });
    };

    /* 保存整个活动数据 */
    var saveRule = function () {
        var pageContent = $("#btn_Save");
        $("#btn_Save").attr("disabled", true);
        App.blockUI(pageContent, false);
        /* 获取基础规则信息 */
        var baseRule = valueInit.BasicRequired();
        if (baseRule != false) {
            if (seniorRuleList == null || seniorRuleList.length < 1) {
                $("#divMsg2").html("规则内容不能为空");
                $('#divShow').modal('show');
                App.unblockUI(pageContent);
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            var seniorList = seniorRuleList;
            var rqData = {
                entity: baseRule,
                ruleEnList: seniorList
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData),
                contentType: 'application/json',
                url: "/api/incentive/GiveGift/SeniorPostEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.Code==1) {
                        //成功
                        if (isGroupMode) {
                            window.location.href = window.ENV.SiteProxy+"/Group/Incentive/List?mGroupID=" + Tools.GetParam("mGroupID") + "&__its=1&groupID=1";
                        } else {
                            window.location.href = window.ENV.SiteProxy+"/Incentive/List?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1";
                        }
                    } else {
                        $("#divMsg2").html(res.Message);
                        $("#divShow").modal('show');
                        window.setTimeout(function () {
                            $("#divShow").modal('hide');
                        }, 2000);
                        $("#btn_Save").attr("disabled", false);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $("#btn_Save").attr("disabled", false);
                }
            });
        } else {
            App.unblockUI(pageContent);
        }
    };
    /* 删除抽奖 */
    var DeleteLottery = function (trId, id, isLocal) {
        if (confirm("一旦删除后不可恢复，确认删除吗？")) {
            $("#" + trId).remove();
        }
    };
    /* 删除券 */
    var DeleteCoupon = function (trId, id, isLocal) {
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

    /**加载 **/
    var handForm = function () {
        /* 加载高级规则信息 */
        loadSeniorRule();
        /* 保存选择的抽奖 */
        $("#btn_Modal_SelectLottery").click(function () {
            SaveSelectLotterToPageV2();
        });
        /* 保存选择的券 */
        $("#btn_Modal_SelectCoupon").click(function () {
            SaveSelectCouponToPage();
        });
        /* 保存数据 */
        $("#btn_Save").click(function () {
            saveRule();
        });
        /* 保存高级规则 */
        $("#btnSave").click(function () {
            saveSeniorRule();
        });
        /* 返回到列表 */
        $("#btn_Reset").click(function () {
            if (isGroupMode) {
                window.location.href = window.ENV.SiteProxy+"/Group/Incentive/List?mGroupID=" + Tools.GetParam("mGroupID") + "&__its=1&groupID=1";
            } else {
                window.location.href = window.ENV.SiteProxy+"/Incentive/List?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1";
            }
        });

        /* 高级规则 - 满赠要求 - 更多设置 点击事件 */
        $(document).delegate("#a_moreSetting", "click", consumeMoreSettingClick);

        //高级规则 - 权重编辑 - 保存按钮 点击事件
        $(document).delegate("#btn_rank_save", "click", editRank);
    };

    return {
        init: function () {
            handForm();
        },
        clearSeniorRule: clearSeniorRule
    }
}();