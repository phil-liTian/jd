
//最终返回的商场ID（适用商场控件）
var seller_mallIdList = [];

var BL = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //编号
    RuleNo: "",
    //临时记录ruleid，方便后面的查询快速查询【商场券模板ID】
    selectRuleID: 0,
    //临时记录ruleid，方便后面的查询快速查询【集团券模板ID】
    selectGroupRuleID: 0,
    //接受分配商场上次选择的商场ID集合
    distributemall_last_seller_mallIdList: [],
    //初始化
    init: function () {
        //支持某个券模板跳转过来
        var ruleID = Tools.GetParam("ruleid");
        if (ruleID > 0) {
            BL.selectGroupRuleID = ruleID;
        }

        BL.PageSelect(1);

        //适用商场控件 确定按钮 点击事件
        $(document).delegate("#btnConfirmSeller", "click", function () {
            BL.btnConfirmSellerClick();
        });

        //接受分配商场查询条件 点击弹出选择商场控件 事件
        $(document).delegate("#div_mallNameList", "click", function () {
            seller_mallIdList = BL.distributemall_last_seller_mallIdList;

            BL.btnConfirmSellerClick = function () {
                //保存本次选择
                BL.distributemall_last_seller_mallIdList = seller_mallIdList;
                //将选择商场的名称展示在文本框中
                $("#mallNameShow").val(getMallShowName("；"));
            }

            BL.initSelMallList();
        });

    },

    //分页
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {
            GroupID: Tools.GetParam("mgroupID"),
            DistributeMallIDList: BL.distributemall_last_seller_mallIdList,
            RuleID: BL.selectRuleID,
            GroupRuleID: BL.selectGroupRuleID
        };
        postData.pageIndex = pageIndex;
        postData.pageSize = BL.PageSize;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupBelong/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#list").html(res);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    //显示修改库存的DIV  商场ID、商场券模板ID、对应集团券模板ID，商场券模板名称、集团券模板编号、集团券模板总库存、集团券模板可用库存
    //商场券模板库存、商场券模板可用库存
    ShowUpdateStoreCountDiv: function (mallID, mallRuleID, groupRuleID, mallRuleName, groupRuleNo, groupStoreCount, groupStoreOverCount
        , storeCount, storeOverCount) {
        $("#txt_UpdateStoreCount").val("");
        $("#txt_LessenStoreCount").val("");

        $("#td_GroupRuleNo").html(groupRuleNo);
        $("#td_RuleName").html(mallRuleName);
        $("#td_GroupStoreCount").html(groupStoreCount);
        $("#td_GroupStoreOverGount").html(groupStoreOverCount);
        $("#td_StoreCount").html(storeCount);
        $("#td_StoreOverGount").html(storeOverCount);

        $("#btn_USC").unbind().click(function () {
            BL.UpdateStoreCount(mallID, mallRuleID, groupRuleID);
        });
        $("#div_UpdateStoreCount").modal('show');
    },
    //更新库存
    UpdateStoreCount: function (mallID, mallRuleID, groupRuleID) {
        if ($("#txt_UpdateStoreCount").val().getBytesLength() == 0) {
            if ($("#inlineRadio3").is(":checked")) {
                ShowErrMess('请输入需要增加的库存数量', true);
                return true;
            }
            else {
                ShowErrMess('请输入需要减少的库存数量', true);
                return true;
            }
        }
        if (!Tools.isPositiveNum($("#txt_UpdateStoreCount").val())) {
            ShowErrMess('库存的数量必须为正整数', true);
            return true;
        }
        if ($("#inlineRadio3").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > 1000000) {
                ShowErrMess('单次增加库存数量不能超过100万！', true);
                return true;
            }
            if ((Number($("#txt_UpdateStoreCount").val()) > Number($("#td_GroupStoreCount").html()))) {
                ShowErrMess('对应集团券可用库存不足，无法分配！', true);
                return true;
            }
        }
        if ($("#inlineRadio4").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > Number($("#td_StoreOverGount").html())) {
                ShowErrMess('商场剩余可用库存不足', true);
                return true;
            }
        }
        $("#btn_USC").attr("disabled", true).text("数据提交中...");
        var postData = {
            GroupID: Tools.GetParam("mgroupID"),
            MallID: mallID,
            GroupRuleID: groupRuleID,
            MallRuleID: mallRuleID
        };
        if ($("#inlineRadio3").is(":checked")) {
            postData.StoreCount = $("#txt_UpdateStoreCount").val().trim();
        }
        else {
            postData.StoreCount = '-' + $("#txt_UpdateStoreCount").val().trim();
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupBelong/OperatingBelongStore",
            success: function (res) {
                if (res.Code == 1) {
                    BL.PageSelect(BL.PageIndex);
                    $("#div_UpdateStoreCount").modal('hide');
                }
                ShowErrMess(res.Message, true);
                $("#btn_USC").removeAttr("disabled", true).text("确定");
            },
            error: function (a, b, c) {
                ShowErrMess("操作失败", true);
                $("#btn_USC").removeAttr("disabled", true).text("确定");
            }
        });
    },

    btnConfirmSellerClick: function () { },

    //初始化适用商场控件数据
    initSelMallList: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/MallShow?mgroupID=" + $("#GroupID").val(),
            success: function (res) {
                $("#seller_Mall_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Mall_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },

    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: Tools.GetParam("mgroupID"),
                    blevelType: 1
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.ruleno == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.ruleno;
                }
                var markup = repo.ruleno + "[" + repo.name + "]";
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNo").val(repo.ruleno);
                BL.selectGroupRuleID = repo.id;
                if (repo.id != "-1") {
                    $("#s2id_txt_Name").find(".select2-chosen").text(repo.name);
                    $("#txt_Name").val(repo.name);
                } else {
                    $("#s2id_txt_Name").find(".select2-chosen").text("");
                    $("#txt_Name").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化商场券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: Tools.GetParam("mgroupID"),
                    blevelType: 3
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.ruleno == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.ruleno;
                }
                var markup = repo.ruleno + "[" + repo.name + "]";
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                BL.selectRuleID = repo.id;
                if (repo.id != "-1") {
                    $("#s2id_txt_Name").find(".select2-chosen").text(repo.name);
                    $("#txt_Name").val(repo.name);
                } else {
                    $("#s2id_txt_Name").find(".select2-chosen").text("");
                    $("#txt_Name").val("");
                }
                return repo.ruleno;
            }
        });

        //初始化券名称
        autoComplete.initAutoComplete({
            input: $("#txt_Name"),
            url: "/Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: Tools.GetParam("mgroupID"),
                    blevelType: 1
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.name == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.name;
                }
                var markup = repo.name + "[" + repo.ruleno + "]";
                return markup;
            },
            formatSelection: function (repo) {
                return autoComplete.ruleNameFormatSelection(repo, BL);
            }
        });
    },
};