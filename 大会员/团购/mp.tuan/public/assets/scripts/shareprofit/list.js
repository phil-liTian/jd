var List = function () {
    //var form = $('#formSetStock');
    var getting = false;
    var _submitReDelivery = false;
    //获取分页列表
    var getList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            beginOrderTime: $("#beginOrderTime").val(),
            endOrderTime: $("#endOrderTime").val(),
            beginPayTime: $("#beginPayTime").val(),
            endPayTime: $("#endPayTime").val(),

            beginShareSuccessTime: $("#beginShareSuccessTime").val(),
            endShareSuccessTime: $("#endShareSuccessTime").val(),
            tuanId: $("#txt_OrderName").val() != "0" ? $("#txt_OrderName").val() : "",
            TuanOrderId: $("#txt_TuanOrderId").val(),
            UserMobile: $('#txt_UserMobile').val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            ShareStatus: $("#selShareStatus").val(),
            WithdrawStatus: $("#selWithdrawStatus").val(),
            CouponStatus: $("#selCouponStatus").val(),
            TuanShareOrderId: $("#txt_TuanShareOrderId").val(),
            UserId: $("#txt_userId").val(),

        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/tuan/ShareProfitApi/GetShareList",
            success: function (res) {
                App.unblockUI(pageContent);
                var strHtml = nunjucks.renderString($("#ShareListTemplate").html(), res.d);
                $('.shareDetailListTable').html(strHtml);
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.totalCount,
                    ajaxProviderFormat: "List.getList({0})"
                });
                //fixedTableColumn();
                fixedTableColumn('', '', 1);
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    //分账明细导出
    var shareDetailExport = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            beginOrderTime: $("#beginOrderTime").val(),
            endOrderTime: $("#endOrderTime").val(),
            beginPayTime: $("#beginPayTime").val(),
            endPayTime: $("#endPayTime").val(),

            beginShareSuccessTime: $("#beginShareSuccessTime").val(),
            endShareSuccessTime: $("#endShareSuccessTime").val(),
            tuanId: $("#txt_OrderName").val() != "0" ? $("#txt_OrderName").val() : "",
            TuanOrderId: $("#txt_TuanOrderId").val(),
            UserMobile: $('#txt_UserMobile').val(),
            ShareStatus: $("#selShareStatus").val(),
            WithdrawStatus: $("#selWithdrawStatus").val(),
            CouponStatus: $("#selCouponStatus").val(),
            TuanShareOrderId: $("#txt_TuanShareOrderId").val(),
            UserId: $("#txt_userId").val(),
        };

        $.ajax({
            url: "/ShareProfit/ShareDetailExport",
            data: rqData,
            type: "post",
            success: function (res) {
                var msg;
                if (res.Code !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
    }



    var handle = function () {


        $("#btnSearch").click(function () {
            getList();
        });

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        //设置创建时间默认值
        $(".startForm_Date").datepicker("setDate", new Date($("#orderDate_Start").val()));
        $(".endForm_Date").datepicker("setDate", new Date($("#orderDate_End").val()));

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        $("#btnExport").click(function () {
            shareDetailExport();
        });
    }



    return {
        init: function () {
            handle();
            getList();

        },
        getList: getList,
    };

}();