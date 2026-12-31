//最终返回的商家ID（核销商户控件）
var seller_shopIdList = [];
//最终返回的核销商户对象（核销商户控件）
var seller_mallShopList = [];
//最终返回的项目ID（适用项目控件）
var seller_mallIdList = [];


//券投放控件js
var rulePutList = {
    //显示适用项目
    showJoinMall: function (e) {
        seller_mallIdList = [];
        var desc = $(e).data("desc");
        desc = desc + ""; //如果只有一个ID，防止自动变更int类型
        seller_mallIdList = desc.split(",");
        rulePutList.initSelMallList();
    },
    //显示适用商户
    showJoinShop: function (e) {
        seller_mallShopList = [];
        //适用项目
        var joinMallList = $(e).data("joinmalljson");
        //核销商户
        var joinShopList = $(e).data("joinshopjson");

        seller_mallShopList = shopShow.getChoseResult(joinMallList, joinShopList);
        rulePutList.initSelShopList();
    },

    //初始化项目选择控件
    initSelMallList: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        window.dialogMallShow.init();
        App.unblockUI(pageContent);

        $("#btnConfirmSeller").hide();
        $('#seller_Mall_Modal_c').modal('show');

        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/Module/MallShow?mgroupID=" + $("#c_groupID").val(),
        //     success: function (res) {
        //         $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        //         window.dialogMallShow.init();
        //         App.unblockUI(pageContent);

        //         $("#btnConfirmSeller").hide();
        //         $('#seller_Mall_Modal_c').modal('show');
        //     },
        //     error: function (res) {
        //         App.showTips('加载数据失败!');
        //         App.unblockUI(pageContent);
        //     }
        // });
    },
    //初始化商户控件数据
    initSelShopList: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $("#seller_Shop_Content_c").html($('#shopShowTemplate').html());
        window.dialogShopShow.init();
        App.unblockUI(pageContent);

        $("#btnShopConfirmSeller").hide();
        $('#seller_Shop_Modal_c').modal('show');
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/Module/ShopShow",
        //     success: function (res) {
             
        //     },
        //     error: function (res) {
        //         App.showTips('加载数据失败!');
        //         App.unblockUI(pageContent);
        //     }
        // });
    },

    //清除自动补全的输入
    clearAutoComplete: function () {
        $("#s2id_txt_Name").find(".select2-chosen").text("");
        $("#txt_Name").val("");

        $("#s2id_txt_RuleNo").find(".select2-chosen").text("");
        $("#txt_RuleNo").val("");

        $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text("");
        $("#txt_GroupRuleNo").val("");
    },

    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: c_couponMP_SiteDomain + "Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#c_groupID").val(),
                    platformType: $("#c_platformType").val(),
                    isOnlyValidData: true,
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

        //初始化项目券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: c_couponMP_SiteDomain + "Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: $("#c_mallID").val(),
                    platformType: $("#c_platformType").val(),
                    isOnlyValidData: true,
                    blevelType: 4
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
            url: c_couponMP_SiteDomain + "Service/AutoCompleteSuggestForCVR",
            data: function (params) {
                var autoParams = {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    platformType: $("#c_platformType").val(),
                    isOnlyValidData: true
                };
                if (c_isGroup) { //集团层
                    autoParams.groupID = $("#c_groupID").val();
                    autoParams.mallID = 0;
                    autoParams.blevelType = 1;
                }
                else { //项目层
                    autoParams.groupID = 0;
                    autoParams.mallID = $("#c_mallID").val();
                    autoParams.blevelType = 4;
                }
                return autoParams;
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
                return autoComplete.ruleNameFormatSelection(repo, rulePutList);
            }
        });
    },
}