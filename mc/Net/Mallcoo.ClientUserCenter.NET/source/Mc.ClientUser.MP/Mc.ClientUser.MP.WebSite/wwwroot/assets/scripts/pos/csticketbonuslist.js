var List = function () {
    var form = $('#formInfo');
    var formRank = $('#formRank');
    var temporaryCardno = 0;

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&status=" + $('#Status').val();
        rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&isAIReceiptDiscern=" + $('#IsAIReceiptDiscern').val();
        rqData += "&isOpenCsTicketBonusReceiptDiscern=" + $('#IsOpenCsTicketBonusReceiptDiscern').val();
        rqData += "&payType=" + $('#PayType').val();
        rqData += "&consumePayListStr=" + ($('#ConsumePayList').val() == undefined ? "" : $('#ConsumePayList').val());
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Pos/CsTicketBonusListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                    $("#btnBatchReSubmit").click(function () {
                        sendBatchReSubmit();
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

    //checkbox全选
    var checkAll = function (obj) {
        var checkItem = $("table#csticketbonustable tbody tr td input[type='checkbox'][name='item']");
        $(checkItem).prop('checked', $(obj).prop('checked'));
        $("#reSubmitSize").text($("table#csticketbonustable tbody tr td input[type='checkbox'][name='item']:checked").size());
        $(checkItem).click(function () {
            initCheckBoxAction(this);
        });
    }

    var initCheckBoxAction = function (checkbox) {
        var tbody = $(checkbox).parent().parent().parent();
        var size = $(tbody).find("tr td input[type='checkbox'][name='item']").size();
        var checkedSize = $(tbody).find("tr td input[type='checkbox'][name='item']:checked").size();
        var checkboxAll = $("input[type='checkbox'][name='all']");
        if (size == checkedSize) {
            $(checkboxAll).prop("checked", true);
        }
        else {
            $(checkboxAll).prop("checked", false);
        }
        $("#reSubmitSize").text(checkedSize);
    }

    var sendBatchReSubmit = function () {
        var size = $("table#csticketbonustable tbody tr td input[type='checkbox'][name='item']:checked").size();
        if (size == 0) {
            $("#divNoDataTip").modal('show');
            return;
        }

        $("#ReSubmitSelectSize").text($("#reSubmitSize").text());
        $("#divReSubmitTip").modal('show');
    }

    //客服台积分重试
    var reBatchSubmit = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { idList: id },
            url: "/Pos/DoCsTicketBonusBatchReSubmit?mallID=" + $("#MallID").val(),
            success: function (res) {
                if (res.success == true) {
                    if (res.data != null && res.data != "") {
                        if (res.data.type == 1) {
                            App.showTips("全部重试成功");
                        } else if (res.data.type == 2) {
                            App.showTips("全部重试失败");
                        } else if (res.data.type == 3) {
                            App.showTips("部分重试成功：成功" + res.data.isSuccessNumber + "条记录，失败" + res.data.isErrNumber + "条记录");
                        }
                    }
                    App.unblockUI(pageContent);
                    searchData();
                    //window.location.reload();
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    //客服台积分重试
    var reSubmit = function (obj,id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            id: id,
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Pos/DoCsTicketBonusReSubmit",
            success: function (res) {
                if (res.success == true) {
                    if (res.data != null && res.data != "") {
                        $("#tr" + id).closest('tr').find('td:eq(0)').html("");
                        $("#tr" + id).closest('tr').find('td:eq(4)').html("处理中");
                        $("#tr" + id).closest('tr').find('td:eq(5)').html("");
                        $("#tr" + id).closest('tr').find('td:eq(6)').html("");
                        $("#tr" + id).closest('tr').find('td:eq(8)').html(res.data.Approver);
                        $("#tr" + id).closest('tr').find('td:eq(9)').html(res.data.ApproverTime);
                        $(obj).closest('td').html("");
                    }
                    App.unblockUI(pageContent);
                    //window.location.reload();
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.err);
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
        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&status=" + $('#Status').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&isAIReceiptDiscern=" + $('#IsAIReceiptDiscern').val();
        rqData += "&isOpenCsTicketBonusReceiptDiscern=" + $('#IsOpenCsTicketBonusReceiptDiscern').val();
        rqData += "&payType=" + $('#PayType').val();
        rqData += "&consumePayListStr=" + ($('#ConsumePayList').val() == undefined ? "" : $('#ConsumePayList').val());
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/Pos/ExportCsTicketBonusByCondition?" + rqData,

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsgd").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsgd").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }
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
        $("#divApplyTime").datepicker({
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
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });

        $("#Status").change(function () {
            if ($(this).children('option:selected').val() == "-2") {
                $(this).addClass("col-md-5");
                $("#VerifyErrCode").addClass("col-md-5").attr("style", "margin-left:10px");
                $("#VerifyErrCode").show();

            } else {
                $("#VerifyErrCode").hide();
                $("#VerifyErrCode").find("option").eq(0).attr("selected", true);
                $(this).removeClass("col-md-5");
            }
        });

        $("#btnReSubmits").click(function () {
            var items = $("table#csticketbonustable tbody tr td input[type='checkbox'][name='item']:checked");
            var idList = [];
            for (var i = 0; i < items.length; i++) {
                idList.push($(items[i]).val());
            }
            reBatchSubmit(idList);
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.reSubmit = reSubmit;
            window.initCheckBoxAction = initCheckBoxAction;
            window.checkAll = checkAll;
        }
    };
}();