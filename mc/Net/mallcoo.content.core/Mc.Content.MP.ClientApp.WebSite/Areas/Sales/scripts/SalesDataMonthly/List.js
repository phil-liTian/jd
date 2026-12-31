var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var startTime = $("#startTime").val();
        var endTime = $("#endTime").val();
        var publishStartDate = new Date(startTime);
        var publishEndDate = new Date(endTime);
        var c = publishStartDate.dateDiff('m', publishEndDate);
        if (c > 11) {
            App.showTips('最多选择12个月的销售数据；');
            return false;
        }
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallId: $("#mallID").val(),
            isFinished: $("#isFinished").val(),
            startTime: startTime,
            endTime: endTime,
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataMonthly/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    };
    //导出
    var showExport = function (startTime, endTime, status) {
        var rqData = "mallID=" + $('#mallID').val();
        rqData += "&startTime=" + startTime;
        rqData += "&endTime=" + endTime;
        rqData += "&status=" + status;
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesData/ExportSalesData?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }

    //重新计算
    var reCountMonth = function (incomeDate) {
        var postData = {
            mallId: Tools.GetParam("mallID"),
            mallName: $("#MallName").val(),
            incomeDate: incomeDate
        }

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataMonthly/reCountMonth",
            success: function (res) {
                if (res != null && res.success == true) {
                    getList(1);
                    App.showTips('操作成功！');
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }


    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        //$('#keyword').keypress(function (e) {
        //    if (e.which == 13) {
        //        getList();
        //    }
        //});

        $("#btnSearch").click(function () {
            getList();
        });

    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        showExport: showExport,
        reCountMonth: reCountMonth
    };
}();