
//最终返回的项目ID（适用项目控件）
var seller_mallIdList = [];

var CVP = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //数据
    PageData: [],
    //导入ID
    ImportID: 0,
    //ErrList导出错误数据
    ErrList: {},
    //券渠道自己的券模板ID
    platformRuleID: 0,
    //券中心的券模板ID
    selectRuleID: 0,
    //集团券模板ID
    selectGroupRuleID: 0,
    //券渠道类型
    SelectPlatformType: 1,
    //券投放项目上次选择的项目ID集合
    picmmall_last_seller_mallIdList: [],
    //页面加载完成之后，进行页面的一些初始化
    init: function () {
        //支持某个券模板跳转过来
        var ruleID = Tools.GetParam("ruleid");
        if (ruleID > 0) {
            CVP.platformRuleID = ruleID;
        }
        var platformType = Tools.GetParam("platformType");
        if (platformType > 0) {
            CVP.SelectPlatformType = platformType;
        }

        CVP.PageSelect(1);

        //为当前页面初始化自动补全事件
        CVP.initAutoCompleteForPage();

        //适用项目控件 确定按钮 点击事件
        $(document).delegate("#btnConfirmSeller", "click", function () {
            CVP.btnConfirmSellerClick();
        });

        //券投放项目查询条件 点击弹出选择项目控件 事件
        $(document).delegate("#div_putMallList", "click", function () {
            seller_mallIdList = CVP.picmmall_last_seller_mallIdList;

            CVP.btnConfirmSellerClick = function () {
                //保存本次选择
                CVP.picmmall_last_seller_mallIdList = seller_mallIdList;
                //将选择项目的名称展示在文本框中
                $("#putMallNameShow").val(getMallShowName("；"));
            }

            CVP.initSelMallList();
        });
    },
    //分页
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = CVP.getSearchWhere();
        postData.pageIndex = pageIndex;
        postData.pageSize = CVP.PageSize;

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/coupon/GroupPICM/CardVoucherPutInPage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    $("#tbody_Data").html(new EJS({ element: "CVPTemplate" }).render(res));

                    //加载分页
                    $("#div_Page").html(res.Page);

                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    //数据导出
    DataExport: function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = CVP.getSearchWhere();

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/coupon/GroupPICM/CardVoucherPutInChannelExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg").html(res.mess);
                    $('#divConfirm').modal('show');
                } else {
                    $("#divMsg").html(res.mess);
                    $('#divConfirm').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //获取搜索条件
    getSearchWhere: function () {
        var postData = {};
        postData = {};
        postData.mgroupID = postData.GroupID = Tools.GetParam("mgroupID");
        postData.MallID = 0;
        postData.RuleID = CVP.platformRuleID;
        postData.PlatformType = CVP.SelectPlatformType;
        postData.CCRuleID = CVP.selectRuleID;
        postData.GroupRuleID = CVP.selectGroupRuleID;
        //postData.RuleNo = $("#txt_RuleNo").val().trim();
        postData.Type = $("#sel_Type").val();
        //postData.Name = $("#txt_Name").val();
        postData.PutInChannelID = $("#sel_PutInChannel").val();
        postData.ThirdPartyName = $("#txt_ThirdPartyName").val();
        postData.MPLevelType = $("#MPLevelType").val();
        postData.PutInLevelType = $("#PutInLevelType").val();
        postData.PICMMallIDList = CVP.picmmall_last_seller_mallIdList;
        //postData.BlevelType = 1;

        return postData;
    },

    btnConfirmSellerClick: function () { },

    //初始化适用项目控件数据
    initSelMallList: function () {
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        window.dialogMallShow.init();
        App.unblockUI(pageContent);

        $('#seller_Mall_Modal').modal('show');
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: "/Module/MallShow?mgroupID=" + $("#GroupID").val(),
        //     success: function (res) {
        //         $("#seller_Mall_Content").html($('#mallShowTemplate').html());
        //         window.dialogMallShow.init();
        //         App.unblockUI(pageContent);

        //         $('#seller_Mall_Modal').modal('show');
        //     },
        //     error: function (res) {
        //         console.log('11111')
        //         App.showTips('加载数据失败!');
        //         App.unblockUI(pageContent);
        //     }
        // });
    },

    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#GroupID").val(),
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
                var markup = repo.ruleno + "[" + repo.name + "]";;
                return markup;
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNO").val(repo.ruleno);
                CVP.selectGroupRuleID = repo.name == "" ? 0 : repo.id;
                $("#s2id_txt_Name").find(".select2-chosen").text(repo.name);
                $("#txt_Name").val(repo.name);
                return repo.ruleno;
            }
        });

        //初始化项目券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#GroupID").val(),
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
                CVP.selectRuleID = repo.name == "" ? 0 : repo.id;
                $("#s2id_txt_Name").find(".select2-chosen").text(repo.name);
                $("#txt_Name").val(repo.name);
                return repo.ruleno;
            }
        });

        //初始化券名称
        autoComplete.initAutoComplete({
            input: $("#txt_Name"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#GroupID").val(),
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
                return autoComplete.ruleNameFormatSelection(repo, CVP);
            }
        });
    }
};