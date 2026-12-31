var List = function () {

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            opType: $("#selOPType").val(),
            opStartDate: $("#txt_OPStartDate").val(),
            opEndDate: $("#txt_OPEndDate").val(),
            offid:$("#txt_offlineID").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/OfflineCoupon/ListView",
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

    ///下载
    var searchListExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            opType: $("#selOPType").val(),
            opStartDate: $("#txt_OPStartDate").val(),
            opEndDate: $("#txt_OPEndDate").val(),
            offid: $("#txt_offlineID").val()
        }
        $.ajax({
            type: "Post",
            data: postData,
            url: "/OfflineCoupon/DeliveryExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });

    }

    var handleForm = function () {

        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $("#btnSearch").click(function () {
            getList();
        });
        //导出
        $("#btnExport").click(function () {
            searchListExport();
        });

        getList();
    }

    return {
        init: function () {
            handleForm();
            window.PositiveInteger = PositiveInteger;
        },
        getList: getList
    }
}();