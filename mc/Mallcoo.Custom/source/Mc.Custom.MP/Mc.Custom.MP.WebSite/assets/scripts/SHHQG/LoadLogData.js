var LoadData = function () {

    var Initial = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
    };

    var LogList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        App.blockUI(pageContent, false);

        postData.jsFunc = "LoadData.LogList";
        postData.pageIndex = (pageIndex === null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/SHHQG/CardLogListDataView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);

                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    };

    var Refunding = function (refundid) {
        console.log("refunding = " + refundid);
        //$("#payModal").modal('show');
        //https://pay.mp-t.mallcoo.cn/ManualRefund/List?mallID=10008&groupID=3

    };
    //导出
    var CardLogListExport = function () {

        var rqData = "";
        var formJson = $('#formSearch').serializeObject();
        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/SHHQG/ExportCardLogsDataTable?" + rqData;

    };

    return {
        init: function () {
            Initial();
            LogList();
        },
        Refunding: Refunding,
        CardLogListExport: CardLogListExport,
        LogList: LogList
    };
}();