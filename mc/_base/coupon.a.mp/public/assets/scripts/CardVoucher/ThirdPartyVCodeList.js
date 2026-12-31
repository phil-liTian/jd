var TPVCL = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    //查找列表
    var getList = function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};
        postData.mallID = Tools.GetParam("mallID") || Tools.GetParam("mallid") || Tools.GetParam("mallId") || "";
        postData.tpv = {};
        postData.tpv.VCode = $("#txt_VCode").val().trim();
        postData.tpv.Type = $("#sel_Type").val();//券类型
        postData.tpv.UseState = $("#sel_UseState").val();//使用状态
        postData.tpv.RuleNo = $("#txt_RuleNo").val();//券编号
        postData.tpv.State = $("#sel_State").val();//状态
        
        if ($("#txt_RuleNo").val() == 0) {
        }
        else {
            if (Tools.GetParam("cvrid") != null && Tools.GetParam("state") != null) {
                postData.tpv.CardVoucherRuleID = Tools.GetParam("cvrid");
                postData.tpv.State = Tools.GetParam("state");
            }
        }

        postData.pageIndex = pageIndex || 1;
        postData.pageSize = PageSize;
        postData.responseType = "json";

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/ThirdPartyVCodeListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.code == 1 && res.data) {
                    var html = TPVCLListView.getListView(res.data, res.Config || {});
                    $("#list").html(html);
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        totalPageCount: res.count,
                        pageSize: 10,
                        ajaxProviderFormat: "TPVCL.getList({0})"
                    });
                } else if (typeof res === "string") {
                    $("#list").html(res);
                } else {
                    $("#list").html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $("#list").html("加载失败，请重试");
            }
        });
    }

    //导出
    var thirdVcodeExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.tpv = {};
        postData.tpv.VCode = $("#txt_VCode").val().trim();
        postData.tpv.Type = $("#sel_Type").val();//券类型
        postData.tpv.UseState = $("#sel_UseState").val();//使用状态
        postData.tpv.RuleNo = $("#txt_RuleNo").val();//券编号
        postData.tpv.State = $("#sel_State").val();//状态

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/ThirdPartyVCodeExport",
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
    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            getList(PageIndex);
        });

        //导出
        $("#btnExport").click(function () {
            thirdVcodeExport();
        });
    }

    function GoToVoucherRule(ruleid, cvtype) {
        var mallid = Tools.GetParam("mallid");
        //先去查询当前券的状态
        $.ajax({
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            data:JSON.stringify({ "MallID": mallid, "CardVoucherRuleID": ruleid }),
            url: "/api/coupon/api/MPPutInCoupon/GetCouponRuleState",
            success: function (res) {
                if (res.Code == 1 && res.Data != 1) {//存在并且没有被删除掉
                    location.href = "/a/coupon/CardVoucher/CardVoucherEdit?cvrid=" + ruleid + "&mallID=" + mallid + "&cvTypeID=" + cvtype + "&groupID=1";
                }
            },
            error: function () {

            }
        });

    };

    //初始化
    return {
        init: function () {
            handleForm();
            getList(PageIndex);
            //windows.getList = getList;
        },
        getList: getList,
        GoToVoucherRule: GoToVoucherRule
    };
}();