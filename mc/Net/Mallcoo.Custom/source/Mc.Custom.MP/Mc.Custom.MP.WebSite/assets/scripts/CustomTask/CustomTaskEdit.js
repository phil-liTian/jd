var Edit = function () {

    var updateCountRow;
    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    let disabledInitData = function () {
        if (!isNullOrEmpty($("#ActivityTime").val())) {
            let ActivityTimeBegin = new Date($("#ActivityTime").val().split("~")[0])
            let index = 0
            if (ActivityTimeBegin.toDateString() == new Date().toDateString()) {
                while (true) {
                    if ($("[name='TaskType_" + index + "']").length > 0) {
                        let needInit = $("[name='TaskType_" + index + "']").parents(".tasktype").find("[name='NeedInit_" + index + "']")
                        needInit.click();
                        needInit.attr("disabled", "disabled")
                    } else {
                        break;
                    }
                    index++;
                }
            } else {
                while (true) {
                    if ($("[name='TaskType_" + index + "']").length > 0) {
                        let needInit = $("[name='TaskType_" + index + "']").parents(".tasktype").find("[name='NeedInit_" + index + "']")
                        needInit.removeAttr("disabled")
                    } else {
                        break;
                    }
                    index++;
                }
            }
        }
    }
    function addDate(date, days) {
        var d = new Date(date);
        d.setDate(d.getDate() + days);
        return d;
    }
    var initDateTime = function (selecter, maxDate) {
        let options = {
            "timePicker": false,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        }
        if (maxDate) {
            if (!isNullOrEmpty($("#ActivityTime").val())) {
                options["maxDate"] = addDate($("#ActivityTime").val().split("~")[0], -1)
            }
        }
        $(selecter).daterangepicker(options)
        $(selecter).on('apply.daterangepicker', function (ev, picker) {
            if (selecter == "#ActivityTime") {
                let index = 0
                while (true) {
                    if ($("[name='TaskType_" + index + "']").length > 0) {
                        let subtaskTime = $("[name='TaskType_" + index + "']").parents(".tasktype").find("#SubtaskTime").val()
                        if (!isNullOrEmpty(subtaskTime)) {
                            if (new Date(subtaskTime.split("~")[1]) > addDate(picker.startDate, -1)) {
                                App.showTips('子任务初始化结束时间不能大于活动开始时间');
                                return
                            }
                        }
                    } else {
                        break;
                    }
                    index++;
                }
            } else {
                if (!isNullOrEmpty($("#ActivityTime").val()) && new Date($("#ActivityTime").val().split("~")[0]) < new Date(picker.endDate)) {
                    App.showTips('子任务初始化结束时间不能大于活动开始时间');
                    return
                }
            }
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            //disabledInitData()
        });
        $(selecter).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }
    function getSysFuncUrl(requestData, callback) {
        $.ajax({
            type: "POST",
            data: requestData,
            url: "/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    callback(res.data.Url);
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }
    var sysfunctionValid = function (obj) {
        var requestData = obj.getSysfunctionResult();
        if (requestData.success === true || requestData.CmsType === "0") {
            return requestData;
        } else {
            App.showTips(requestData.err);
            return null;
        }
    };

    var initSysLink = function (selecter, index) {
        var isUpdateSysRes = false;
        selecter.commonSysfunction({
            //domain: App.currentDomainUrl,//MP后台的域名http://mp-t.mallcoo.cn
            domain: location.hostname.indexOf('mp-t') == -1 ? 'https://mp.mallcoo.cn/' : 'https://mp-t.mallcoo.cn/',
            mallID: mallid,//MallID
            isEdit: true,//新增还是编辑
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: [],//资源ID列表
            showNoOption: true,//显示“无”选项
            showMiniOption: true,//显示小程序选项
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                if (isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                    var requestData = this.element.getSysfunctionResult();
                    if (requestData.CmsType === '0') {
                        this.element.find('~input').val('');
                    } else {
                        if (requestData.success === true) {
                            var that = this;
                            getSysFuncUrl(requestData, function (url) {
                                if (url.indexOf('//') == 0) {
                                    url = "https:" + url;
                                }
                                that.element.next().val(url);
                                that.element.next().next().val(JSON.stringify(requestData));
                                that.element.next().next().next().val(requestData.ResDesc);
                            })
                        } else {
                            //App.showTips(requestData.err);
                        }
                    }
                }
            }
        });
        isUpdateSysRes = true;
        $('body').append($('.mc-sysfunction-modal'));
        setTimeout(function () {
            $(".radio-list .radio-inline").css("display", "")
            if (!isNaN(index)) {
                selecter.find("[name='mc-sysfunction-cmstype0']").attr("name", "'mc-sysfunction-cmstype" + (index + 1))
            } else {
                selecter.find("[name='mc-sysfunction-cmstype0']").attr("name", "'mc-sysfunction-cmstype1")
            }
        }, 200)
    }
    var initRadio = function (selecter, index, change) {
        $(selecter).attr("for", $(selecter).attr("for").split("_")[0] + "_" + index)
        $(selecter).find(".radio").attr("id", $(selecter).find(".radio").attr("id").split("_")[0] + "_" + index)
        $(selecter).find("input[type='radio']").attr("id", $(selecter).find("input[type='radio']").attr("id").split("_")[0] + "_" + index).attr("name", $(selecter).find("input[type='radio']").attr("name").split("_")[0] + "_" + index)
        if (change) {
            $(selecter).find("input[type='radio']").change(change)
        }
    }
    var initCheck = function (selecter, index, change) {
        $(selecter).attr("for", $(selecter).attr("for").split("_")[0] + "_" + index)
        $(selecter).find(".checker").attr("id", $(selecter).find(".checker").attr("id").split("_")[0] + "_" + index)
        $(selecter).find("input[type='checkbox']").attr("id", $(selecter).find("input[type='checkbox']").attr("id").split("_")[0] + "_" + index).attr("name", $(selecter).find("input[type='checkbox']").attr("name").split("_")[0] + "_" + index)
        if (change) {
            $(selecter).find("input[type='checkbox']").change(change)
        }
    }

    var TaskType_change = function () {
        $this = $(this)
        $this.parent().addClass("checked")
        if ($this.val() == 1) {
            $this.parents(".subtask").find(".jindutiao").show()
            $this.parents(".subtask").find(".feijindutiao").hide()
            $("#feijindutiao_" + $this.attr("id").split("_")[1]).parent().removeClass("checked")
        } else {
            $this.parents(".subtask").find(".feijindutiao").show()
            $this.parents(".subtask").find(".jindutiao").hide()
            $("#jindutiao_" + $this.attr("id").split("_")[1]).parent().removeClass("checked")
        }
    }
    var AmountOrNumber_Change = function () {
        $this = $(this);
        $this.parent().addClass("checked")
        if ($this.val() == 1) {
            $this.parents(".jindutiao").find("#TaskTypeAmount").removeAttr("disabled")
            $this.parents(".jindutiao").find("#TaskTypeNumber").prev().find("span").removeClass("checked")
            $this.parents(".jindutiao").find("#TaskTypeNumber").attr("disabled", "disabled")
            $this.parents(".jindutiao").find("#TaskTypeNumber").val("")
        } else {
            $this.parents(".jindutiao").find("#TaskTypeNumber").removeAttr("disabled")
            $this.parents(".jindutiao").find("#TaskTypeAmount").prev().find("span").removeClass("checked")
            $this.parents(".jindutiao").find("#TaskTypeAmount").attr("disabled", "disabled")
            $this.parents(".jindutiao").find("#TaskTypeAmount").val("")
        }
    }
    var NeedInit_change = function () {
        if ($(this).attr("checked")) {
            $(this).parent().addClass("checked")
            $(this).parents(".feijindutiao").find("[name='TabApi']").removeAttr("disabled")
            $(this).parents(".feijindutiao").find("[name='SubtaskTime']").removeAttr("disabled")
        } else {
            $(this).parent().removeClass("checked")
            $(this).parents(".feijindutiao").find("[name='TabApi']").attr("disabled", "disabled")
            $(this).parents(".feijindutiao").find("[name='TabApi']").val("")
            $(this).parents(".feijindutiao").find("[name='SubtaskTime']").attr("disabled", "disabled")
            $(this).parents(".feijindutiao").find("[name='SubtaskTime']").val("")
        }
    }
    var initSubTask = function (subtask, Nowcount) {
        subtask = $(subtask)
        subtask.find(".sysfunction .mc-sysfunction-root").remove();
        let count = Nowcount + 1
        subtask.find("[name='mc-sysfunction-cmstype" + Nowcount + "']").attr("name", "mc-sysfunction-cmstype" + count)
        initRadio(subtask.find("[for='jindutiao_" + Nowcount + "']"), count, TaskType_change)
        initRadio(subtask.find("[for='feijindutiao_" + Nowcount + "']"), count, TaskType_change)
        initRadio(subtask.find("[for='jindutiaojine_" + Nowcount + "']"), count, AmountOrNumber_Change)
        initRadio(subtask.find("[for='jindutiaobishu_" + Nowcount + "']"), count, AmountOrNumber_Change)
        initCheck(subtask.find("[for='NeedInit_" + Nowcount + "']"), count, NeedInit_change)
        subtask.find("input[type!='radio']").val("")
        initSysLink($(subtask.find(".sysfunction")), count)
        initDateTime($(subtask.find("#SubtaskTime")), true)
        //disabledInitData()
        return subtask;
    }

    var DelSubtask = function (then) {
        if ($(".subtask").length == 1) {
            App.showTips('至少有一个子任务');
            return false
        } else {
            $(then).parents(".subtask").remove()
        }
    }

    var valadatepostJson = function (postJson) {

        if (isNullOrEmpty(postJson.Name)) {
            App.showTips('活动名称不能为空');
            return false
        }
        if (isNullOrEmpty(postJson.ActivityBegin) || isNullOrEmpty(postJson.ActivityEnd)) {
            App.showTips('开始结束时间不能为空');
            return false
        }
        //if (isNullOrEmpty(postJson.ActivityBackground)) {
        //    App.showTips('活动背景图不能为空');
        //    return false
        //}
        if (isNullOrEmpty(postJson.ActivityImg)) {
            App.showTips('活动头图不能为空');
            return false
        }
        if (!(postJson.HasCoupon || postJson.HasRewardGame || postJson.HasTuan || postJson.HasPoint)) {
            App.showTips('至少需要配置一个奖励');
            return false
        }

        if (postJson.HasCoupon && postJson.CouponRuleList.length == 0) {
            App.showTips('请选择券');
            return false
        }
        for (var index in postJson.CouponRuleList) {
            if (isNullOrEmpty(postJson.CouponRuleList[index].PutInCount)) {
                App.showTips('请输入投放量');
                return false
            }
            if (postJson.CouponRuleList[index].PutInCount <= 0) {
                App.showTips('投放量必须大于0');
                return false
            }
            if (isNullOrEmpty(postJson.CouponRuleList[index].RewardCount)) {
                App.showTips('请输入券奖励数量');
                return false
            }
            if (postJson.CouponRuleList[index].RewardCount <= 0) {
                App.showTips('券奖励数量必须大于0');
                return false
            }
        }

        if (postJson.HasPoint) {

            if (isNullOrEmpty(postJson.Points)) {
                App.showTips('请输入积分值');
                return false
            }
            if (postJson.Points <= 0) {
                App.showTips('积分值必须大于0');
                return false
            }

        }

        if (postJson.HasRewardGame) {

            if (!postJson.Rewardgame.ID) {
                App.showTips('请输入抽奖id');
                return false
            }
            if (!postJson.Rewardgame.GameUrl) {
                App.showTips('请输入抽奖地址');
                return false
            }
            if (!postJson.Rewardgame.Name) {
                App.showTips('请输入抽奖名称');
                return false
            }
            if (!postJson.Rewardgame.RewardCount) {
                App.showTips('请输入抽奖次数');
                return false
            }
            if (postJson.Rewardgame.RewardCount <= 0) {
                App.showTips('抽奖次数必须大于0');
                return false
            }
        }
        if (postJson.HasTuan) {

            if (!postJson.TuanReward.ID) {
                App.showTips('请输入团购活动id');
                return false
            }
            if (!postJson.TuanReward.RewardCount) {
                App.showTips('请输入团购次数');
                return false
            }
            if (postJson.TuanReward.RewardCount <= 0) {
                App.showTips('团购次数必须大于0');
                return false
            }
            if (!postJson.TuanReward.TuanUrl) {
                App.showTips('请输入团购地址');
                return false
            }
            if (!postJson.TuanReward.Name) {
                App.showTips('请输入团购名称');
                return false
            }
        }
        if (isNullOrEmpty(postJson.ReachNum)) {
            App.showTips('目标任务数不能为空');
            return false
        }
        if (postJson.ReachNum <= 0) {
            App.showTips('目标任务数必须大于0');
            return false
        }
        if (isNullOrEmpty(postJson.AwardQuota)) {
            App.showTips('全局奖励名额不能为空');
            return false
        }
        if (postJson.AwardQuota <= 0) {
            App.showTips('全局奖励名额必须大于0');
            return false
        }
        if (postJson.ReachNum > postJson.SubTasks.length) {
            App.showTips('目标任务数必须小于等于子任务数');
            return false
        }

        for (var index in postJson.SubTasks) {
            console.info(postJson.SubTasks[index])
            if (isNullOrEmpty(postJson.SubTasks[index].Name)) {
                App.showTips('子任务名称不能为空');
                return false
            }
            if (isNullOrEmpty(postJson.SubTasks[index].RuleId)) {
                App.showTips('IMS营销规则ID不能为空');
                return false
            }
            if (isNullOrEmpty(postJson.SubTasks[index].TaskExplain)) {
                App.showTips('子任务说明不能为空');
                return false
            }
            if (postJson.SubTasks[index].TaskType.Type == "2") {
                //非进度
                if (postJson.SubTasks[index].TaskType.NeedInit) {
                    if (isNullOrEmpty(postJson.SubTasks[index].TaskType.TabApi.trim())) {
                        App.showTips('初始化标签不能为空');
                        return false
                    }
                    //if (isNullOrEmpty(postJson.SubTasks[index].TaskType.Begin.trim()) || isNullOrEmpty(postJson.SubTasks[index].TaskType.End.trim())) {
                    //    App.showTips('初始化表时间周期不能为空');
                    //    return false
                    //}
                }
            }
            else {
                //进度条
                if (postJson.SubTasks[index].TaskType.AmountOrNumber == "1" && postJson.SubTasks[index].TaskType.Amount <= 0) {
                    App.showTips('子任务进度条金额必须大于0');
                    return false
                } else if (postJson.SubTasks[index].TaskType.AmountOrNumber == "2" && postJson.SubTasks[index].TaskType.Number <= 0) {
                    App.showTips('子任务进度条笔数必须大于0');
                    return false
                }
            }
        }

        return true

    }


    //新增、编辑
    var postData = function () {
        validate = true
        let postJson = {
            "ID": $("#ID").val(),
            "MallID": $("#MallID").val(),
            "Name": $("#ActivityName").val(),
            "ActivityBegin": isNullOrEmpty($("#ActivityTime").val()) ? "" : $("#ActivityTime").val().split("~")[0],
            "ActivityEnd": isNullOrEmpty($("#ActivityTime").val()) ? "" : $("#ActivityTime").val().split("~")[1],
            "ActivityImg": $("#ActivityImg").val(),
            "ActivityBackground": $("#ActivityBackground").val(),
            "Remark": $("#Remark").val(),
            "DistributionMethod": $("[name='DistributionMethod']:checked").val(),
            "ReachNum": $("#ReachNum").val(),
            "AwardQuota": $("#AwardQuota").val(),
            "CouponRuleList": [],
            "HasCoupon": $("#HasCoupon").attr("checked") ? true : false,
            "Points": $("#Points").val(),
            "HasPoint": $("#HasPoint").attr("checked") ? true : false,
            "Rewardgame": {},
            "HasRewardGame": $("#HasRewardGame").attr("checked") ? true : false,
            "TuanReward": {},
            "HasTuan": $("#HasTuan").attr("checked") ? true : false,
            "SubTasks": [],
        }
        $.each($(".subtask "), function (index, ele) {
            let requestData = sysfunctionValid($(ele).find("#sysfunc_AD"))
            if (requestData) {
                taskindex = $(ele).find(".tasktype").find(".radio:eq(0)").attr("id").split("_")[1]
                postJson.SubTasks.push({
                    "Id": $(ele).find("#subtaskName").data("subtaskid"),
                    "Name": $(ele).find("#subtaskName").val(),
                    "Tlink": {
                        "JumpUrl": $(ele).find('[name="confirmLinkUrl_banner"]').val(),
                        "JumpUrlTitle": $(ele).find('[name="confirmLinkUrl_banner_resDesc"]').val(),
                        "JumpUrlRes": $(ele).find('[name="confirmLinkUrl_banner_sysfuncRes"]').val(),
                        "WeAppAppId": requestData.CmsType == "3" ? requestData.Miniprogram.AppID : "",
                        "WeAppPath": requestData.CmsType == "3" ? requestData.Miniprogram.Path : "",
                        "WeAppExtraData": requestData.CmsType == "3" ? requestData.Miniprogram.ExtraData : "",
                        "LintType": requestData.CmsType
                    },
                    "TaskType": {
                        "Type": $(ele).find("[name='TaskType_" + taskindex + "']:checked").val(),
                        "AmountOrNumber": $(ele).find("[name='AmountOrNumber_" + taskindex + "']:checked").val(),
                        "Amount": $(ele).find("[name='TaskTypeAmount']").val(),
                        "Number": $(ele).find("[name='TaskTypeNumber']").val(),
                        "NeedInit": $(ele).find("[name='NeedInit_" + taskindex + "']").attr("checked") ? true : false,
                        "TabApi": $(ele).find("[name='TabApi']").val(),
                        "Begin": isNullOrEmpty($(ele).find("[name='SubtaskTime']").val()) ? "" : $(ele).find("[name='SubtaskTime']").val().split("~")[0],
                        "End": isNullOrEmpty($(ele).find("[name='SubtaskTime']").val()) ? "" : $(ele).find("[name='SubtaskTime']").val().split("~")[1]
                    },
                    "RuleId": $(ele).find("#RuleId").val(),
                    "TaskExplain": $(ele).find("#TaskExplain").val()
                })
            } else {
                validate = false;
            }
        })
        if (validate == false) {
            return false
        }
        if (postJson.HasCoupon) {
            $.each($(".tabCoupons").find("table tbody tr"), function (index, ele) {
                let putid = $(ele).data("val").PutID ? $(ele).data("val").PutID : 0
                postJson.CouponRuleList.push({
                    "PutID": putid,
                    "RuleID": putid > 0 ? $(ele).data("val").RuleID : $(ele).data("val").ID,
                    "Name": $(ele).data("val").Name,
                    "StoreCount": $(ele).data("val").StoreCount,
                    "StoreOverCount": $(ele).data("val").StoreOverCount,
                    "PutInCount": (putid > 0 ? $(ele).find("td:eq(3)").text() : $(ele).find("td:eq(3) input").val()),
                    "RemainCount": $(ele).data("val").RemainCount,
                    "MallOrShopName": $(ele).data("val").MallOrShopName,
                    "IsPwdForVerify": $(ele).data("val").IsPwdForVerify,
                    "RewardCount": $(ele).find("td:eq(4) input").val(),
                    "YXQ": $(ele).data("val").YXQ,
                    "UpdatePutInCount": $(ele).find("td:eq(2)").data("ucount")
                })
            })
        }
        if (postJson.HasRewardGame) {
            //let lottery = $("#HasRewardGame").data("gameval")
            postJson.Rewardgame.ID = $("#GameID").val()
            postJson.Rewardgame.GameUrl = $("#GameUrl").val()
            postJson.Rewardgame.Name = $("#GameName").val()
            //postJson.Rewardgame.EStartTime = lottery.EStartTime
            //postJson.Rewardgame.EEndTime = lottery.EEndTime
            postJson.Rewardgame.RewardCount = $("#RewardCount").val()
            //postJson.Rewardgame.Status = lottery.Status
        }
        if (postJson.HasTuan) {
            //let tuan = $("#HasTuan").data("gameval")
            postJson.TuanReward.ID = $("#TuanID").val()
            postJson.TuanReward.RewardCount = $("#TuanCount").val()
            postJson.TuanReward.TuanUrl = $("#TuanUrl").val()
            postJson.TuanReward.Name = $("#TuanName").val()
        }
        console.info(postJson)
        if (valadatepostJson(postJson)) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $("#btnSave").attr("disabled", true);
            $.ajax({
                url: "/CustomTask/SaveCustomTask",    //请求的url地址
                dataType: "json",   //返回格式为json
                contentType: "application/json",
                data: JSON.stringify(postJson),    //参数值
                type: "POST",   //请求方式
                success: function (res) {
                    //请求成功时处理
                    if (res.success == true) {
                        UnionNo = res.Item1;
                        $("#btnRedeemgifts").attr("disabled", false);
                        $(".snapBtn2").attr("disabled", true);
                        $(".snapBtn2").css("background-color", "#c8c8c8")
                        App.unblockUI(pageContent);
                        App.showTips('处理成功!', 700, function () {
                            location.href = "/CustomTask/index?mallid=" + Menu.mallID;
                        });

                    } else {
                        App.unblockUI(pageContent);
                        App.showTips(res.err);
                        $("#btnSave").attr("disabled", false);
                    }
                },
                error: function (res) {
                    //请求出错处理
                    $("#btnSave").attr("disabled", false);
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }



    var handleEdit = function () {
        ////模态框初始化 //form 表单不能嵌套form表单
        initDateTime("#ActivityTime")

        $("#HasCoupon").change(function () {
            if ($(this).attr("checked")) {
                $(".tabCoupons").show()
            } else {
                $(".tabCoupons").hide()
                $(".tabCoupons").find("table tbody").remove("tr");
            }
        });
        $("#addCoupon").click(function () {
            if ($("#HasCoupon").attr("checked")) {
                SelectCoupon()
            }
        });
        $("#HasPoint").change(function () {
            if ($(this).attr("checked")) {
                $("#Points").removeAttr("disabled")
            } else {
                $("#Points").val("");
                $("#Points").attr("disabled", "disabled")
            }
        })
        $("#HasRewardGame").change(function () {
            if ($(this).attr("checked")) {
                $("#HasRewardGame").parents("tr").find("td:eq(1) input").removeAttr("disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(2) input").removeAttr("disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(3) input").removeAttr("disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(4) input").removeAttr("disabled")
                //SelectGame()
            } else {
                $("#HasRewardGame").data("gameval", null)
                $("#HasRewardGame").parents("tr").find("td:eq(1) input").attr("disabled", "disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(1) input").val("")
                $("#HasRewardGame").parents("tr").find("td:eq(2) input").attr("disabled", "disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(2) input").val("")
                $("#HasRewardGame").parents("tr").find("td:eq(3) input").attr("disabled", "disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(3) input").val("")
                $("#HasRewardGame").parents("tr").find("td:eq(4) input").attr("disabled", "disabled")
                $("#HasRewardGame").parents("tr").find("td:eq(4) input").val("")
            }
        });
        $("#HasTuan").change(function () {
            if ($(this).attr("checked")) {
                $("#HasTuan").parents("tr").find("td:eq(1) input").removeAttr("disabled")
                $("#HasTuan").parents("tr").find("td:eq(2) input").removeAttr("disabled")
                $("#HasTuan").parents("tr").find("td:eq(3) input").removeAttr("disabled")
                $("#HasTuan").parents("tr").find("td:eq(4) input").removeAttr("disabled")
                //doSelectTuan()
            } else {
                $("#HasTuan").data("gameval", null)
                $("#HasTuan").parents("tr").find("td:eq(1) input").attr("disabled", "disabled")
                $("#HasTuan").parents("tr").find("td:eq(1) input").val("")
                $("#HasTuan").parents("tr").find("td:eq(2) input").attr("disabled", "disabled")
                $("#HasTuan").parents("tr").find("td:eq(2) input").val("")
                $("#HasTuan").parents("tr").find("td:eq(3) input").attr("disabled", "disabled")
                $("#HasTuan").parents("tr").find("td:eq(3) input").val("")
                $("#HasTuan").parents("tr").find("td:eq(4) input").attr("disabled", "disabled")
                $("#HasTuan").parents("tr").find("td:eq(4) input").val("")
            }
        })

        //App.uploadifive("imgActivityBackgroundUploadify", "上传", 56, 25, "divActivityBackgroundUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传4MB 以内的图片");
        //                return false;
        //            }
        //            if (fileType != "png" && fileType != "jpg") //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG/JPG格式的图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                $("#imgActivityBackgroundPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 85, 1));
        //                $("#ActivityBackground").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});


        App.uploadifive("imgActivityUploadify", "上传", 56, 25, "divActivityUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    if (fileType != "png" && fileType != "jpg") //png、jpg、jpeg
                    {
                        window.alert("请选择PNG/JPG格式的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 686 || ph != 320) {
                            App.showTips("请上传686*320的图片"); return false;
                        }
                        $("#imgActivityPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 85, 1));
                        $("#ActivityImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        let index = 0
        while (true) {
            if ($("[name='TaskType_" + index + "']").length > 0) {
                initDateTime($("[name='TaskType_" + index + "']").parents(".tasktype").find("#SubtaskTime"), true)

                $("[name='TaskType_" + index + "']").change(TaskType_change);
                var $sysfunc = $("[name='TaskType_" + index + "']").parents(".tasktype").prev().find("#sysfunc_AD")
                initSysLink($sysfunc, index)
                //$sysfunc.emptyCommonSysfunction();
                let JumpUrlRes = $sysfunc.next().next().val()
                if (JumpUrlRes) {
                    $sysfunc.setCommonSysfunction(0, JSON.parse(JumpUrlRes));
                }
                $sysfunc.find("[name='mc-sysfunction-cmstype0']").attr("name", "'mc-sysfunction-cmstype" + (index + 1))
            } else {
                break;
            }
            index += 1;
        }
        index = 0
        while (true) {
            if ($("[name='AmountOrNumber_" + index + "']").length > 0) {
                $("[name='AmountOrNumber_" + index + "']").change(AmountOrNumber_Change);
            } else {
                break;
            }
            index += 1;
        }
        index = 0
        while (true) {
            if ($("[name='NeedInit_" + index + "']").length > 0) {
                $("[name='NeedInit_" + index + "']").change(NeedInit_change);
            } else {
                break;
            }
            index += 1;
        }

        $("#AddSubtask").click(function () {
            var subtask = $(".subtask:last").clone();
            subtask = initSubTask(subtask, $(".subtask").length - 1)
            $(".subtaskcontainer").append(subtask)
        });
        $(".btnAdd").click(function () {
            postData()
        })
        $(".btngoback").click(function () {
            location.href = "/CustomTask/index?mallid=" + Menu.mallID;
        });
    }
    var DelActivityPicture = function () {
        $("#imgActivityPicture").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#ActivityImg").val("");
    }
    var DelBackgroundPicture = function () {
        $("#imgActivityBackgroundPicture").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#ActivityBackground").val("");

    }


    var SelectCoupon = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#divShowCardVoucher").data("type", "0")
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }
        if (parseInt(count) != 0) {
            // 剩余量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量必须大于0!</span>');
                return;
            }
            var remainCount = $(updateCountRow).closest("tr").data("val").RemainCount;
            newpuCount = newpuCount + parseInt(count);
            if (remainCount + newpuCount > $(updateCountRow).closest("tr").find("td:eq(1)").text()) {
                $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
                $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">投放量大于可用量!</span>');
                return;
            }
            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(2)").data("val", parseInt(remainCount + newpuCount));
            $(updateCountRow).find("span").text(parseInt(remainCount + newpuCount));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }
    var doAddContent = function () {
        if ($("#divShowCardVoucher").data("type") == "0") {
            var selectedCoupon = confirmOn();
            let canadd = true
            $.each($(".tabCoupons tbody tr"), function (index, ele) {
                if ($(ele).data("val").ID == selectedCoupon.ID) {
                    App.showTips("不能添加重复券");
                    canadd = false
                    return
                }
            })
            if (canadd) {
                selectedCoupon.PutID = 0;
                let html = "";
                html += "<tr data-val='" + JSON.stringify(selectedCoupon) + "'>"
                html += `<td>${selectedCoupon.ID}</td>`
                html += `<td>${selectedCoupon.Name}</td>`
                html += `<td>${selectedCoupon.StoreOverCount}</td>`
                html += `<td><input type='text' class='form-control input-inline input-small' style='width: 60px !important' onkeyup='Edit.CouponCountCheck(this)'></td>`
                html += "<td><input type='text' class='form-control input-inline input-small' style='width:60px !important' onkeyup='Edit.CouponSingleCheck(this)'></td>"
                html += "<td><a href='javascript:void(0);' onclick='Edit.delCouponRow(this)'>删除</a></td>"
                html += "</tr>"
                $(".tabCoupons tbody").append(html)
            }
        } else {
            doGame()
        }

        $('#divShowReward').modal('hide');

    }
    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("投放量需为正整数!");
            //$(target).closest("tr").find("td:eq(5)").text("");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(2)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            return;
        }
        var tddataval = $(target).parents("tr:eq(0)").data("val")
        tddataval.RemainCount = cval
        $(target).parents("tr:eq(0)").data("val", tddataval)
    }
    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("券奖励数量需为正整数!");
            return;
        }

        var canUse = -1;
        if ($(target).parents("tr:first").data("val").PutID) {
            canUse = parseInt($(target).closest("tr").find("td:eq(3)").text());
        }
        else {
            canUse = parseInt($(target).closest("tr").find("td:eq(3) input").val());
        }
        if (!(canUse > 0)) {
            $(target).val("");
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("券奖励数量不可大于投放量!");
            $(target).val(canUse);
            return;
        }
        var tddataval = $(target).parents("tr:eq(0)").data("val")
        tddataval.RewardCount = cval
        $(target).parents("tr:eq(0)").data("val", tddataval)

    }
    var delCouponRow = function (target) {
        $(target).parents("tr:eq(0)").remove()
    }
    var SelectGame = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_LotteryMp + "LotteryTemp/selLottery/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#divShowCardVoucher").data("type", "1")
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var doGame = function () {
        var lottery = lotteryConfirmOn();
        lottery.EStartTime = lottery.DisplayTimeBegin;
        lottery.EEndTime = lottery.DisplayTimeEnd;
        $("#HasRewardGame").data("gameval", lottery)
        $("#HasRewardGame").parents("tr").find("td:eq(2)").text(lottery.ID)
        $("#HasRewardGame").parents("tr").find("td:eq(3)").text(lottery.Name)
        $("#HasRewardGame").parents("tr").find("td:eq(4)").text(lottery.ID)
        $('#divShowGame').modal('hide');
    }


    var doSelectTuan = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteDomain_Tuan_MP + "TuanPop/PopList?mallId=" + Menu.mallID,
            success: function (res) {
                $("#divShowTuanList").html(res);
                $("#divShowTuan").modal("show")
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var doAddTuanContent = function () {
        var selectedTuan = confirmTuanOn();
        selectedTuan.Name = selectedTuan.TuanName
        $("#HasTuan").data("gameval", selectedTuan)
        $("#HasTuan").parents("tr").find("td:eq(2)").text(selectedTuan.ID)
        $("#HasTuan").parents("tr").find("td:eq(3)").text(selectedTuan.Name)
        $("#HasTuan").parents("tr").find("td:eq(4)").text(selectedTuan.ID)
        $("#divShowTuan").modal('hide')
    }

    return {
        init: function () {
            handleEdit();
        },
        doAddContent: doAddContent,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        doAddTuanContent: doAddTuanContent,
        delCouponRow: delCouponRow,
        DelBackgroundPicture: DelBackgroundPicture,
        DelActivityPicture: DelActivityPicture,
        DelSubtask: DelSubtask
    };
}();