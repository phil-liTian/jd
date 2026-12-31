;
var Edit = function () {
    var lotterySelected = {};
    //var folder = "mc";
    var form = $('#formCheckinActivity');
    var formRewardPlan = $('#formRewardPlan');
    var formEditeReward = $("#formEditeReward");


    var arryRewardPlan = new Array();
    //新增、编辑
    var postData = function () {
        var checkStartDay = $("#ID").val() > 0 && $("#OldEffectTime").val() != $("#EffectTime").val();
        var notCheckStartDay = !checkStartDay;
        if (form.validate().form() && (notCheckStartDay || confirm("提示：生效时段调整后将重置用户历史连续签到记录，请谨慎修改。"))) {
            var resultStr = "";
            resultStr = JSON.stringify(Edit.arryRewardPlan);
            
            if ($("#IsNew").val() == 1 && Edit.arryRewardPlan.length < 1) {
                resultStr = "";
                alert("请至少添加一条奖励计划");
                return false;
            }

            // 累计签到需要判断天数是否重复
            if (GetHasDuplicateEndDayByRewardPlanList()) {
                App.showTips("天数存在重复，请重新配置");
                return;
            }

            var da = window.filterXSSVal($("#checkinActivityRemark").val().trim());//XSS过滤
            //if (da.replace(/<[^<>]+?>/g, '').replace(/(\s|&nbsp;)+/g, '') == "")
            //{
            //    da = "";
            //}

            var rewardPlanData = resultStr;
            if (rewardPlanData == "") {
                return false;
            }

            var formData = form.serializeObject();

            if (formData.IsOpenCheckin == "on") {
                formData.IsOpenCheckin = true;
            } else {
                formData.IsOpenCheckin = false;
            }
            if (formData.IsOpenLoop == "on") {
                formData.IsOpenLoop = true;
            } else {
                formData.IsOpenLoop = false;
            }

            if (formData.IsOpenCheckinForGroup == "on") {
                formData.IsOpenCheckinForGroup = true;
            } else {
                formData.IsOpenCheckinForGroup = false;
            }

            if (formData.IsOpenCheckinForPosition == "on") {
                formData.IsOpenCheckinForPosition = true;
            } else {
                formData.IsOpenCheckinForPosition = false;
            }
            // 如果开启签到，校验签到地理位置限制范围：默认显示5，不能为空或输入0,保留1位小数，按km统计
            if (formData.IsOpenCheckinForPosition){
                if (formData.PositionAreaLimit <= 0){
                    App.showTips("签到地理位置限制范围不能为空或输入0，请重新配置");
                    return;
                }
            }

            // 集团签到文案校验：非必填（5-30字符）
            if (formData.IsOpenCheckinForGroup && formData.GroupTips && formData.GroupTips.length>0){
                if (formData.GroupTips.length > 30 || formData.GroupTips.length < 5){
                    App.showTips("请输入5-30个字的集团签到限制提醒文案");
                    return false;
                }
            }

            if (formData.IsOpenMemberCard == "on") {
                formData.IsOpenMemberCard = true;
            } else {
                formData.IsOpenMemberCard = false;
            }
            formData.WecomConfigInfo = {
                Title: $("#WecomConfigInfoTitle").val(),
                SubTitle: $("#WecomConfigInfoSubTitle").val(),
                ConfigID: $("#WecomConfigInfoConfigID").val(),
                QrCodeID: $("#WecomConfigInfoQrCodeID").val(),
                SupportMulti: formData.WecomConfigInfoSupportMulti == "on",
            }
            formData.IsOpenCheckinForWecom = formData.IsOpenCheckinForWecom == "on";
            if (formData.IsOpenCheckinForWecom) {
                if (!(formData.WecomConfigInfo.ConfigID && formData.WecomConfigInfo.ConfigID.length > 0)) {
                    App.showTips("请选择企微二维码");
                    return false;
                }
                //if (!(formData.WecomConfigInfo.QrCodeID && formData.WecomConfigInfo.QrCodeID.length > 0)) {
                //    App.showTips("请选择正确的企微二维码");
                //    return false;
                //}
                if (formData.WecomConfigInfo.Title && formData.WecomConfigInfo.Title.length > 30) {
                    App.showTips("请输入不超过50个字的加企微页面主标题");
                    return false;
                }
                if (formData.WecomConfigInfo.SubTitle && formData.WecomConfigInfo.SubTitle.length > 50) {
                    App.showTips("请输入不超过50个字的加企微页面副标题");
                    return false;
                }
            }

            var memberCardList = [];
            $("input[name='MemberCardList']:checked").each(function (i, o) {
                memberCardList.push({ID: $(this).val(), Name: $(this).attr('data-name')});
            });
            var memberProCardLevelList = [];
            $("input[name='MemberProCardLevelList']:checked").each(function (i, o) {
                memberProCardLevelList.push({ID: $(this).val(), Name: $(this).attr('data-name')});
            });

            if (formData.IsOpenMemberCard && memberCardList.length == 0 && memberProCardLevelList.length == 0) {
                App.showTips("请先勾选会员卡");
                return false;
            }
            formData.MemberCardList = memberCardList;
            formData.MemberProCardLevelList = memberProCardLevelList;

            var postData = {
                formData: JSON.stringify(formData),
                rewardPlanData: rewardPlanData,
                checkinActivityRemark: da,
                memberCardList: memberCardList,
                memberProCardLevelList: memberProCardLevelList
            };

            var pageContent = $('form');
            App.blockUI(pageContent, false);
            var mallID = $("#MallID").val();

            $.ajax({
                type: "POST",
                data: postData,
                url: "/Checkin/DoEdit?mallID=" + mallID,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {

                            if (res.data) {
                                App.showTips(res.success ? res.data + "其他保存成功" : res.err, 1500, function () {
                                    //window.location.reload();
                                });
                            } else {

                                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                    window.location.reload();
                                });
                            }

                        } else {
                            App.showTips(res.err, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    // 企微二维码组件
    var InitWecom = function () {
        var businessCode = 8; // TODO:签到：企微管家业务配置
        $('#chooseWecomCode').click(function () {
            var mallId = $("#MallID").val();
            var configId = $("#WecomConfigInfoConfigID").val();
            // 初始化
            qyUtil.init({
                iframeId: 'divShowWecomModal',
                iframeUrl: Menu.$SiteDomain_MP + 'a/commpage/wecom/selectcode?mallID=' + mallId,  // 测试环境，企微码弹窗内嵌url（动态传入）
                confirmBtnId: 'btnConfirmWecom',
                data: {
                    businessConfigId: configId, // 首次配置没有值；配置过后，如果有值，要赋值，否则弹窗内部无法展示选中的项
                    businessCode: businessCode
                },
                confirm: function (e) {
                    // { qrCodeId , businessConfigId } = e  // 码id， 配置id
                    $("#WecomConfigInfoQrCodeID").val(e.qrCodeId);
                    $("#WecomConfigInfoConfigID").val(e.businessConfigId);
                    $("#WecomConfigInfoConfigLabel").text(e.businessConfigId);
                }
            });

        });
    }

    //请求卡券页面
    var GetCouponView = function () {

        var pageContent = $('#divShowCardVoucher').closest('.portlet');
        App.blockUI(pageContent, false);
        var mallid = $("#MallID").val();
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: SiteDomain_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divShowCardVoucher").html(res);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败!');
            }
        });
    }

    // 选择抽奖机会
    var SelectLottery = function () {
        $("#divShowLotteryModal").modal("show");
    }
    
    // 确认抽奖机会
    var ConfirmLotteryHandle = function () {
        var value = lotterySelected;
        if (value && value.LotteryID) {
            var label = "【" + value.LotteryID + "】" + value.LotteryName + "【" + value.LotteryTime + "】";
            $("#LotteryLabel").text(label);
            $("#LotteryID").val(value.LotteryID);
            $("#LotteryName").val(value.LotteryName);
            $("#LotteryTimeEnd").val(value.EndTime);
            $("#LotteryTimeBegin").val(value.StarTime);
            $("#LotteryTypeName").val(value.LotteryTypeName);
            $("#LotteryTypeID").val(value.LotteryType);
            $("#LotteryUrl").val(value.LotteryUrl);
            $("#LotteryVersion").val(2); // 抽奖机会版本：2-新版2.0

            $("#divShowLotteryModal").modal("hide");
            return;
        }
        App.showTips("请选择抽奖机会");
    }
    
    // 初始化抽奖机会组件
    var InitLottery = function () {
        var mallId = $("#MallID").val();
        var $iframe = $("#iframeLotteryPage");
        $iframe.attr("src", Menu.$SiteDomain_MP + "a/commpage/game?mallID=" + mallId + "&channelNo=30&key=" + Math.random());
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
                    StarTime: fromSource.StarTime,
                    EndTime: fromSource.EndTime,
                    LotteryTime: fromSource.LotteryTime,
                    LotteryUrl: fromSource.Url
                }
            }
        });
    }
    
    //请求抽奖数据
    var GetLottery = function () {
        $("#LotteryID").children().remove();
        var mallid = $("#MallID").val();
        $.ajax({
            type: "Post",
            async: false,
            url: "/Checkin/GetLotteryList?mallID=" + mallid,
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success == "1") {
                        var trs = "";
                        $.each(res.data, function (n, value) {
                            trs += "<option data-lname='" + value.Name + "' data-ltname='" + value.TypeName + "' data-ltid='" + value.Type + "' data-timeend='" + value.DisplayTimeEnd + "' data-timebegin='" + value.DisplayTimeBegin + "' value='" + value.ID + "'>【" + value.ID + "】" + value.Name + "【结束：" + value.DisplayTimeEnd + "】</option>";
                            if (n == 0) {
                                $("#LotteryName").val(value.Name);
                                $("#LotteryTimeEnd").val(value.DisplayTimeEnd);
                                $("#LotteryTimeBegin").val(value.DisplayTimeBegin);
                                $("#LotteryTypeName").val(value.TypeName);
                                $("#LotteryTypeID").val(value.Type);
                            }
                        });
                        $("#LotteryID").append(trs);

                    }
                }
            },
            error: function (res) {

            }
        });
    }

    //弹出新增奖励计划窗口
    var addContent = function () {
        clearText();
        $("#hxTitle").html("新增奖励计划");

        ToggleRewardRuleTypeTips();

        GetCouponView();

        $('#divShowReward').modal('show');
        formRewardPlan.validate().resetForm();
        $(".form-group").removeClass('has-error');

    }

    // 奖励计划页面显示内容根据 奖励规则设置 显示
    var ToggleRewardRuleTypeTips = function () {
        var selectedCheckinRewardRuleType = $("input[name='CheckinRewardRuleType']:checked").val();
        if (selectedCheckinRewardRuleType == 2) {
            $("#divCheckinRewardRuleTypeLabel1 #StartDay").hide();
            $("#divCheckinRewardRuleTypeLabel1 #StartDay").val(1);
            $("#divCheckinRewardRuleTypeLabel1 label").text("累计签到 ");
            $("#divCheckinRewardRuleTypeLabel2").hide();
        } else {
            $("#divCheckinRewardRuleTypeLabel1 #StartDay").val("");
            $("#divCheckinRewardRuleTypeLabel1 #StartDay").show();
            $("#divCheckinRewardRuleTypeLabel1 label").text("从第 ");
            $("#divCheckinRewardRuleTypeLabel2").show();
        }
    }

    // 获取累计签到需要判断天数是否重复
    var GetHasDuplicateEndDay = function (sortNum, endDay) {
        var hasDuplicateEndDay = false;
        var selectedCheckinRewardRuleType = $("input[name='CheckinRewardRuleType']:checked").val();
        if (selectedCheckinRewardRuleType == 2) {
            hasDuplicateEndDay = IsDuplicateEndDay(sortNum, endDay);
        }
        return hasDuplicateEndDay;
    };
    // 获取累计签到需要判断天数是否重复（已添加奖励计划的全部校验）
    var GetHasDuplicateEndDayByRewardPlanList = function () {
        var hasDuplicateEndDay = false;
        var selectedCheckinRewardRuleType = $("input[name='CheckinRewardRuleType']:checked").val();
        if (selectedCheckinRewardRuleType == 2) {
            for (let i = 0; i < Edit.arryRewardPlan.length; i++) {
                var rewardPlan = Edit.arryRewardPlan[i];
                hasDuplicateEndDay = IsDuplicateEndDay(rewardPlan.SortNum, rewardPlan.EndDay);
                if (hasDuplicateEndDay) {
                    break;
                }
            }
        }
        return hasDuplicateEndDay;
    };

    var IsDuplicateEndDay = function (sortNum, endDay) {
        var hasDuplicateEndDay = false;

        for (let i = 0; i < Edit.arryRewardPlan.length; i++) {
            var rewardPlan = Edit.arryRewardPlan[i];
            if (rewardPlan.SortNum != sortNum && rewardPlan.EndDay == endDay) {
                hasDuplicateEndDay = true;
                break;
            }
        }
        return hasDuplicateEndDay;
    };

    //保存新增的奖励计划
    var doAddContent = function () {

        if (formRewardPlan.validate().form() && dayValidate()) {
            //if (dayValidate()) {

            var startDay = $("#StartDay").val();
            var endDay = $("#EndDay").val();
            var sortNum = $("#SortNum").val();

            // 累计签到需要判断天数是否重复
            if (GetHasDuplicateEndDay(sortNum, endDay)){
                App.showTips("天数存在重复，请重新配置");
                return;
            }


            var trdata = {};
            var selectedRewardId = $("input[name='rewardPlanRadios']:checked")[0].id;
            if (selectedRewardId == "cardVoucherRadio") {
                var selectedCoupon = confirmOn();
                if (!selectedCoupon) {
                    return;
                }

                trdata.ID = 0;
                trdata.RewardType = 2;
                trdata.StartDay = startDay;
                trdata.EndDay = endDay;
                trdata.SortNum = sortNum;
                trdata.CardVoucherTypeName = selectedCoupon.TypeName;
                trdata.CardVoucherTypeID = selectedCoupon.Type;
                trdata.LotteryVersion = 0;
                trdata.CardVoucherID = selectedCoupon.ID;
                trdata.CardVoucherNo = selectedCoupon.RuleNo;
                trdata.RewardTitle = selectedCoupon.Name;
                trdata.CoverImage = selectedCoupon.CoverImage;
                trdata.Inventory = selectedCoupon.StoreCount;
                trdata.Available = selectedCoupon.StoreOverCount;
                trdata.UseNumber = 0;
                trdata.BalanceUseNumber = 0;
                trdata.PerDayLimite = 0;
                trdata.BalancePerDayLimite = 0;
                trdata.PerLimit = 0;
                trdata.Provide = selectedCoupon.MallOrShopName;
                trdata.IsSupportPassword = selectedCoupon.IsPwdForVerify ? "是" : "否";
                trdata.CardVoucherStatus = selectedCoupon.StatuName;
                trdata.Count = 1;
                var shopStr = "";
                selectedCoupon.JoinShopList.forEach(function (shop) {
                    shopStr += shop.Name + ",";
                });

                if (shopStr != "") {
                    shopStr = shopStr.substring(0, shopStr.length - 1);
                }

                trdata.ProvideShopList = shopStr;

            } else if (selectedRewardId == "bonusRadio") {

                var points = $("#Points").val();
                //var getLimit = $("#GetLimit").val();

                trdata.ID = 0;
                trdata.RewardType = 1;
                trdata.StartDay = startDay;
                trdata.EndDay = endDay;
                trdata.SortNum = sortNum;
                trdata.CardVoucherTypeName = "积分";
                trdata.CardVoucherTypeID = 0;
                trdata.LotteryVersion = 0;
                trdata.CardVoucherID = 0;
                trdata.CardVoucherNo = "";
                trdata.Count = points;
                trdata.RewardTitle = "";
                trdata.CoverImage = "";
                trdata.Inventory = "";
                trdata.Available = "";
                trdata.UseNumber = 0;
                trdata.BalanceUseNumber = 0;
                trdata.PerDayLimite = 0;
                trdata.BalancePerDayLimite = 0;
                trdata.PerLimit = 0;
                trdata.Provide = "商场";
                trdata.IsSupportPassword = "";
                trdata.CardVoucherStatus = "";
                trdata.ProvideShopList = "";
            } else if (selectedRewardId == "lotteryRadio") {
                var lotterycount = $("#LotteryCount").val();
                var lotteryid = $("#LotteryID").val();
                var lotteryname = $("#LotteryName").val();
                var lotterytypename = $("#LotteryTypeName").val();
                var lotterytypeid = $("#LotteryTypeID").val();
                var lotterytimeend = $("#LotteryTimeEnd").val();
                var lotterytimebegin = $("#LotteryTimeBegin").val();
                var lotteryVersion = $("#LotteryVersion").val();
                var lotteryUrl = $("#LotteryUrl").val();
                //var getLimit = $("#GetLimit").val();

                trdata.ID = 0;
                trdata.RewardType = 3;
                trdata.StartDay = startDay;
                trdata.EndDay = endDay;
                trdata.SortNum = sortNum;
                trdata.CardVoucherTypeName = lotterytypename;
                trdata.CardVoucherTypeID = lotterytypeid;
                trdata.LotteryVersion = lotteryVersion;
                trdata.LotteryUrl = lotteryUrl;
                trdata.CardVoucherID = 0;
                trdata.CardVoucherNo = lotteryid;
                trdata.Count = lotterycount;
                trdata.RewardTitle = lotteryname;
                trdata.LotteryTimeEnd = lotterytimeend;
                trdata.LotteryTimeBegin = lotterytimebegin;
                trdata.CoverImage = "";
                trdata.Inventory = "";
                trdata.Available = "";
                trdata.UseNumber = 0;
                trdata.BalanceUseNumber = 0;
                trdata.PerDayLimite = 0;
                trdata.BalancePerDayLimite = 0;
                trdata.PerLimit = 0;
                trdata.Provide = "商场";
                trdata.IsSupportPassword = "";
                trdata.CardVoucherStatus = "";
                trdata.ProvideShopList = "";
            }

            addContentTr(trdata, startDay, endDay, sortNum);

            $('#divShowReward').modal('hide');

        }
    }

    var currentUpdateElement;

    var uptypeLimite;
    //打开编辑券投放量窗口
    var showdivEditeReward = function (thisele, uptype, ruleNo, name, storeCount, storeOverGount) {

        currentUpdateElement = $(thisele);
        uptypeLimite = uptype;

        $("#td_RuleNo").html(ruleNo);
        $("#td_Name").html(name);
        $("#td_StoreCount").html(storeCount);
        $("#td_StoreOverGount").html(storeOverGount);
        $("#ChangeNum").val("");
        $("#txt_UpdateStoreCount").val("");
        $('#div_UpdateStoreCount').modal('show');
    };
    //更改数量
    var updateEditeReward = function () {
        if (formEditeReward.validate().form()) {

            var sortindex = currentUpdateElement.attr("data-sort");

            if ($("#inlineRadio3").is(":checked")) {
                $("#ChangeNum").val($("#txt_UpdateStoreCount").val());
            }
            else {
                $("#ChangeNum").val(-$("#txt_UpdateStoreCount").val());
            }
            var chnageNumber = $("#ChangeNum").val();
            for (var i = 0; i < Edit.arryRewardPlan.length; i++) {
                if (Edit.arryRewardPlan[i].SortNum == sortindex) {

                    var num = 0;
                    //剩余投放量
                    if (uptypeLimite == 0) {
                        var changenum = Number(Edit.arryRewardPlan[i].BalanceUseNumber) + Number(chnageNumber);
                        if (changenum < 0) {
                            App.showTips("剩余投放量不能小于0");
                            num = Edit.arryRewardPlan[i].BalanceUseNumber;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].BalanceUseNumber = changenum;
                            Edit.arryRewardPlan[i].UseNumber = Number(Edit.arryRewardPlan[i].UseNumber) + Number(chnageNumber);

                            $("#UseNumber_" + sortindex).html(Edit.arryRewardPlan[i].UseNumber);

                        }
                    }
                    //每日上限
                    else if (uptypeLimite == 1) {
                        var changenum = Number(Edit.arryRewardPlan[i].PerDayLimite) + Number(chnageNumber);
                        if (changenum < 0) {
                            App.showTips("每日上限不能小于0");
                            num = Edit.arryRewardPlan[i].PerDayLimite;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].PerDayLimite = changenum;
                        }
                    }
                    //每人至多领取
                    else if (uptypeLimite == 2) {
                        var changenum = Number(Edit.arryRewardPlan[i].PerLimit) + Number(chnageNumber);
                        if (changenum < 0) {
                            App.showTips("每人至多领取量不能小于0");
                            num = Edit.arryRewardPlan[i].PerLimit;
                        }
                        else {
                            num = Edit.arryRewardPlan[i].PerLimit = changenum;
                        }
                    }

                    currentUpdateElement.html("<i class='icon-edit icon-white'></i>" + num);
                    break;
                }
            }

            $('#div_UpdateStoreCount').modal('hide');

        }
    };

    var showShopList = function (shoplistStr) {
        App.showTips(shoplistStr);
    }

    //清除弹出文本框内容
    var clearText = function () {
        //券积分重置
        $("#divShowCardVoucher").show();
        //$("#cardVoucherRadio").click();
        $("#cardVoucherRadio").click();
        $("#cardVoucherRadio").click();
        $("#divShowBonus").hide();

        $("#StartDay").val("");
        $("#EndDay").val("");
        $("#SortNum").val(0);
        $("#Points").val("");
        $("#GetLimit").val("");
        $("#LotteryCount").val("");

        // 清除抽奖机会内容
        $("#LotteryLabel").text("");
        $("#LotteryID").val("");
        $("#LotteryName").val("");
        $("#LotteryTimeEnd").val("");
        $("#LotteryTimeBegin").val("");
        $("#LotteryTypeName").val("");
        $("#LotteryTypeID").val("");
    }

    var setValidate = function (rewardtype) {
        //积分验证
        if (rewardtype == "bonus") {

            $('#Points').rules("add", { required: true, digits: true, min: 1, messages: { required: "请输入积分", min: "积分不能小于1", digits: "积分必须是正整数" } });
            //$('#GetLimit').rules("add", { required: true, digits: true, messages: { required: "请输入领取份数" } })
            $('#LotteryCount').rules("remove");
            $('#LotteryID').rules("remove");
        }
        //券验证
        else if (rewardtype == "cardvoucher") {

            $('#Points').rules("remove");
            //$('#GetLimit').rules("remove");
            $('#LotteryCount').rules("remove");
            $('#LotteryID').rules("remove");
        }
        //抽奖验证
        else if (rewardtype == "lottery") {

            $('#Points').rules("remove");
            $('#LotteryCount').rules("add", { required: true, digits: true, min: 1, messages: { required: "请输入奖励机会", min: "数值不能小于1", digits: "数值必须是正整数" } });
            $('#LotteryID').rules("add", { required: true, messages: { required: "请选择抽奖" } });

            //$('#GetLimit').rules("remove");
        }
    }

    //添加奖励计划（TR）
    // reload: 是否重新选择奖励设置规则后的重新加载
    var addContentTr = function (item, startDay, endDay, sortNum, reload = false) {

        var rewardPlan = {};
        if (sortNum == 0) {
            if (reload) {
                rewardPlan = item;
            } else {
                rewardPlan.ID = 0;
                item.SortNum = rewardPlan.SortNum = planSortNum;
                rewardPlan.StartDay = startDay;
                rewardPlan.EndDay = endDay;
                rewardPlan.CardVoucherID = item.CardVoucherID;
                rewardPlan.UseNumber = 0;
                rewardPlan.BalanceUseNumber = 0;
                rewardPlan.PerDayLimite = 0;
                rewardPlan.PerLimit = 0;
                rewardPlan.CardVoucherTypeID = item.CardVoucherTypeID;
                rewardPlan.CardVoucherTypeName = item.CardVoucherTypeName;
                rewardPlan.RewardType = item.RewardType;
                rewardPlan.BalancePerDayLimite = 0;
                rewardPlan.RewardTitle = encodeURIComponent(item.RewardTitle);
                rewardPlan.CardVoucherNo = item.CardVoucherNo;
                rewardPlan.Count = item.Count;
                rewardPlan.RewardTitle = item.RewardTitle;
                rewardPlan.LotteryTimeEnd = item.LotteryTimeEnd;
                rewardPlan.LotteryTimeBegin = item.LotteryTimeBegin;
                rewardPlan.LotteryVersion = item.LotteryVersion;
                rewardPlan.LotteryUrl = item.LotteryUrl;
            }
            //有效
            Edit.arryRewardPlan.push(rewardPlan);
            planSortNum = planSortNum + 1;
        }
        else {
            Edit.arryRewardPlan.forEach(function (rp, i) {
                if (rp.SortNum == sortNum) {
                    if (rp.CardVoucherID != item.CardVoucherID) {
                        rp.ID = 0;
                    }
                    rp.StartDay = startDay;
                    rp.EndDay = endDay;
                    rp.CardVoucherID = item.CardVoucherID;
                    rp.UseNumber = 0;
                    rp.BalanceUseNumber = 0;
                    rp.PerDayLimite = 0;
                    rp.PerLimit = 0;
                    rp.CardVoucherTypeID = item.CardVoucherTypeID;
                    rp.CardVoucherTypeName = item.CardVoucherTypeName;
                    rp.RewardType = item.RewardType;
                    rp.BalancePerDayLimite = 0;
                    rp.RewardTitle = item.RewardTitle;
                    rp.CardVoucherNo = item.CardVoucherNo;
                    rp.Count = item.Count;
                    rp.RewardTitle = item.RewardTitle;
                    rp.LotteryTimeEnd = item.LotteryTimeEnd;
                    rp.LotteryTimeBegin = item.LotteryTimeBegin;
                    rp.LotteryVersion = item.LotteryVersion;
                    rp.LotteryUrl = item.LotteryUrl;
                    rewardPlan = rp;

                }
            })
        }
        var trHtml = "";
        var editetr;
        if (sortNum == 0) {
            trHtml = "<tr>";
        }
        else {
            editetr = $("input[data-name='SortNum'][ value=" + sortNum + "]").parents("tr");
            editetr.html("");
        }

        var selectedRewardId = $("input[name='rewardPlanRadios']:checked")[0].id;
        if (reload){
            selectedRewardId = item.RewardTypeText.toLowerCase() + "Radio";
        }

        var selectedCheckinRewardRuleType = $("input[name='CheckinRewardRuleType']:checked").val();
        var showTimeDesc = "";
        if (selectedCheckinRewardRuleType == 2)
        {
            showTimeDesc = "累计签到 ";
        }
        else
        {
            showTimeDesc = "第 " + item.StartDay + " 天至第 ";
        }
        
        trHtml += "<td>" 
            + " <input data-name='SortNum' type='hidden' value='" + item.SortNum + "' />"
            + " <input data-name='ID' type='hidden' value='" + item.ID + "' />"
            + " <input data-name='RewardType' type='hidden' value=" + item.RewardType + " />"
            + " <input data-name='StartDay' type='hidden' value=" + item.StartDay + " />"
            + " <input data-name='EndDay' type='hidden' value=" + item.EndDay + " />"
            + " <span>" + showTimeDesc + item.EndDay + " 天</span>"
            + " <input data-name='LotteryUrl' type='hidden' value=" + item.LotteryUrl + " />"
            + " <input data-name='LotteryVersion' type='hidden' value=" + item.LotteryVersion + " />"
            + " <input data-name='LotteryTimeEnd' type='hidden' value=" + item.LotteryTimeEnd + " />"
            + " <input data-name='LotteryTimeBegin' type='hidden' value=" + item.LotteryTimeBegin + " />"
            + "</td>";
        trHtml += "<td><span data-name='CardVoucherTypeName'>" + item.CardVoucherTypeName + "</span></td>";
        trHtml += "<td><input data-name='CardVoucherTypeID' type='hidden' value=" + item.CardVoucherTypeID + " /> <input data-name='CardVoucherID' type='hidden' value=" + item.CardVoucherID + " /> <span data-name='CardVoucherNo'>" + item.CardVoucherNo + "</span></td>";
        trHtml += "<td><span data-name='RewardTitle'>" + item.RewardTitle + "</span></td>";
        trHtml += "<td><span data-name='Count'>" + item.Count + "</span>";
        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {
            trHtml += "<span>张</span></td>";
        } else if (selectedRewardId.toLowerCase() == "lotteryRadio".toLowerCase()) {
            trHtml += "<span>次</span></td>";
        } else {
            trHtml += "</td>";
        }
        //trHtml += "<td> <img src='" + setFirstImg(item.CoverImage) + "'/><span data-name='CoverImage' style='display: none;'>" + item.CoverImage + "</span></td>";

        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {
            trHtml += "<td><span data-name='Inventory'>" + item.Inventory + "</span></td>";
        }
        else {
            trHtml += "<td><span data-name='Inventory'>" + "--" + "</span></td>";
        }
        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {
            trHtml += "<td><span data-name='Available'>" + item.Available + "</span></td>";
        }
        else {
            trHtml += "<td><span data-name='Available'>" + "--" + "</span></td>";
        }


        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {
            trHtml += "<td> <input id='UseNumber_" + item.SortNum + "' name='UseNumber_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.UseNumber + "'></td>";
        }
        else {
            trHtml += "<td><span data-name='UseNumber'>" + "--" + "</span></td>";
        }
        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {
            trHtml += "<td><span id='BalanceUseNumber_" + item.SortNum + "' data-name='BalanceUseNumber'>" + item.BalanceUseNumber + "</span></td>";
        }

        else {
            trHtml += "<td><span id='BalanceUseNumber_" + item.SortNum + "' data-name='BalanceUseNumber'>" + "--" + "</span></td>";
        }
        //if ($("#IsNew").val() == 2) {

        //}
        //trHtml += "<td> <input id='PerDayLimite_" + item.SortNum + "' name='PerDayLimite_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.PerDayLimite + "'></td>";
        //if ($("#IsNew").val() == 2) {
        //trHtml += "<td><span  id='BalancePerDayLimite_" + item.SortNum + "'data-name='BalancePerDayLimite'>" + item.BalancePerDayLimite + "</span></td>";
        //}

        //trHtml += "<td> <input id='PerLimit_" + item.SortNum + "' name='PerLimit_" + item.SortNum + "' type='text' placeholder='' class='form-control' value='" + item.PerLimit + "'></td>";

        if (item.Provide == "商家") {
            var jsStr = 'Edit.showShopList("' + item.ProvideShopList + '")';
            trHtml += "<td><a class='btn btn-xs green' data-sort=" + item.SortNum + " onclick='" + jsStr + "'><i class='icon-reorder icon-white'></i>" + item.Provide + "</a></td>";
        }
        else if (item.Provide == "商场") {
            trHtml += "<td><span data-name='Provide'>" + item.Provide + "</span></td>";
        }
        else {
            trHtml += "<td><span data-name='Provide'>商场</span></td>";
        }

        trHtml += "<td><span data-name='IsSupportPassword'>" + item.IsSupportPassword + "</span></td>";
        trHtml += "<td><span data-name='CardVoucherStatus'>" + item.CardVoucherStatus + "</span></td>";
        trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editContent(this)'><i class='icon-edit icon-white'></i>编辑</a><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";

        if (sortNum == 0) {
            trHtml += "</tr>";
            $("#tblContent tbody").append(trHtml);
        }
        else {
            editetr.html(trHtml);
        }

        $("#trEmptyData").remove();

        //卡券奖励

        if (selectedRewardId.toLowerCase() == "cardVoucherRadio".toLowerCase()) {

            $("#UseNumber_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerUseNumber: rewardPlan, messages: { required: "请输入投放量", digits: "请输入正整数", min: "投放量不能小于1" } });
            //$("#PerDayLimite_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerDayLimite: rewardPlan, messages: { required: "请输入每日上限", digits: "请输入数字", min: "上限不能小于1" } });
        }

        //$("#PerLimit_" + item.SortNum).rules("add", { required: true, digits: true, min: 1, dataTriggerPerLimit: rewardPlan, messages: { required: "请输入每人至多领取数", digits: "请输入数字", min: "上限不能小于1" } });



    }

    //编辑奖励计划
    var editTr = null;
    var editContent = function (elem) {

        $('#divShowReward').modal('show');
        //clearText();
        $("#hxTitle").html("编辑奖励计划");
        editTr = $(elem).parents("tr");

        ToggleRewardRuleTypeTips();

        var rewardPlan = {
            CardVoucherNo: $(editTr).find('span[data-name="CardVoucherNo"]').text(),
            startDay: $(editTr).find('input[data-name="StartDay"]').val(),
            endDay: $(editTr).find('input[data-name="EndDay"]').val(),
            RewardType: $(editTr).find('input[data-name="RewardType"]').val(),
            SortNum: $(editTr).find('input[data-name="SortNum"]').val(),
            RewardTitle: $(editTr).find('span[data-name="RewardTitle"]').text(),
            PerLimit: $(editTr).find('span[data-name="PerLimit"]').text(),
            Count: $(editTr).find('span[data-name="Count"]').text(),
        };

        $("#StartDay").val(rewardPlan.startDay);
        $("#EndDay").val(rewardPlan.endDay);
        $("#SortNum").val(rewardPlan.SortNum);

        //奖励积分
        if (rewardPlan.RewardType == 1) {
            $("#bonusRadio").click();
            $("#bonusRadio").click();
            $("#Points").val(rewardPlan.Count);
            $("#GetLimit").val(rewardPlan.PerLimit);
        }
        //券奖励
        if (rewardPlan.RewardType == 2) {
            $("#cardVoucherRadio").click();
            $("#cardVoucherRadio").click();
            GetCouponView();
        }
        //抽奖机会
        if (rewardPlan.RewardType == 3) {
            $("#lotteryRadio").click();
            $("#lotteryRadio").click();
            $("#LotteryCount").val(rewardPlan.Count);
            $("#LotteryID").val(rewardPlan.CardVoucherNo);

            $("#LotteryName").val(rewardPlan.RewardTitle);
            $("#LotteryTypeID").val($(editTr).find('input[data-name="CardVoucherTypeID"]').val());
            $("#LotteryTypeName").val($(editTr).find('span[data-name="CardVoucherTypeName"]').text());

            $("#LotteryUrl").val($(editTr).find('input[data-name="LotteryUrl"]').val());
            $("#LotteryVersion").val($(editTr).find('input[data-name="LotteryVersion"]').val());
            $("#LotteryTimeEnd").val($(editTr).find('input[data-name="LotteryTimeEnd"]').val());
            $("#LotteryTimeBegin").val($(editTr).find('input[data-name="LotteryTimeBegin"]').val());

            var lotteryTime = "【" + $("#LotteryTimeBegin").val() + "至" + $("#LotteryTimeEnd").val() + "】";
            var label = "【" + $("#LotteryID").val() + "】" + $("#LotteryName").val() + lotteryTime;
            $("#LotteryLabel").text(label);
        }
    }

    //删除奖励计划（TR）
    var delContent = function (elem) {
        if (confirm("确认要删除该记录？")) {
            isEditContent = 1;
            $(elem).parents("tr").remove();

            if ($("#tblContent tbody tr").length == 0) {
                $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='16' style='text-align: center;'>暂无数据</td></tr>");
            }
            editTr = $(elem).parents("tr");

            var sortNum = $(editTr).find('input[data-name="SortNum"]').val();

            //数据数据集合中该条数据

            Edit.arryRewardPlan.forEach(function (rp, i) {
                if (rp.SortNum == sortNum) {

                    Edit.arryRewardPlan.splice(i, 1)
                }
            });
        }
    }

    //获取奖励计划
    var getContentInfo = function () {
        var resultStr = "";
        $("#tblContent tbody tr").each(function (i, tr) {
            var rewardPlan = {
                ID: $(tr).find('span[data-name="ID"]').text(),
                StartDay: $(tr).find('span[data-name="StartDay"]').text(),
                EndDay: $(tr).find('span[data-name="EndDay"]').text(),
                CardVoucherID: $(tr).find('span[data-name="CardVoucherID"]').text(),
                UseNumber: $(tr).find('span[data-name="UseNumber"]').text(),
                PerDayLimite: $(tr).find('span[data-name="PerDayLimite"]').text(),
                CardVoucherTypeID: $(tr).find('span[data-name="CardVoucherTypeID"]').text(),
            };

            //有效
            Edit.arryRewardPlan.push(rewardPlan);
        });

        if (arrry.length > 0) {
            resultStr = JSON.stringify(arrry);
        }
        else {
            resultStr = "";
            alert("请至少添加一条奖励计划");
            return false;
        }

        return resultStr;
    }

    var setFirstImg = function (photo) {
        if (photo) {
            return App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(photo, 50, 1);
        }
        else {
            return "";
        }

    }

    var dayValidate = function () {
        var maxDays = 99999;  // 最大天数
        var startDay = $("#StartDay").val();
        var endDay = $("#EndDay").val();
        var integer = /^[1-9]\d*$/;

        if ($.trim(startDay) == "") {
            //alert("请填写起始天数");
            App.showTips('请填写起始天数');
            return false;
        }

        if ($.trim(endDay) == "") {
            //alert("请填写结束天数");
            App.showTips('请填写结束天数');
            return false;
        }

        if (!integer.test(startDay) || !integer.test(endDay)) {
            //alert("天数必须是大于0的整数");
            App.showTips('天数必须是大于0的整数');
            return false;
        }
        if (parseInt(startDay) > maxDays) {
            App.showTips('天数必须是小于 ' + maxDays + ' 的整数');
            return false;
        }
        if (parseInt(endDay) > maxDays) {
            App.showTips('天数必须是小于 ' + maxDays + ' 的整数');
            return false;
        }

        if (parseInt(startDay) > parseInt(endDay)) {
            //alert("结束天数必须大于等于起始天数");
            App.showTips('结束天数必须大于等于起始天数');
            return false;
        }

        return true;
    }


    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //Name: {
                //    required: true
                //},
                EffectEndTime: {
                    required: true
                }
            },

            messages: {
                //Name: {
                //    required: "请输入签到规则名称"
                //},
                EffectEndTime: {
                    required: "结束时间不能为空"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        formRewardPlan.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }


        });

        formEditeReward.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                txt_UpdateStoreCount: {
                    required: true,
                    integer: true,
                },

            },
            messages: {
                txt_UpdateStoreCount: {
                    required: "请填更改数量",
                    integer: "请输入非0的调整量",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }


        });

        //拓展验证方法
        jQuery.validator.addMethod("compareTime", function (value, element, params) {

            return !App.compareDateTime(params, value);
        }, "生效时间不能小于最晚时间");

        $("#EffectEndTime").change(function () {
            $(this).valid();
        });

        //拓展验证方法
        jQuery.validator.addMethod("compareNum", function (value, element, params) {

            var stday = parseInt($("#StartDay").val());
            var enday = parseInt($("#EndDay").val());
            if (enday >= stday) {
                return true;
            }
            else {
                return false;
            }

        }, "结束天数大于等于起始天数");

        //拓展验证方法
        jQuery.validator.addMethod("dataTriggerUseNumber", function (value, element, params) {
            params.UseNumber = value;

            if ($("#BalanceUseNumber_" + params.SortNum)) {
                $("#BalanceUseNumber_" + params.SortNum).html(value);
                params.BalanceUseNumber = value;
            }
            return true;
        }, "");
        //拓展验证方法
        jQuery.validator.addMethod("dataTriggerPerDayLimite", function (value, element, params) {
            params.PerDayLimite = value;
            return true;
        }, "");

        jQuery.validator.addMethod("dataTriggerPerLimit", function (value, element, params) {
            params.PerLimit = value;
            return true;
        }, "");

        jQuery.validator.addMethod("integer", function (value, element, params) {
            params.PerLimit = value;

            var integer = /^-?[1-9]\d*$/;
            if (integer.test(value)) {
                return true;
            }
            else {
                return false;
            }
            return true;
        }, "请输入整数");

        Edit.arryRewardPlan = arpArr;
        Edit.continuityRewardPlanRuleList = continuityRewardPlanRuleList;
        Edit.cumulativeRewardPlanRuleList = cumulativeRewardPlanRuleList;

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            startDate: new Date(),
            forceParse: false,
            language: 'cn'
        });

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#EffectEndTime").val() != "") {
                var endDate = new Date($("#EffectEndTime").val());
                var cEndDate = endDate.setDate(endDate.getDate() - 1);
                var lastEndDate = new Date(cEndDate).Format("yyyy-MM-dd");
                $(".startForm_Date").datepicker("setEndDate", lastEndDate);
            } else {
                $(".startForm_Date").datepicker("setEndDate", "");
            }
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#EffectTime").val() != "") {
                var startDate = new Date($("#EffectTime").val());
                var cStartDate = startDate.setDate(startDate.getDate() + 1);
                var lastStartDate = new Date(cStartDate).Format("yyyy-MM-dd");
                $(".endForm_Date").datepicker("setStartDate", lastStartDate);
            } else {
                $(".endForm_Date").datepicker("setStartDate", "");
            }
        });

        $('#btnSave').click(function () {
            postData();
        });

        // 更换签到奖励规则设置
        $("input[name='CheckinRewardRuleType']").change(function (e) {
            let currentRewardRule = $(e.currentTarget).val();
            // 保存旧的奖励规则
            planSortNum = 1;
            Edit.arryRewardPlan = new Array();
            let selectRewardPlanRuleList = new Array();
            if (currentRewardRule == 2) {
                selectRewardPlanRuleList = Edit.cumulativeRewardPlanRuleList;
            } else {
                selectRewardPlanRuleList = Edit.continuityRewardPlanRuleList;
            }
            let _html = '<tr id="trEmptyData">';
            _html += '<td colSpan="16" style="text-align: center;">暂无数据</td>';
            _html += '</tr>';
            $("#tblContent tbody").html(_html);
            if (selectRewardPlanRuleList && selectRewardPlanRuleList.length > 0) {
                for (const item of selectRewardPlanRuleList) {
                    addContentTr(item, item.StartDay, item.EndDay, 0, true);
                }
            }
        });

        //积分奖励券奖励切换
        $("input[name='rewardPlanRadios']").change(function (e) {

            if (e.currentTarget.id == "cardVoucherRadio") {

                $("#divShowBonus").hide();
                $("#divShowCardVoucher").show();
                $("#divShowLottery").hide();
                setValidate("cardvoucher");
                GetCouponView();

            } else if (e.currentTarget.id == "bonusRadio") {

                $("#divShowBonus").show();
                $("#divShowCardVoucher").hide();
                $("#divShowLottery").hide();
                setValidate("bonus");

            } else if (e.currentTarget.id == "lotteryRadio") {
                $("#divShowBonus").hide();
                $("#divShowCardVoucher").hide();
                $("#divShowLottery").show();
                setValidate("lottery");
                // GetLottery();
            }

        });
        //选择抽奖
        $("#LotteryID").change(function () {
            $("#LotteryName").val($(this).find("option:selected").attr("data-lname"));
            $("#LotteryTimeEnd").val($(this).find("option:selected").attr("data-timeend"));
            $("#LotteryTimeBegin").val($(this).find("option:selected").attr("data-timebegin"));
            $("#LotteryTypeName").val($(this).find("option:selected").attr("data-ltname"));
            $("#LotteryTypeID").val($(this).find("option:selected").attr("data-ltid"));

        });
        // 开启签到
        $('#IsOpenCheckin').change(function () {
            if ($(this).is(":checked")) {
                if ($('#IsOpenLoopArea').is(':hidden')) {
                    $('#IsOpenLoopArea').show();
                }
                if ($('#IsOpenMemberCardArea').is(':hidden')) {
                    $('#IsOpenMemberCardArea').show();
                }
            } else {
                if (!$('#IsOpenLoopArea').is(':hidden')) {
                    $('#IsOpenLoopArea').hide();
                }
                if (!$('#IsOpenMemberCardArea').is(':hidden')) {
                    $('#IsOpenMemberCardArea').hide();
                }
            }
        });


        // 开启签到
        $('#IsOpenCheckin').change(function () {
            if ($(this).is(":checked")) {
                if ($('#IsOpenCheckinForGroupArea').is(':hidden')) {
                    $('#IsOpenCheckinForGroupArea').show();
                }
            } else {
                if (!$('#IsOpenCheckinForGroupArea').is(':hidden')) {
                    $('#IsOpenCheckinForGroupArea').hide();
                }
            }
        });

        // 开启集团签到
        $('#IsOpenCheckinForGroup').change(function () {
            if ($(this).is(":checked")) {
                if ($('#IsOpenCheckinForGroupTips').is(':hidden')) {
                    $('#IsOpenCheckinForGroupTips').show();
                }
            } else {
                if (!$('#IsOpenCheckinForGroupTips').is(':hidden')) {
                    $('#IsOpenCheckinForGroupTips').hide();
                }
            }
        });

        //会员权限限制开关控制
        $("#IsOpenMemberCard").change(function () {
            if ($(this).is(":checked")) {
                $("#mallCardCheckboxDiv").show();
            } else {
                $("#mallCardCheckboxDiv").hide();
            }
        });

        // 商场定位限制开关控制
        $("#IsOpenCheckinForPosition").change(function () {
            if ($(this).is(":checked")) {
                $("#CheckinForPositionLimitArea").show();
            } else {
                $("#CheckinForPositionLimitArea").hide();
            }
        });

        // 开启加企微签到
        $('#IsOpenCheckinForWecom').change(function () {
            if ($(this).is(":checked")) {
                $('#IsOpenCheckinForWecomTitleArea').show();
                $('#IsOpenCheckinForWecomSubTitleArea').show();
                $('#IsOpenCheckinForWecomSupportMultiArea').show();
            } else {
                $('#IsOpenCheckinForWecomTitleArea').hide();
                $('#IsOpenCheckinForWecomSubTitleArea').hide();
                $('#IsOpenCheckinForWecomSupportMultiArea').hide();
            }
        });

    }

    return {
        init: function () {
            handleEdit();
            InitLottery();
            InitWecom();
        },
        addContent: addContent,
        delContent: delContent,
        doAddContent: doAddContent,
        editContent: editContent,
        arryRewardPlan: arryRewardPlan,
        continuityRewardPlanRuleList: new Array(),
        cumulativeRewardPlanRuleList: new Array(),
        showdivEditeReward: showdivEditeReward,
        updateEditeReward: updateEditeReward,
        setFirstImg: setFirstImg,
        showShopList: showShopList,
        SelectLottery: SelectLottery,
        ConfirmLotteryHandle: ConfirmLotteryHandle,
    };

}();