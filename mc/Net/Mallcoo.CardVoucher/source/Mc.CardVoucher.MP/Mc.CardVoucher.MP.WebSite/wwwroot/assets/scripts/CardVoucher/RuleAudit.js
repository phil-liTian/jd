(function () {
    //初始化
    var init = function () {
        //绑定 审核按钮 点击事件（激活/停用）
        $(document).delegate("#btn_Active", "click", audit);

        //绑定 驳回按钮 点击事件
        $(document).delegate("#btn_ActiveCancel", "click", audit);

        //绑定 审核结果弹窗 确定按钮点击事件
        $(document).delegate("#btn_ActiveConfirm", "click", activeStop);

        //绑定商户券基础配置 按钮点击事件
        $(document).delegate("#btn_ConfigAudit", "click", configShopAudit);
    }

    //获取要审核的券模板明细
    var getRuleAuditInfo = function (id, shopID, activeStatus) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {
            MallID: Tools.GetParam("mallID"),
            RuleID: id
        };

        $.ajax({
            type: "Post",
            data: postData,
            url: "/Api/AuditRule/GetAuditRuleInfo",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res.code == 1) {
                    showRuleAuditInfo(id, shopID, res.data, activeStatus);
                } else {
                    ShowError(res.msg);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //展示券模板信息
    var showRuleAuditInfo = function (id, shopID, data, activeStatus) {
        //信息展示
        $("#div_RuleInfoHtml").html(CVL.RuleInfoTemp(data));

        $("#shopID_hidden").val(shopID);
        $("#ruleID_hidden").val(id);

        //弹窗按钮
        if (activeStatus == 1) {
            $("#btn_Active").html("激活");
            $("#btn_ActiveCancel").show();

            $("#btn_Active").data("resultstatus", 2);
        }
        else if (activeStatus == 2) {
            $("#btn_Active").html("停用");
            $("#btn_ActiveCancel").hide();

            $("#btn_Active").data("resultstatus", 3);
        }
        else if (activeStatus == 3) {
            $("#btn_Active").html("激活");
            $("#btn_ActiveCancel").hide();

            $("#btn_Active").data("resultstatus", 2);
        }

        $('#div_RuleInfoModel').modal('show');
    }

    //审核结果确认弹窗上的 激活/停用 按钮
    var activeStop = function () {
        var postData = getActivePostData(this);
        postData.Opinion = $("#txtarea_Opinion").val();

        if (postData.Opinion.getBytesLength() > 200) {
            ShowError("审核意见最多只能输入100个汉字");
            return false;
        }

        auditPost(postData);
    }

    //审核事件
    var audit = function () {
        var postData = getActivePostData(this);
        if (postData.ResultStatus == 4 || postData.ResultStatus == 3) {
            //驳回/停用 时，打开审核结果确认弹窗
            openRuleAuditResult(postData.ResultStatus);
        }
        //否则直接操作
        else {
            auditPost(postData);
        }
    }

    //审核提交数据
    var auditPost = function (postData) {
        var pageContent = $('#div_RuleInfoModel');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "Post",
            data: postData,
            url: "/Api/AuditRule/Audit",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res.code == 1) {
                    $("#div_RuleActiveModel").modal("hide");
                    $("#div_RuleInfoModel").modal("hide");
                    ShowError("操作成功");

                    CVL.PageSelect(CVL.PageIndex);
                } else {
                    ShowError(res.msg);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //获取 审核操作的请求Data
    var getActivePostData = function (_that) {
        return {
            MallID: Tools.GetParam("mallID"),
            ShopID: $("#shopID_hidden").val(),
            RuleID: $("#ruleID_hidden").val(),
            ResultStatus: $(_that).data("resultstatus")
        };
    }

    //打开审核结果确认弹窗
    var openRuleAuditResult = function (resultStatus) {
        $("#btn_ActiveConfirm").data("resultstatus", resultStatus);
        if (resultStatus == 4) {
            $("#lbl_ResultDesc").text("驳回");
        }
        else if (resultStatus == 3) {
            $("#lbl_ResultDesc").text("停用");
        }

        $('#div_RuleActiveModel').modal('show');
    }

    //商户券基础配置
    var configShopAudit = function () {
        window.open(Menu.siteUrl + "Config/ShopConfig" + location.search);
    }

    //可用时段描述比对（返回值：true：一致，false：不一致）（isAdjust：是否做过更正，ruleBefore：更正前，ruleAfter：更正后）
    var kysdDescDiff = function (isAdjust, ruleBefore, ruleAfter) {
        if (!isAdjust || ruleBefore == null) {
            return true;
        }

        //星期不一致
        if (ruleBefore.WeekDesc != ruleAfter.WeekDesc) {
            return false;
        }

        //时段不一致
        if (ruleBefore.DPTDescList == null && ruleAfter.DPTDescList != null) {
            return false;
        }
        if (ruleBefore.DPTDescList != null && ruleAfter.DPTDescList == null) {
            return false;
        }
        if (ruleBefore.DPTDescList != null && ruleAfter.DPTDescList != null) {
            return ruleBefore.DPTDescList.toString() == ruleAfter.DPTDescList.toString();
        }

        return true;
    }

    //获取券状态的展示样式
    var getActiveDescClass = function (activeStatus) {
        if (activeStatus == 1) {
            return "status-draf";
        }
        else if (activeStatus == 2) {
            return "status-success";
        }
        else if (activeStatus == 3) {
            return "status-stop";
        }
        else if (activeStatus == 4) {
            return "status-reject";
        }

        return "";
    }

    //获取券审核按钮的文本
    var getActiveBtnHtml = function (activeStatus) {
        //券状态操作按钮名称展示
        var activeBtnHtml = "";
        if (activeStatus == 1) {
            activeBtnHtml = "审核";
        }
        else if (activeStatus == 2) {
            activeBtnHtml = "停用";
        }
        else if (activeStatus == 3) {
            activeBtnHtml = "激活";
        }

        return activeBtnHtml;
    }

    //获取新值的特殊class
    var getNewValClass = function (change) {
        if (change) {
            return "color-red";
        }
        return "";
    }


    function ruleAudit() {
        this.init = init;
        this.getRuleAuditInfo = getRuleAuditInfo;
        this.kysdDescDiff = kysdDescDiff;
        this.getActiveDescClass = getActiveDescClass;
        this.getActiveBtnHtml = getActiveBtnHtml;
        this.getNewValClass = getNewValClass;
    }

    window.ruleAudit = new ruleAudit;
})()