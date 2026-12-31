
var VDL = function () {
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
        postData.cvi = {};

        //postData.cvi.VoucherNo = $("#txt_VoucherNo").val().trim();
        postData.cvi.PutInChannelID = $("#firstID").val();//发放方
        postData.cvi.UseState = $("#sel_UseState").val();//单券状态
        postData.cvi.Vcode = $("#txt_Vcode").val().trim();
        postData.cvi.State = $("#sel_State").val().trim();
        postData.cvi.NickName = $("#txt_NickName").val().trim();
        postData.cvi.Mobile = $("#txt_Mobile").val().trim();
        postData.receiveTimeBegin = $("#txt_ReceiveTimeBegin").val();
        postData.receiveTimeEnd = $("#txt_ReceiveTimeEnd").val();
        postData.cvi.PutInCouponManageID = $("#secondID").val();
        // postData.pageIndex = pageIndex || 1;
        postData.pageSize = PageSize;
        // postData.responseType = "json";

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/VoucherChannelListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.Code == 1 && res.Data) {
                    var html = VCLListView.getListView(res.Data, res.Config || {});
                    $("#list").html(html);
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

    var voucherDetailExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.cvi = {};


        postData.cvi.PutInChannelID = $("#firstID").val();//发放方
        postData.cvi.UseState = $("#sel_UseState").val();//单券状态
        postData.cvi.Vcode = $("#txt_Vcode").val().trim();
        postData.cvi.State = $("#sel_State").val().trim();
        postData.cvi.NickName = $("#txt_NickName").val().trim();
        postData.cvi.Mobile = $("#txt_Mobile").val().trim();
        postData.receiveTimeBegin = $("#txt_ReceiveTimeBegin").val();
        postData.receiveTimeEnd = $("#txt_ReceiveTimeEnd").val();
        postData.cvi.PutInCouponManageID = $("#secondID").val();

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/voucherChannelExport",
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
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $("#btnSearch").click(function () {
            getList(PageIndex);
        });

        $("#btnExport").click(function () {
            voucherDetailExport();
        });
    }

    //初始化    
    return {
        init: function () {
            handleForm();
            getList(PageIndex);
            windows.getList = getList;
        },
        getList: getList
    };
}();