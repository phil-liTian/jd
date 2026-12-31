var List = function () {
    let testResultText = "";
    let automation_mallId = 0;
    let automation_taskId = 0;

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + Tools.GetParam('mid');
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OCRAutomationTest/OCRAutomationTestListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    const { Data, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: Data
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
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }
    //导出
    var exportOcrAutomationTest = function () {
        var rqData = "mallId=" + $("#export_mallId").val();
        rqData += "&taskId=" + $("#export_taskId").val();
        rqData += "&exportType=" + $("#ExportType").val();;

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/api/user/OCRAutomationTest/ExportOcrTemplateAutoMation?" + rqData,

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess || res.Message);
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

    };
    var btn_OcrAutomationTest = function (mallId, taskId) {
        $("#export_mallId").val(mallId);
        $("#export_taskId").val(taskId);
        $("#divExportAutomationForm").modal('show');
    }
    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });
        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii:ss',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            minView: 0,
            clearBtn: true,
            language: 'cn'
        });
        $(".form_date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            minView: "month",
            clearBtn: true,
            language: 'cn'
        });
        //$("#btnConfirm").click(function () {
        //    removeTemplate();
        //});
        //$("#btnStatusConfirm").click(function () {
        //    updateStatusTemplate();
        //});
        $("#ImportOcrTemplate").click(function () {
            $('#divError').hide();
            $("#divError span").eq(1).html("");
            $("#divImportOcrTemplate").modal("show");
        });
        ////导出
        //$('#ExportOcrBatchTestDiscernResult').click(function () {
        //    $("#ExportTime").val("");
        //    $("#divExportTipsForm").modal('show');
        //});
        //$('#btnExportOK').click(function () {
        //    showExport();
        //});
        //$('#btnExportCancel').click(function () {
        //    $("#divExportTipsForm").modal("hide");
        //});



        $('.btn_tab').click(function () {
            $('.btn_tab').removeClass("green");
            $(this).addClass("green");
            if ($(this).data("id") == 1) { $("#testResult").text(testResultText); }
            if ($(this).data("id") == 2) { OcrText(5); }
            if ($(this).data("id") == 3) { OcrText(6); }
        });

        //导出
        $('#btnAutomationExportOK').click(function () {
            exportOcrAutomationTest();
        });
        $('#btnAutomationExportCancel').click(function () {
            $("#divExportShopAliasForm").modal("hide");
        });
    }
    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            //window.showChangeEnable = showChangeEnable;
            window.exportOcrAutomationTest = exportOcrAutomationTest;
            window.btn_OcrAutomationTest = btn_OcrAutomationTest;
        }
    };
}();