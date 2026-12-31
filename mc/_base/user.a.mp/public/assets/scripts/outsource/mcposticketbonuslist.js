var List = function () {
    var form = $('#formInfo');
    var formRank = $('#formRank');
    var formForceApprove = $('#formForceApprove');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var mallID = $('#MallID').val();
        var mobile = $("#Mobile").val().trim();
        if (mobile != null && mobile != undefined && mobile != "" && (mallID == null || mallID == "" || mallID == undefined)) {
            App.showTips("通过手机号搜索时,请先选中项目");
            return false;
        }

        if (mobile != null && mobile != undefined && mobile != "") {
            $("#ApplyTimeStart").val($("#hidMobileSearchStart").val());
            $("#ApplyTimeEnd").val($("#hidMobileSearchEnd").val());
        }

        var rqData = "status=" + $('#Status').val();
        rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&tradetimestart=" + $('#TradeTimeStart').val();
        rqData += "&tradetimeend=" + $('#TradeTimeEnd').val();
        rqData += "&approvedtimestart=" + $('#ApprovedTimeStart').val();
        rqData += "&approvedtimeend=" + $('#ApprovedTimeEnd').val();
        rqData += "&mid=" + mallID;
        rqData += "&isInvoiceAutomaticPass=" + $('#IsInvoiceAutomaticPass').val();
        rqData += "&errorOrderType=" + $('#ErrorOrderType').val();
        rqData += "&isAssignOrIntervene=" + $('#IsAssignOrIntervene').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent(mobile));
        rqData += "&receiptActionStatus=" + $("#ReceiptActionStatus").val();
        rqData += "&receiptSampleReVerifyStatus=" + $("#ReceiptSampleReVerifyStatus").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McPosTicketBonusListView?groupID=" + App.getQueryStringByName('groupID'),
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
                    // 权限控制
                    checkPermission(['McPosTicketBonusEdit'], document.getElementById('batch-ops'));
                    document.querySelectorAll('.force-approved-btn').forEach(function(el) {
                        checkPermission(['McRVForceApproved'], el);
                    });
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
                    //初始化Tooltips
                    App.handleTooltips();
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
    var reSubmit = function (obj, id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: "id=" + id,
            url: "/api/user/OutSource/DoMcPosTicketBonusReSubmit",
            success: function (res) {
                if (res.success == true) {
                    if (res.data != null && res.data != "") {
                        if (res.data.type == 1) {
                            $("#tr" + id).closest('tr').find('td:eq(0)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(9)').html('<span class="label label-sm label-warning" style="cursor:pointer">审核中</span>');
                            $("#tr" + id).closest('tr').find('td:eq(10)').html(res.data.ApproverTime);
                            $("#tr" + id).closest('tr').find('td:eq(11)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(12)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(13)').html("");
                            $(obj).closest('td').html("");
                        } else {
                            App.showTips("积分操作失败，" + res.data.Reason + "，此单已自动驳回。");
                            $("#tr" + id).closest('tr').find('td:eq(0)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(9)').html('<span class="label label-sm label-default" style="cursor:pointer">已驳回</span>');
                            $("#tr" + id).closest('tr').find('td:eq(10)').html(res.data.ApproverTime);
                            $("#tr" + id).closest('tr').find('td:eq(11)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(12)').html("");
                            $("#tr" + id).closest('tr').find('td:eq(13)').html("");
                            $(obj).closest('td').html('<a href="/a/user/OutSource/McPosTicketBonusDetail?id=' + id + '" target="_blank" class="btn default btn-xs black"><i class="icon-ok"></i>查看 </a>');
                        }
                    }
                    App.unblockUI(pageContent);
                    //window.location.reload();
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.Messagerr);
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
            url: "/api/user/OutSource/DoMcPosTicketBonusBatchReSubmit",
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
                    App.showTips(res.Messagerr);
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
        var checkItem = "table#posticketbonustable tbody tr td input[type='checkbox'][name='item']";
        $(checkItem).prop('checked', $(obj).prop('checked'));
        $("#reSubmitSize").text($(checkItem + ":checked").size());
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

            //驳回是否选择不同项目逻辑
            var isNotMall = false;
            var checkedMallID;
            $(checkItem + ":checked").each(function (i, value) {
                if (i == 0) {
                    checkedMallID = $(value).attr("Data-MallID");
                } else {
                    if (checkedMallID != $(value).attr("Data-MallID")) {
                        isNotMall = true;
                    }
                }
            });
            $("#CheckedRejectMallID").val(checkedMallID);
            //驳回是否选择不同项目逻辑判断
            if (isNotMall) {
                $("#btnBatchReject").attr("disabled", true);
                $("#btnBatchReject").unbind("click");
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

        var rqData = "mallID=" + $('#CheckedRejectMallID').val();
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/GetMcMallQuickReplyListByMallID",
            success: function (res) {
                App.unblockUI(pageContent);
                var trStr = "";
                if (res.data != null && res.data.length > 0) {
                    for (var i = 0; i < res.data.length; i++) {
                        var quickReply = res.data[i];
                        trStr += "<tr name='selFastReply' data-Content='" + quickReply.ReplyContent + "' style='cursor:pointer;'>";
                        trStr += "<td width ='20px;'><label class='radio-inline' style='margin-top:-20px;'><input type='radio' data-ReplyType='" + quickReply.ReplyType + "' class='form-control' name='rdReply' data-ReplyMaxType='" + quickReply.ReplyMaxType + "' value='" + quickReply.ReplyContent + "'/></label></td><td width='100px;' style='color:blue;'>" + quickReply.ReplyType + "</td>";
                        trStr += "<td title='" + quickReply.ReplyContent + "' class='esip-100' >" + quickReply.ReplyContent + "</td></tr>";
                    }
                } else {
                    trStr = '<tr><td colspan ="2" style = "text-align:center;" > 暂无数据</td></tr >';
                }

                $("#BatchReasonTable").html(trStr);
                //初始化radio控件
                $("input:radio").uniform();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });
        $("#BatchReasondiv").modal('show');

        $('#BatchReasondiv').on('shown.bs.modal', function () {
            // 在模态框完全显示后执行的代码
            $("#formReason").find('table tr[name="selFastReply"]').click(function (event) {
                var replyType = $(this).find('input:radio[name="rdReply"]').attr("data-ReplyType");
                var rVReplyMaxType = $(this).find('input:radio[name="rdReply"]').attr("data-ReplyMaxType");
                if (replyType == "不可积分模版小票" && rVReplyMaxType == "1") {
                    $('#btnReason').attr("disabled", "disabled");
                    $("#reasondiv").modal('hide');
                    $("#billTypediv").modal('show');
                }
            });
        });
    }

    //批量驳回提交
    var reBatchRejectSubmit = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        var RVReplyReason = $("input[type='radio'][name='rdReply']:checked").attr("data-ReplyType");
        var Reason = $("input[type='radio'][name='rdReply']:checked").val();
        var RVReplyMaxType = $("input[type='radio'][name='rdReply']:checked").attr("data-ReplyMaxType");

        var AuditBillType = 0;
        if (RVReplyReason == "不可积分模版小票" && RVReplyMaxType == "1") {
            AuditBillType = $("input[type='radio'][name='rdBillType']:checked").val();
        }

        $.ajax({
            type: "POST",
            data: { idList: id, rvReplyReason: RVReplyReason, reason: Reason, rvReplyMaxType: RVReplyMaxType, billType: AuditBillType },
            url: "/api/user/OutSource/DoMcPosTicketBonusBatchRejectSubmit",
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
                    $("#BatchReasondiv").modal('hide');
                    searchData();
                    //window.location.reload();
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.Messagerr);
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
        var mallID = $('#MallID').val();
        var mobile = $("#Mobile").val().trim();
        if (mobile != null && mobile != undefined && mobile != "" && (mallID == null || mallID == "" || mallID == undefined)) {
            App.showTips("通过手机号搜索时,请先选中项目");
            return false;
        }

        if (mobile != null && mobile != undefined && mobile != "") {
            $("#ApplyTimeStart").val($("#hidMobileSearchStart").val());
            $("#ApplyTimeEnd").val($("#hidMobileSearchEnd").val());
        }

        var rqData = "status=" + $('#Status').val();
        rqData += "&verifyErrCode=" + $('#VerifyErrCode').val();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&tradetimestart=" + $('#TradeTimeStart').val();
        rqData += "&tradetimeend=" + $('#TradeTimeEnd').val();
        rqData += "&approvedtimestart=" + $('#ApprovedTimeStart').val();
        rqData += "&approvedtimeend=" + $('#ApprovedTimeEnd').val();
        rqData += "&mid=" + mallID;
        rqData += "&isInvoiceAutomaticPass=" + $('#IsInvoiceAutomaticPass').val();
        rqData += "&errorOrderType=" + $('#ErrorOrderType').val();
        rqData += "&isAssignOrIntervene=" + $('#IsAssignOrIntervene').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent(mobile));
        rqData += "&receiptActionStatus=" + $("#ReceiptActionStatus").val();
        rqData += "&receiptSampleReVerifyStatus=" + $("#ReceiptSampleReVerifyStatus").val();
        rqData += "&exportCount=" + $(":radio[name='exportPosTicketCount']:checked").val();
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            //data: rqData,
            url: "/api/user/OutSource/ExportMcPosTicketBonusByCondition?" + rqData,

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
    //导出AI
    var showAIExport = function () {
        var mallID = $('#MallID').val();
        if (!mallID || mallID == null || mallID == "") {
            App.showTips("请先选择项目");
            return false;
        }
        var rqData = "mallId=" + $('#MallID').val().trim();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            //data: rqData,
            url: "/api/user/OutSource/ExporttMcPosTicketSelfDevAI?" + rqData,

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
    //导出抽样复审
    var showReVerifyExport = function () {
        var mallID = $('#MallID').val();
        if (!mallID || mallID == null || mallID == "") {
            App.showTips("请先选择项目");
            return false;
        }
        var rqData = "mallId=" + $('#MallID').val().trim();
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&exportCount=" + $(":radio[name='exportCountReVerify']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            //data: rqData,
            url: "/api/user/OutSource/ExporttMcPosTicketReVerify?" + rqData,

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
    //优先审核跳过
    var firstApproveJumpOver = function (id) {
        $("#divFirstApproveTip").modal('show');
        $("#btnConfirmFirstApprove").unbind().bind("click", function () {
            $.ajax({
                type: "POST",
                data: { id: id },
                url: "/api/user/OutSource/RVFirstApproveJumpOver",
                success: function (res) {
                    if (res.success == true) {
                        window.open("/a/user/OutSource/McPosTicketBonusErrorEdit?id=" + id + "&type=2");
                        window.location.reload();
                    } else {
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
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
                if (res.success) {
                    $('#ApproveLogList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    //显示强制通过拍照积分表单
    var showForceApprovedForm = function (obj, id) {
        formForceApprove.validate().resetForm();
        $("#ForcePosTicketBonusID").val(id);
        $("#ForceBonus").closest(".has-error").removeClass("has-error");
        $("#ForceBonus").val("");
        $("#divForceApprovedPosTicketBonus").modal('show');
    }

    // 判断浮点数value是否大于等于0
    jQuery.validator.addMethod("isFloatAndZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value >= 0;
    }, "请输入大于等于0的值");

    var handleForm = function () {

        var error = $('.alert-danger', formForceApprove);
        var success = $('.alert-success', formForceApprove);

        formForceApprove.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ForceBonus: {
                    required: true,
                    isFloatAndZero: true
                }
            },
            messages: {
                ForceBonus: {
                    required: "请输入积分数",
                    isFloatAndZero: "请输入大于等于0的值"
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
            //showExport();
            $("#divExportPosTicketForm").modal('show');
        });
        $('#btnExportPosTicketOK').click(function () {
            showExport();
        });
        $('#btnExportPosTicketCancel').click(function () {
            $("#divExportPosTicketForm").modal("hide");
        });

        $('#exportexcelSelfDevAI').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showAIExport();
        });

        $('#exportexcelReVerify').click(function () {
            $("#divExportReVerifyForm").modal('show');
        });
        $('#btnReVerifyOK').click(function () {
            showReVerifyExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportReVerifyForm").modal("hide");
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

        //强制通过拍照积分提交
        $("#btnConfirmForceApproved").click(function () {
            $('#btnConfirmForceApproved').attr("disabled", "disabled");
            if (formForceApprove.validate().form()) {
                var rqData = {
                    id: $("#ForcePosTicketBonusID").val(),
                    bonus: $("#ForceBonus").val()
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/user/OutSource/DoForceApprovedPosTicketBonus",
                    success: function (res) {
                        if (res != null) {
                            if (res.success) {
                                App.showTips('强制通过成功!', 2000, function () {
                                    searchData();
                                    $("#divForceApprovedPosTicketBonus").modal('hide');
                                    //window.location.reload();
                                });
                            } else {
                                App.showTips(res.Messagerr);
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips('操作失败，请重试!');
                    }
                });
            }
            $('#btnConfirmForceApproved').removeAttr("disabled");
        });

        //批量驳回提交
        $("#btnBatchReason").click(function () {
            $('#btnBatchReason').attr("disabled", "disabled");
            if (!$("input[type='radio'][name='rdReply']").is(":checked")) {
                App.showTips("请选择驳回理由！", 3000);
                $('#btnBatchReason').removeAttr("disabled");
                return;
            }
            var items = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked");
            var idList = [];
            for (var i = 0; i < items.length; i++) {
                idList.push($(items[i]).val());
            }
            reBatchRejectSubmit(idList);

            $('#btnBatchReason').removeAttr("disabled");
        });

        $("#btnReason").click(function () {
            $('#btnReason').attr("disabled", "disabled");
            if (!$("input[type='radio'][name='rdReply']").is(":checked")) {
                App.showTips("请选择驳回理由！", 3000);
                $('#btnReason').removeAttr("disabled");
                return;
            }

            postData(0);//单商户
            $('#btnReason').removeAttr("disabled");
        });

        //票据类型弹窗
        $("#btnBillTypeSure").click(function () {
            $('#btnBillTypeSure').attr("disabled", "disabled");
            if (!$("input[type='radio'][name='rdBillType']").is(":checked")) {
                App.showTips("请选择照片票据类型！", 3000);
                $('#btnBillTypeSure').removeAttr("disabled");
                return;
            }
            var items = $("table#posticketbonustable tbody tr td input[type='checkbox'][name='item']:checked");
            var idList = [];
            for (var i = 0; i < items.length; i++) {
                idList.push($(items[i]).val());
            }
            reBatchRejectSubmit(idList);
            $('#btnBillTypeSure').removeAttr("disabled");
        });

        //票据类型取消
        $("#btnBillTypeCancel").click(function () {
            $('#btnReason').removeAttr("disabled");
            $('input[type="radio"][name="rdReply"]:checked').parent().removeClass("checked");
            $('input[type="radio"][name="rdReply"]').removeAttr('checked');

            $('input[type="radio"][name="rdBillType"]:checked').parent().removeClass("checked");
            $('input[type="radio"][name="rdBillType"]').removeAttr('checked');
            $("#billTypediv").modal('hide');
        });



        if (App.getQueryStringByName('Status') != "") {
            $("#Status").val(App.getQueryStringByName('Status'));
            if (App.getQueryStringByName('Status') == "-2") {
                $("#Status").addClass("col-md-5");
                $("#VerifyErrCode").addClass("col-md-5").attr("style", "margin-left:10px");
                $("#VerifyErrCode").show();
            }
        }

        if (App.getQueryStringByName('ReceiptActionStatus') != "" && App.getQueryStringByName('ReceiptActionStatus') == "1") {
            $("#ReceiptActionStatus").val(App.getQueryStringByName('ReceiptActionStatus'));
            $("#ReceiptActionStatus").addClass("col-md-5");
            $("#ReceiptSampleReVerifyStatus").addClass("col-md-5").attr("style", "margin-left:10px");
            $("#ReceiptSampleReVerifyStatus").show();

            var appleTimes = moment().format("YYYY-MM-DD");
            $("#ApplyTimeStart").val(appleTimes);
            $("#ApplyTimeEnd").val(appleTimes);
        }

        if (App.getQueryStringByName('ErrorOrderType') != "" && App.getQueryStringByName('ErrorOrderType') == "1") {
            $("#ErrorOrderType").val(App.getQueryStringByName('ErrorOrderType'));
        }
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
            window.firstApproveJumpOver = firstApproveJumpOver;
            window.showRVApproveActionLog = showRVApproveActionLog;
            window.showForceApprovedForm = showForceApprovedForm;
            window.showAIExport = showAIExport;
            window.showReVerifyExport = showReVerifyExport;
        }
    };
}();