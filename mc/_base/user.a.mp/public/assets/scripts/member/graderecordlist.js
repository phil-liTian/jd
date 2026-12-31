var List = function () {
    var form = $('#formInfo');
    var temporaryCardno = 0;

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&gradetype=" + $('#gradetype').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));;
        rqData += "&gradeTimeStart=" + $('#GradeTimeStart').val();
        rqData += "&gradeTimeEnd=" + $('#GradeTimeEnd').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&cardTypeBeforeID=" + $('#CardTypeBeforeID').val();
        rqData += "&cardTypeAfterID=" + $('#CardTypeAfterID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GradeRecordListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "cardno=" + $('#CardNo').val();
        rqData += "&gradetype=" + $('#gradetype').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&gradeTimeStart=" + $('#GradeTimeStart').val();
        rqData += "&gradeTimeEnd=" + $('#GradeTimeEnd').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&cardTypeBeforeID=" + $('#CardTypeBeforeID').val();
        rqData += "&cardTypeAfterID=" + $('#CardTypeAfterID').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/ExportGradeRecordByCondition?" + rqData),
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
        //window.open("/Member/ExportGradeRecordByCondition?" + rqData);
    }
    var showExportTips = function () {
        $("#divExportTipsForm").modal('show');
    };
   
    //处理表单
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

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
    }




    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;

            //window.showExport = showExport;
            window.showExportTips = showExportTips;
        }
    };
}();