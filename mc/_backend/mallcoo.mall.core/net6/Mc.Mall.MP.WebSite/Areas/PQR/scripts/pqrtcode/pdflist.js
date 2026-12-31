var List = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var typ = $("#selStatus").val();

        var postData = {
            mid: $("#hidMallID").val(),
            startTime: $("#txt_TimeBegin").val(),
            endTime: $("#txt_TimeEnd").val(),
            status: $("#selStatus").val(),
            jsFunc: "List.getlist",
            isSuccess: typ == "0" ? null : (typ == "3" ? true : false),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PQR/PQRTCode/PDFListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var handForm = function () {

        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $("#btnSearch").click(function () {
            getlist();
        });
        getlist();

    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }
}();