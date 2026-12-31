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
    //页面加载完成之后，进行页面的一些初始化
    init: function () {
        //支持某个券模板跳转过来
        var ruleID = Tools.GetParam("ruleid");
        if (ruleID > 0) {
            CVP.platformRuleID = ruleID;
        }
        var platformType = Tools.GetParam("platformType");
        if (platformType > 0) {
            $("#PlatformType").val(platformType);
        }

        CVP.PageSelect(1);

        //为当前页面初始化自动补全事件
        CVP.initAutoCompleteForPage();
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
            contentType: "application/json; charset=utf-8",
            url: "/api/coupon/CardVoucher/CardVoucherPutInPage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    $("#tbody_Data").html(new EJS({ element: "CVPTemplate" }).render(res));

                    //加载分页
                    // $("#div_Page").html(res.Page);
                    $("#div_Page").mcPager({
                        pageIndex: pageIndex,              // 当前页码
                        pageSize: 10,              // 每页条数
                        totalPageCount: res.Count,       // 总记录数
                        className: "pagination",   // 样式类名
                        ajaxProviderFormat: "CVP.PageSelect({0})"  // 分页点击回调
                });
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
            contentType: "application/json; charset=utf-8",
            url: "/api/coupon/CardVoucher/CardVoucherPutInChannelExport",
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
        postData.mallID = Tools.GetParam("mallID");
        postData = {};
        postData.MallID = Tools.GetParam("mallID");
        postData.RuleID = CVP.platformRuleID;
        postData.PlatformType = $("#PlatformType").val();
        postData.CCRuleID = CVP.selectRuleID;
        postData.GroupRuleID = CVP.selectGroupRuleID;
        postData.Type = $("#sel_Type").val();
        postData.PutInChannelID = $("#sel_PutInChannel").val();
        postData.ThirdPartyName = $("#txt_ThirdPartyName").val();
        postData.MPLevelType = $("#MPLevelType").val();
        postData.PutInLevelType = $("#PutInLevelType").val();
        postData.BlevelType = $("#BlevelType").val();
        if (postData.PlatformType == 0) {
            postData.PlatformType = $("#PlatformType").val();
        }

        return postData;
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
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNO").val(repo.ruleno);
                CVP.selectGroupRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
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
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 4
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                CVP.selectRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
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
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 4
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                return autoComplete.ruleNameFormatSelection(repo, CVP);
            }
        });
    }
};