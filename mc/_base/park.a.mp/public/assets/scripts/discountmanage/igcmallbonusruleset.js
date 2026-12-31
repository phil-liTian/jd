var Edit = function () {

    /**
  * 开-关按钮操作
  * @param 对象ID obj
  * @param 打开还是关闭 flag
  */
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };
    /**
     * 添加行
     * */
    var plusRow = function () {
        $("#spTipsContent").html("确认添加积分优惠配置？");
        $("#divSureTips").modal('show');
        $("#btnSure").unbind().bind('click', function () {
            var hasLength = $("#divBonusList").find(".secondRow").length;
            if (hasLength > 20) {
                App.showTips('积分优惠配置过多【超过20行】!');
                return;
            }
            var temp = doT.template($("#tempBonusRule").html());            
            var dataInter = {
                "index": hasLength + 1,
                "useBonus": "",
                "reductionHour":""
            }
            $("#divBonusList").append(temp(dataInter));

            $("#divSureTips").modal('hide');
        });
    }
    /**
     * 删除行
     * @param 行数据 obj
     */
    var delRow = function (elem) {
        $("#spTipsContent").html("确认删除当前行？");
        $("#divSureTips").modal('show');
        $("#btnSure").unbind().bind('click', function () {
            $(elem).parents(".secondRow").remove();
            repeatList();
            $("#divSureTips").modal('hide');
        });
    }
    /**
     * 重新排列规则数据
     * */
    var repeatList = function () {
        // 获取数据
        var bonusData = [];
        var rowData = $("#divBonusList").find(".secondRow");
        if (rowData.length > 0) {            
            rowData.each(function(index,item) {
                bonusData.push({
                    index: index+1,
                    useBonus: $(item).find('input[name="UseBonus"]').val(),
                    reductionHour: $(item).find('input[name="ReductionHour"]').val(),
                });
            });
            if (bonusData.length > 0) {
                var temp = doT.template($("#tempBonusRule").html());
                $("#divBonusList").html("");
                bonusData.forEach(function (item) {
                    $("#divBonusList").append(temp(item));
                })
            }
        }       
    };

    /**
     * 数据是否都已填写
     * */
    var isDeclarePass = function () {
        var rowData = $("#divBonusList").find(".secondRow");
        if (rowData.length < 1) {
            App.showTips('积分优惠配置未填写!');
            return false;
        }
        rowData.each(function (index, item) {
            if ($(item).find('input[name="UseBonus"]').val() == "") {
                App.showTips('积分优惠配置第'+(index+1) +'行使用积分数未填写!');
                return false;
            }
            if ($(item).find('input[name="ReductionHour"]').val() == "") {
                App.showTips('积分优惠配置第' + (index + 1) + '行减免小时未填写!');
                return false;
            }
        });
        return true;
    }
    /**
     * 获取项目积分优惠配置
     * */
    var getBonusRuleData = function () {
        var bonusRuleList = [];
        var rowData = $("#divBonusList").find(".secondRow");
        rowData.each(function (index, item) {
            bonusRuleList.push({
                UseBonus: $(item).find('input[name="UseBonus"]').val(),
                ReductionHour: $(item).find('input[name="ReductionHour"]').val()
            });
        });
        return bonusRuleList;
    }

    /**
     * 保存数据
     * */
    var saveData = function () {
        if (!isDeclarePass()) {
            return;
        }
        var pageContent = $('.form');
        var postData = {
            RuleID: $("#hidruleID").val(),
            mallID: $("#hidmallID").val(),
            parkID: $("#hidparkID").val(),
            IsIntellegent: $("#IsIntellegent").is(":checked"),
            MallBonusRules: getBonusRuleData()
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/IGCMallBonusRuleSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        loadData();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    };

    /**
     * 加载数据
     * */
    var loadData = function () {
        var pageContent = $('.form');
        var postData = {
            mallID: Tools.GetParam("mallID"),
            parkID: Tools.GetParam("parkID")
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/LoadMallBonusRule"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m !== 1) {
                    App.showTips(res.e);
                    return;
                }
                $("#hidruleID").val(res.d.ID);
                doToggle("IsIntellegent", false);
                if (res.d.ID > 0) {                   
                    doToggle("IsIntellegent", res.d.IsIntellegent);
                    if (res.d.BonusRuleList != null && res.d.BonusRuleList.length > 0) {
                        var temp = doT.template($("#tempBonusRule").html());
                        $("#divBonusList").html("");
                        res.d.BonusRuleList.forEach(function (item,index ) {
                            var dataInter = {
                                "index": index + 1,
                                "useBonus": item.UseBonus,
                                "reductionHour": item.ReductionHour,
                            }
                            $("#divBonusList").append(temp(dataInter));
                        });
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('获取数据失败，请重试!');
            }
        });
    }

    /**
     * 初始化页面
     * */
    var handleEdit = function () {
        // 增加积分优惠规则
        $("#btnPlusRow").click(function () {
            plusRow();
        });
        // 点击保存
        $("#btnYes").click(function () {
            $("#spTipsContent").html("确认保存当前配置？");
            $("#btnSure").attr("disabled", false);
            $("#divSureTips").modal('show');
            $("#btnSure").unbind().bind('click', function () {
                $("#btnSure").attr("disabled", true);
                $("#divSureTips").modal('hide');
                saveData();
            });
        });
        // 放弃-- 重新加载
        $("#btnCancel").click(function () {
            loadData();
        });
        // 首次进入加载数据
        loadData();
    };

    return {
        init: function () {
            handleEdit();
        },
        delRow: delRow,
        plusRow: plusRow
    }
}();