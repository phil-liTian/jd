
//券转赠记录列表页面js
(function ($) {
    var donationRule = {
        selectRuleID: 0,
        selectGroupRuleID: 0
    }

    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    //获取分页列表
    function getList(pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = getPostData(pageIndex);

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CouponDonation/ListView",
            success: function (res) {
                if (res.code == 1) {
                    res.data.data.pager = res.data.pager
                    window.renderCouponDonationListView('list', res.data.data, { VCodeShow: res.data.vCodeShow })
                }
                App.unblockUI(pageContent);

            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //获取查询条件对象
    function getPostData(pageIndex) {
        //获取表单中需要提交的数据
        var postData = $.toObj("#form_ListSearch :input");

        postData.MallID = Tools.GetParam("mallID");
        postData.VCode = vcodeCommon.formatRestore(postData.VCode);

        postData.CVRID = donationRule.selectRuleID;

        postData.PageIndex = pageIndex;
        postData.PageSize = PageSize;

        return postData;
    }

    //处理url上的入参查询
    function handUrlSearch() {
        var vcode = Tools.GetParam("vcode");
        if (vcode != null) {
            //券码
            $("#txt_VCode").val(decodeURIComponent(vcode));
        }

        //赠与人手机号
        var mobile = Tools.GetParam("Mobile");
        if (mobile != null) {
            $("input[name='BestowMobile']").val(mobile);
        }
        //赠与人UID
        var userID = Tools.GetParam("uid");
        if (userID != null) {
            $("input[name='BestowUserID']").val(userID);
        }

        //受赠人手机号
        var amobile = Tools.GetParam("AMobile");
        if (amobile != null) {
            $("input[name='AcceptMobile']").val(amobile);
        }
        //受赠人UID
        var auserID = Tools.GetParam("auid");
        if (auserID != null) {
            $("input[name='AcceptUserID']").val(auserID);
        }
    }

    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //初始化项目券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                var autoParams = {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    groupID: 0,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 4
                };
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                donationRule.selectRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
            }
        });

        //初始化券模板名称
        autoComplete.initAutoComplete({
            input: $("#txt_Name"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                var autoParams = {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    groupID: 0,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 4

                };
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                return autoComplete.ruleNameFormatSelection(repo, donationRule);
            }
        });
    };

    //导出
    var couponDonationExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = getPostData(1);

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json; charset=utf-8",
            url: "/api/coupon/CouponDonation/RequestExport",
            success: function (res) {
                $("#divMsg").html(res.message);
                $('#divConfirm').modal('show');
            },
            error: function (a, b, c) {

            },
            complete(xhr, status) {
                App.unblockUI(pageContent);
            }
        });
    }

    //初始化
    function init() {
        //为当前页面初始化自动补全事件
        initAutoCompleteForPage();

        //处理url上的查询条件
        handUrlSearch();

        getList(1);

        //券码输入
        $("#txt_VCode").bind('input propertychange', function () {
            $(this).val(vcodeCommon.format($(this).val(), ' '));
        });

        //查询按钮点击事件
        $(document).delegate("#btnSearch", "click", function () {
            getList(1);
        });

        //导出
        $("#btnExport").click(function () {
            couponDonationExport();
        });
    }

    function donationList() {
        //初始化
        this.init = init;
        this.getList = getList;
    }

    window.donationList = new donationList;
})($);