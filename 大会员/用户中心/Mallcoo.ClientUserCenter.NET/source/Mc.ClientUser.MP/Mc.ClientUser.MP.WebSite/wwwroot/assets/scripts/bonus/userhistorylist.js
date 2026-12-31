var List = function () {

    var form = $('#formUserHistory');
    var temporaryCardno = 0;

    //积分历史列表
    var getHistoryList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var postData = {
            mallId: $("#MallID").val(),
            cardNo: $("#CardNo").val().trim(),
            mobile:  encodeURIComponent($("#Mobile").val().trim()),
            bonusType: $("#BonusType").val(),
            refID: $("#RefID").val(),
            bonusstartTime: $("#BonusStartTime").val(),
            bonusendTime: $("#BonusEndTime").val(),
            bonusVerifyStatus: $("#BonusVerifyStatus").val(),
            bonusAsyncStatus: $("#BonusAsyncStatus").val(),
            jsFunc: "List.getHistoryList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Bonus/UserHistoryListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    //Excel导出
    var listExport = function () {

        //var params = "?mallId=" + $('#MallID').val() + "&cardNo=" + $("#CardNo").val() + "&mobile=" + $("#Mobile").val() + "&bonusstartTime=" + $("#BonusStartTime").val() + "&bonusendTime=" + $("#BonusEndTime").val()
        //             + "&bonusType=" + $("#BonusType").val();

        //window.open("/Bonus/UserHistoryExport" + params);
        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&cardNo=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&bonusstartTime=" + $('#BonusStartTime').val();
        rqData += "&bonusendTime=" + $("#BonusEndTime").val();
        rqData += "&bonusType=" + $("#BonusType").val();
        rqData += "&bonusVerifyStatus=" + $("#BonusVerifyStatus").val();
        rqData += "&bonusAsyncStatus=" + $("#BonusAsyncStatus").val();
        rqData += "&jsfunc=getHistoryList";
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();
        var pageContent = $('#divList').closest('.portlet');
        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/Bonus/UserHistoryExport?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg2").html(res.mess);
                $("#divexporExcel").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg2").html("请等待一段时间后去下载中心下载");
                    $("#divexporExcel").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });
    }

    var handleEdit = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnRefresh').click(function () {
            getHistoryList();
        });

        $('#btnExport').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            listExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
        
        $('#btnSearch').click(function () {
            getHistoryList();
        });
    }
    return {
        init: function () {
            handleEdit();
            getHistoryList();
        },
        getHistoryList: getHistoryList,
    };

}();