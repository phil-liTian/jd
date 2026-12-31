var List = function () {
    var form = $('#formInfo');
    var formRank = $('#formRank');
    var formReason = $('#formReason');
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&status=" + $('#Status').val();
        rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
        rqData += "&applytimestart=" + ($('#ApplyTimeStart').val() ? $('#ApplyTimeStart').val() + ' 00:00:00' : '');
        rqData += "&applytimeend=" + ($('#ApplyTimeEnd').val() ? $('#ApplyTimeEnd').val() + ' 23:59:59' : '');
        rqData += "&tradetimestart=" + ($('#TradeTimeStart').val() ? $('#TradeTimeStart').val() + ' 00:00:00' : '');
        rqData += "&tradetimeend=" + ($('#TradeTimeEnd').val() ? $('#TradeTimeEnd').val() + ' 23:59:59' : '');
        rqData += "&approvedtimestart=" + ($('#ApprovedTimeStart').val() ? $('#ApprovedTimeStart').val() + ' 00:00:00' : '');
        rqData += "&approvedtimeend=" + ($('#ApprovedTimeEnd').val() ? $('#ApprovedTimeEnd').val() + ' 23:59:59' : '');
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&approver=" + $('#Approver').val();
        rqData += "&isAssignOrIntervene=" + $('#IsAssignOrIntervene').val();
        rqData += "&isInvoiceAutomaticPass=" + $('#IsInvoiceAutomaticPass').val();
        rqData += "&receiptActionStatus=" + $("#ReceiptActionStatus").val();
        rqData += "&receiptSampleReVerifyStatus=" + $("#ReceiptSampleReVerifyStatus").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        $("#btnSearch").html("<i class='icon-search'></i>搜索中...");
        $("#btnSearch").attr("disabled", "disabled");
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Pos/PosTicketBonusListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res?.success) {
                    const { Data, TotalCount } = res.Data
                    var ConsumePayType = [
                        { key: 1, value: "现金" },
                        { key: 2, value: "支付宝" },
                        { key: 3, value: "微信" },
                        { key: 4, value: "银行卡" },
                        { key: 5, value: "平安付" },
                        { key: 6, value: "点评" },
                        { key: 8, value: "QQ钱包" },
                        { key: 9, value: "银联云支付" },
                        { key: 10, value: "支票" },
                        { key: 11, value: "储值卡" },
                        { key: 12, value: "优惠券" },
                        { key: 13, value: "白条" },
                        { key: 14, value: "云闪付支付" },
                        { key: 15, value: "数字人民币" },
                        { key: 16, value: "Visa卡" },
                        { key: 17, value: "万事达卡" },
                        { key: 18, value: "运通卡" },
                        { key: 7, value: "其他" }
                    ]
                    if(Data?.length) {
                        Data.forEach(item => {
                            item.PayTypeText = (ConsumePayType.find(t => t.key == item.PayType) || {}).value || '';
                        })
                    }
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        mallID: Tools.GetParam('mallID'),
                        groupID: Tools.GetParam('groupID'),
                        isMcOutSource: 0,
                        isReceiptSampleReVerify: 0,
                        isAppStoreGranted: 0,
                        isHas: checkPermission(['PosTicketBonusEdit']),
                        isHasIntervene: checkPermission(['PosTicketBonusInterveneApprove']),
                        isHasResetRV: checkPermission(['PosTicketBonusResetReceiptVerify']),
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
                    $("#btnBatchReSubmit").click(function () {
                        sendBatchReSubmit();
                    });
                    $("#btnBatchReject").click(function () {
                        sendBatchRejectSubmit();
                    });
                    if (data.isMcOutSource != 1) {
                        checkPermission(['PosTicketBonusEdit'], document.getElementById('batch-ops'));
                    } else {
                        document.getElementById('batch-ops').style.display = 'none';
                    }

                    //初始化Tooltips
                    App.handleTooltips();
                }
                //fixedTableColumn();
                $("#btnSearch").html("<i class='icon-search'></i>搜索");
                $("#btnSearch").removeAttr("disabled");
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $("#btnSearch").html("<i class=icon-search'></i>搜索");
                $("#btnSearch").removeAttr("disabled");
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //客服台积分重试
    var reSubmit = function (obj, id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: "id=" + id,
            url: "/api/user/Pos/DoPosTicketBonusReSubmit?mallID=" + $("#MallID").val(),
            success: function (res) {
                if (res.success == true) {
                    if (res.data != null && res.data != "") {
                        if (res.data.type == 1) {
                            $("#tr" + id).closest('tr').find('td:eq(0)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(6)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(7)').html('<span class="label label-sm label-warning" style="cursor:pointer">审核中</span>');
                            $("#tr" + id).closest('tr').find('td:eq(8)').html(res.data.Approver);
                            $("#tr" + id).closest('tr').find('td:eq(9)').html(res.data.ApproverTime);
                            $("#tr" + id).closest('tr').find('td:eq(10)').html("");
                            $(obj).closest('td').html("");
                        } else {
                            App.showTips("积分操作失败，" + res.data.Reason + "，此单已自动驳回。");
                            $("#tr" + id).closest('tr').find('td:eq(0)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(6)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(7)').html('<span class="label label-sm label-default" style="cursor:pointer">已驳回</span>');
                            $("#tr" + id).closest('tr').find('td:eq(8)').html(res.data.Approver);
                            $("#tr" + id).closest('tr').find('td:eq(9)').html(res.data.ApproverTime);
                            $("#tr" + id).closest('tr').find('td:eq(10)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(11)').html(res.data.Reason);
                            $(obj).closest('td').html('<a href="/a/user/Pos/PosTicketBonusEdit?id=' + id + '&mallID=' + $('#MallID').val() + '&groupID=' + App.getQueryStringByName('groupID') + '" target="_blank" class="btn default btn-xs black"><i class="icon-ok"></i>查看 </a>');
                        }
                    }
                    App.unblockUI(pageContent);
                    //window.location.reload();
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

    //客服台积分重试
    var reBatchSubmit = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { idList: id },
            url: "/api/user/Pos/DoPosTicketBonusBatchReSubmit?mallID=" + $("#MallID").val(),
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
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    //checkbox全选
    var checkAll = function (obj) {
        var checkItem = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']");
        $(checkItem).prop('checked', $(obj).prop('checked'));
        $("#reSubmitSize").text($("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked").size());
        $(checkItem).click(function () {
            initCheckBoxAction(this);
        });
        initBatchButton();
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
        initBatchButton();
    }

    //初始化批量按钮操作
    var initBatchButton = function () {
        var checkItem = "table#posticketbonustable tbody tr td input[type='checkbox'][name='item']";
        var checkedSize = $(checkItem + ":checked").size();
        var rejectSize = $(checkItem + "[Data-SelCode='-1']:checked").size();
        var reSubmitSize = $(checkItem + "[Data-SelCode='1']:checked").size();
        //解除按钮禁用
        $("#btnBatchReSubmit").attr("disabled", false);
        $("#btnBatchReject").attr("disabled", false);
        //绑定按钮事件
        $("#btnBatchReSubmit").click(function () {
            sendBatchReSubmit();
        });
        $("#btnBatchReject").click(function () {
            sendBatchRejectSubmit();
        });
        if (checkedSize > 0) {
            //重试按钮禁用与接触事件绑定
            if (rejectSize > 0) {
                $("#btnBatchReSubmit").attr("disabled", true);
                $("#btnBatchReSubmit").unbind("click");
            }
            ////驳回按钮禁用与接触事件绑定
            //if (reSubmitSize > 0) {
            //    $("#btnBatchReject").attr("disabled", true);
            //    $("#btnBatchReject").unbind("click");
            //}
        }
    }

    var sendBatchReSubmit = function () {
        var size = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked").size();
        if (size == 0) {
            $("#divNoDataTip").modal('show');
            return;
        }

        $("#ReSubmitSelectSize").text($("#reSubmitSize").text());
        $("#divReSubmitTip").modal('show');
    }

    //批量驳回选中提交
    var sendBatchRejectSubmit = function () {
        var size = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked").size();
        if (size == 0) {
            $("#divNoDataTip").modal('show');
            return;
        }

        $("#Reason").closest(".has-error").removeClass("has-error");
        $("#Reason").val("");
        $("#BatchReasonDiv").modal('show');
    }

    //批量驳回提交
    var reBatchRejectSubmit = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { idList: id, reason: $("#Reason").val()},
            url: "/api/user/Pos/DoPosTicketBonusBatchRejectSubmit?mallID=" + $("#MallID").val(),
            success: function (res) {
                if (res.success == true) {
                    if (res.data != null && res.data != "") {
                        if (res.data.type == 1) {
                            App.showTips("全部驳回成功");
                        } else if (res.data.type == 2) {
                            App.showTips("全部驳回失败");
                        } else if (res.data.type == 3) {
                            App.showTips("部分驳回成功：成功" + res.data.isSuccessNumber + "条记录，失败" + res.data.isErrNumber + "条记录");
                        }
                    }
                    App.unblockUI(pageContent);
                    $("#BatchReasonDiv").modal('hide');
                    searchData();
                    //window.location.reload();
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


    ///项目介入提交
    var submitIntervene = function (obj, id) {
        $("#InterveneRemarks").val("");
        $("#divInterveneTip").modal('show');
        $("#btnConfirmIntervene").unbind().bind("click", function () {
            var rqData = "id=" + id;
            rqData += "&remarks=" + $("#InterveneRemarks").val().trim();

            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OutSource/DoMallApproveIntervene",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success == true) {
                        App.showTips("处理成功！", 2000, function () {
                            window.location.reload();
                        });
                    } else {
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("处理失败，请重试!");
                    //alert("发生错误，导出失败！");
                }
            });
        });
    }
    //重置众包审核提交
    var submitReceiptVerifyReset = function (obj, id) {
        $("#ResetReceiptVerifyRemarks").val("");
        $("#divResetReceiptVerifyTip").modal('show');
        $("#btnConfirmResetReceiptVerify").unbind().bind("click", function () {
            var rqData = "id=" + id;
            rqData += "&remarks=" + $("#ResetReceiptVerifyRemarks").val().trim();

            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OutSource/DoResetReceiptVerify",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success == true) {
                        App.showTips("处理成功！", 2000, function () {
                            window.location.reload();
                        });
                    } else {
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("处理失败，请重试!");
                    //alert("发生错误，导出失败！");
                }
            });
        });
    }

    //导出
    var showExport = function () {
        var rqData = "cardno=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&status=" + $('#Status').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&tradetimestart=" + $('#TradeTimeStart').val();
        rqData += "&tradetimeend=" + $('#TradeTimeEnd').val();
        rqData += "&approvedtimestart=" + $('#ApprovedTimeStart').val();
        rqData += "&approvedtimeend=" + $('#ApprovedTimeEnd').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&approver=" + $('#Approver').val();
        rqData += "&isAssignOrIntervene=" + $('#IsAssignOrIntervene').val();
        rqData += "&isInvoiceAutomaticPass=" + $('#IsInvoiceAutomaticPass').val();
        rqData += "&receiptActionStatus=" + $("#ReceiptActionStatus").val();
        rqData += "&receiptSampleReVerifyStatus=" + $("#ReceiptSampleReVerifyStatus").val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Pos/ExportPosTicketBonusByCondition",

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsgd").html(res.Message);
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

    var showRVApproveActionLog = function (id) {
        var pageContent = $('#list').closest('.portlet');

        App.blockUI(pageContent, false);
        var rqData = {
            refID: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/RVApproveActionLogByRefIDListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divShowLog").modal('show');
                if (res != null && res != "") {
                    $('#ApproveLogList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    var handleForm = function () {
        /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
        var error = $('.alert-danger', formReason);
        var success = $('.alert-success', formReason);

        formReason.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Reason: {
                    required: true,
                    maxlength: 300
                }
            },
            messages: {
                Reason: {
                    required: "请输入驳回理由",
                    maxlength: "300个字以内",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (formReason) {
                success.show();
                error.hide();
            }

        });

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

        $("#ReceiptActionStatus").change(function () {
            if ($(this).children('option:selected').val() == "1") {
                $(this).addClass("col-md-5");
                $("#ReceiptSampleReVerifyStatus").addClass("col-md-5").attr("style", "margin-left:10px");
                $("#ReceiptSampleReVerifyStatus").show();

            } else {
                $("#ReceiptSampleReVerifyStatus").hide();
                $("#ReceiptSampleReVerifyStatus").find("option").eq(0).attr("selected", true);
                $(this).removeClass("col-md-5");
            }
        });

        $("#btnReSubmits").click(function () {
            var items = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked");
            var idList = [];
            for (var i = 0; i < items.length; i++) {
                idList.push($(items[i]).val());
            }
            reBatchSubmit(idList);
        });

        if (App.getQueryStringByName('Status') != "" && App.getQueryStringByName('Status') == "-2") {
            $("#Status").val(App.getQueryStringByName('Status'));
            $("#Status").addClass("col-md-5");
            $("#VerifyErrCode").addClass("col-md-5").attr("style", "margin-left:10px");
            $("#VerifyErrCode").show();
        }

        ///指派介入快捷查询
        $("#AssignInterveneSearch").click(function () {
            $("#CardNo").val("");
            $("#Mobile").val("");
            $("#Status").val("");
            $("#Status").removeClass("col-md-5");
            $("#VerifyErrCode").val("");
            $("#VerifyErrCode").hide();
            $("#ApplyTimeStart").val($("#hidApplyTimeStart").val());
            $("#ApplyTimeEnd").val($("#hidApplyTimeEnd").val());
            $("#TradeTimeStart").val("");
            $("#TradeTimeEnd").val("");
            $("#ApprovedTimeStart").val("");
            $("#ApprovedTimeEnd").val("");
            $("#IsAssignOrIntervene").val("true");
            $("#Approver").val("");

            searchData();
        });

        //批量驳回
        $("#btnBatchReason").click(function () {
            var items = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked");
            if (items.size() == 0) {
                $("#divNoDataTip").modal('show');
                return;
            }
            var idList = [];
            for (var i = 0; i < items.length; i++) {
                idList.push($(items[i]).val());
            }

            $('#btnBatchReason').attr("disabled", "disabled");
            if (formReason.validate().form()) {
                reBatchRejectSubmit(idList);
            }
            $('#btnBatchReason').removeAttr("disabled");
        });

        ///快捷驳回Tr选中点击事件
        $("tr[name='selFastReply']").bind("click", function () {
            var value = $("#Reason").val() + "" + $(this).attr("data-Content");
            $("#Reason").val(value);

            $("#Reason").blur();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showExport = showExport;
            window.reSubmit = reSubmit;
            window.initCheckBoxAction = initCheckBoxAction;
            window.checkAll = checkAll;
            window.submitIntervene = submitIntervene;
            window.submitReceiptVerifyReset = submitReceiptVerifyReset;
            window.showRVApproveActionLog = showRVApproveActionLog;
        },
        searchData: searchData
    };
}();