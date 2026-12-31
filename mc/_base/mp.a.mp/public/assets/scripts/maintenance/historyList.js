
var MaintenanceHistoryList = function () {

    //加载数据
    var searchData = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var endTime = "";
        if ($("#EndTime").val() != "") {
            endTime = $("#EndTime").val() + " 23:59:59";
        }
        var postData = {
            status: $("#Status").val(),
            beginTime: $("#BeginTime").val(),
            endTime: endTime,
            mid: $("#MallID").val(),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/HistoryListView",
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
                App.showTips(res.err, 2500);
            }
        });
    }

    //导出
    var Export = function () {
        var tr = $("#divList").find('tbody tr');
        if (tr.length == 1 && tr.find('td').html() == "暂无数据") {
            alert("没有可以导出的数据");
            return;
        }
        var rqData = "status=" + $("#Status").val();
        rqData += "&beginTime=" + $("#BeginTime").val();
        rqData += "&endTime=" + $("#EndTime").val();
        rqData += "&mid=" + Tools.GetParam("mid");

        location.href = "/MainTenance/ExportMaintenanceHistory?" + rqData;
    }

    var handlePromotion = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData(1);
            }
        });

        $("#btnSearch").click(function () {
            searchData(1);
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        if (!!Tools.GetParam("mid")) {
            $("#MallID").val(Tools.GetParam("mid")).trigger("change");
        }
        
    }

    var RefreshTree = function () {
        LoadTree();
        $("#ParentID").val(0);
        searchData(1);
    }

    return {
        init: function () {
            handlePromotion();
            searchData();//加载数据
            window.searchData = searchData;
            window.RefreshTree = RefreshTree;
        },
        Export:Export,
    };
}();



