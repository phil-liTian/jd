/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../../plugins/jquery-1.12.4.min.js" />

var IndexRule = {
    //临时记录ruleid，方便后面的查询快速查询【项目券模板ID】
    selectRuleID: 0,
    //临时记录ruleid，方便后面的查询快速查询【集团券模板ID】
    selectGroupRuleID: 0,
}

var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //数据
    PageData: [],
    //数据加载中
    loading: false,

    //格式化券码
    formatVCode: function (vcode_old, char) {
        var vcode = vcode_old.replace(/ |\ /gi, '');
        var newVCode = "";
        for (var i = 0; i < vcode.length; i++) {
            if (i % 4 == 0 && i > 0) {
                newVCode += char;
            }
            newVCode += vcode[i];
        }
        return newVCode;
    },

    //初始化
    init: function () {
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            //clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        //核销时间默认显示为最近1个月
        var today = new Date();
        //today.setFullYear(today.getFullYear() - 1);
        today.setMonth(today.getMonth() - 1);
        $("#txt_OperatorTimeBegin").val(moment(today).format('YYYY-MM-DD'));
        $("#txt_OperatorTimeEnd").val(moment(new Date()).format('YYYY-MM-DD'));

        //url入参查询初始化
        Index.urlSearchInit();

        Index.PageSelect(1);
        $("#btnExport").click(function () {
            Index.voucherDetailExport();
        });

        $("#txt_VCode").bind('input propertychange', function () {
            $(this).val(Index.formatVCode($(this).val(), ' '));
        });
    },
    //加载数据
    LoadData: function () {
        $("#tbody_Data").html("");
        if (Index.PageData.Data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>");
        }
        //加载分页
        $("#div_Page").html(Index.PageData.Page);
        //循环加载列表
        $(Index.PageData.Data).each(function (index, item) {
            var html = $($("#template_MPVER").text()).clone();

            //处理券模板编号点击跳转地址
            var toRuleUrl = "";
            switch (item.PlatformType) {
                case 1: //猫酷券
                    if (item.LevelType == 1) {
                        //TODO
                        toRuleUrl = "/a/coupon/CardVoucher/CardVoucherEdit?cvrid=" + item.CVRID + "&mallID=" + item.MallID + "&cvTypeID=" + item.Type + "&groupID=1";
                    }
                    else {
                        toRuleUrl = "/a/coupon/GroupRule/CardVoucherView?cvrid=" + item.CVRID + "&mgruopID=" + item.GroupID + "&cvTypeID=" + item.Type;
                    }
                    break;
                case 3: //微信券
                    toRuleUrl = site_MP_WXCoupon + "CardVoucherRule/List?mallID=" + item.MallID;
                    break;
            }

            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.PlatformTypeDesc);
            html.find('td:eq(2)').html(item.LevelTypeDesc);
            html.find('td:eq(3)').html(item.TypeName);
            html.find('td:eq(4)').html(item.GroupRuleNo);
            html.find('td:eq(5)').html('<a href="' + toRuleUrl + '" target="_blank">' + item.RuleNO + '</a>');
            html.find('td:eq(6)').html(item.Name);
            html.find('td:eq(7)').html(Index.formatVCode(item.VCode, " "));
            html.find('td:eq(8)').html(item.NickName);
            html.find('td:eq(9)').html(item.Mobile);
            html.find('td:eq(10)').html(item.OperatorTime);
            html.find('td:eq(11)').html(item.OperatorObjName);
            html.find('td:eq(12)').html(item.OperatorName);
            $("#tbody_Data").append(html);
        });
    },
    //分页查询
    PageSelect: function (pageIndex) {
        if (Index.loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        Index.loading = true;

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        Index.PageIndex = pageIndex;
        var postData = Index.getPostData();
        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/API/CouponVerf/GetCouponVerfPageList/",
            success: function (res) {
                App.unblockUI(pageContent);
                Index.loading = false;
                if (res.Code == 1) {
                    Index.PageData = res;
                    Index.LoadData();
                    $("#div_Page").mcPager({
                        pageIndex: pageIndex,
                        totalPageCount: res.Count,
                        pageSize: 10,
                        ajaxProviderFormat: "Index.PageSelect({0})"
                    });
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                Index.loading = false;
            }
        });
    },
    voucherDetailExport: function () {
        if (Index.loading) {
            ShowError("数据加载中， 请勿重复操作");
            return;
        }
        Index.loading = true;

        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = Index.getPostData();

        $.ajax({
            type: "Post",
            data:  JSON.stringify(postData),
            contentType: "application/json; charset=utf-8",
            url: "/api/coupon/CardVoucher/voucherDetailExport",
            success: function (res) {
                App.unblockUI(pageContent);
                Index.loading = false;
                $("#divMsg").html(res.message || res.mess);
                $('#divConfirm').modal('show');
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                Index.loading = false;
            }
        });
    },

    getPostData: function () {
        //获取表单中需要提交的数据
        var postData = jQuery.toObj("#form_MPVER :input");

        postData.MallID = Tools.GetParam("mallID");

        postData.CardVoucherRuleID = IndexRule.selectRuleID;
        postData.GroupRuleID = IndexRule.selectGroupRuleID;

        postData.PageIndex = Index.PageIndex;
        postData.PageSize = Index.PageSize;

        return postData;
    },
    //地址栏带查询条件处理
    urlSearchInit() {
        //手机号
        var mobile = Tools.GetParam("Mobile");
        if (mobile != null) {
            $("input[name='Mobile']").val(mobile);
        }
        //用户UID
        var userID = Tools.GetParam("uid");
        if (userID != null) {
            $("input[name='UserID']").val(userID);
        }
    }
};