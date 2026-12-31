var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var mid = $('#MallID').val() || ''
        var rqData = "status=" + $('#Status').val();
        rqData += "&mid=" + mid;
        rqData += "&approvedStartTime=" + $('#ApprovedStartTime').val();
        rqData += "&approvedStartTimeEnd=" + $('#ApprovedStartTimeEnd').val();
        rqData += "&approvedEndTime=" + $('#ApprovedEndTime').val();
        rqData += "&approvedEndTimeEnd=" + $('#ApprovedEndTimeEnd').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McReceiptVerifyRecordListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    const { Data, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: Data || []
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //客服台积分重试
    var cancelVerifySubmit = function (obj, id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: "id=" + id,
            url: "/api/user/OutSource/CancelReceiptVerifyRecord",
            success: function (res) {
                if (res.success == true) {
                    App.showTips("取消审核成功！", 2000, function () {
                        App.unblockUI(pageContent);
                        window.location.reload();
                    });
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    //导出
    var showExport = function () {
        var rqData = "status=" + $('#Status').val();
        rqData += "&mid=" + $('#MallID').val();
        rqData += "&approvedStartTime=" + $('#ApprovedStartTime').val();
        rqData += "&approvedStartTimeEnd=" + $('#ApprovedStartTimeEnd').val();
        rqData += "&approvedEndTime=" + $('#ApprovedEndTime').val();
        rqData += "&approvedEndTimeEnd=" + $('#ApprovedEndTimeEnd').val();
        rqData += "&exportCount=" + $(":radio[name='exportRVRecordCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/api/user/OutSource/McExportRVRecordByCondition?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.Message);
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

    //跳过审核
    var jumpOverVerifySubmit = function () {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: "id=" + $("#JumpOverReveiptRecordID").val(),
            url: "/api/user/OutSource/ReceiptVerifyRecordJumpOver",
            success: function (res) {
                if (res.success == true) {
                    window.location.reload();
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.e);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    };

    //跳过审核
    var jumpOverVerify = function (id) {
        $("#JumpOverReveiptRecordID").val(id);
        $("#divJumpOverConfirm").modal('show');
    };

    var handleForm = function () {

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $("#divApprovedStartTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            //clearBtn: true,
            language: 'cn'
        });
        $('#btnSearch').click(function () {
            searchData();
        });

        $('#exportexcel').click(function () {
            //showExport();
            $("#divExportRVRecordForm").modal('show');
        });
        $('#btnExportRVRecordOK').click(function () {
            showExport();
        });
        $('#btnExportRVRecordCancel').click(function () {
            $("#divExportRVRecordForm").modal("hide");
        });

        $("#btnJumpOverConfirm").click(function () {
            jumpOverVerifySubmit();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.cancelVerifySubmit = cancelVerifySubmit;
            window.jumpOverVerify = jumpOverVerify;
            window.jumpOverVerify = jumpOverVerify;
        }
    };
}();