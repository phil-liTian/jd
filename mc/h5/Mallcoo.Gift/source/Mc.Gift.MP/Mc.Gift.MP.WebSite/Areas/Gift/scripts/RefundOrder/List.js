var refundOrderList = function () {

    var pageContent = $('#divList');
    var selectTab = 1;
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "refundOrderList.getList",
            keyWord: $("#Keyword").val() || "",
            mallID: Menu.mallID,
            refundNo: $("#refundNo").val(),
            giftPayType: $("#giftPayType").val(),
            status: $("#status").val() || "",
            mobile: $("#mobile").val() || "",
            orderNo: $("#orderNo").val() || "",
        };

        var timeArea = $("#TimeArea").val();
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                postData.startTime = $.trim(timeAreas[0]);
                postData.endTime = $.trim(timeAreas[1]);
            }
        }

        var refundTimeArea = $("#refundTimeArea").val();
        if (refundTimeArea != null) {
            var timeAreas = refundTimeArea.split('~');
            if (timeAreas.length == 2) {
                postData.refundStartTime = $.trim(timeAreas[0]);
                postData.refundEndTime = $.trim(timeAreas[1]);
            }
        }
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Gift/RefundOrder/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    pageContent.html(res);
                }
               // fixedTableColumn('', '', 6);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };






    var sortBy = "";
    var sortDirection = "";

    var handleForm = function () {
        $('.className-1').select2();
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
            },
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#TimeArea').val(moment().subtract(30, 'days')
            .format('YYYY-MM-DD') + '~' + moment().add(1, 'days').format('YYYY-MM-DD'));



        $('#refundTimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
            },
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#refundTimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#refundTimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    var recordExport = function () {
        var postData = {
            keyWord: $("#Keyword").val() || "",
            mallID: Menu.mallID,
            refundNo: $("#refundNo").val(),
            giftPayType: $("#giftPayType").val(),
            status: $("#status").val() || "",
            mobile: $("#mobile").val() || "",
            orderNo: $("#orderNo").val() || "",
        };

        var timeArea = $("#TimeArea").val();
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                postData.startTime = $.trim(timeAreas[0]);
                postData.endTime = $.trim(timeAreas[1]);
            }
        }

        var refundTimeArea = $("#refundTimeArea").val();
        if (refundTimeArea != null) {
            var timeAreas = refundTimeArea.split('~');
            if (timeAreas.length == 2) {
                postData.refundStartTime = $.trim(timeAreas[0]);
                postData.refundEndTime = $.trim(timeAreas[1]);
            }
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/RefundOrder/RecordExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('已成功加入下载列表', 1500, function () {
                        setTimeout(function () {
                            window.open(`${Menu.SiteDomain_MP}Export/ExportExcelList?mallID=${$("#MallID").val()}&groupID=6`);
                        }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //查看订单日志
    var showRecordListLog = function (elem) {
        var param = {
            rid: elem,
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/Gift/RefundOrder/LogView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#RecordLog").html(res);
                    $('#divRecordLog').modal('show');
                }
            },
            error: function (res) {
            }
        });


    }

    var refundStock = function (id) {
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { "rid": id },
            url: "/Gift/GiftExchangeRecord/refundStock",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    getList();
                }
                else {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var setTips = function (title, content, color) {
        $("#messageTips").find(".modal-title").text(title);
        if (typeof (color) != "undefined") {
            $("#contentTxt").css("color", color);
        }
        else {
            $("#contentTxt").css("color", "#000");
        }
        $("#contentTxt").text(content);
        $("#SendCouponF").hide();
        $("#ReduceBonusF").hide();
    }

    // 补发券
    var reSendCoupon = function (oid) {
        setTips("提示", "确认要补发券吗？");
        $("#contentTxt").data("oid", oid).data("optype", 4);// 补发券
        $("#messageTips").modal("show");
    }

    // 标记积分已退
    var returnedBonus = function (oid) {
        setTips("提示", "确认要标记为“已退积分”吗？");
        $("#contentTxt").data("oid", oid).data("optype", 3);// 标记为已退积分
        $("#messageTips").modal("show");
    }

    // 手动处理
    var commonDeal = function (oid, type) {
        // 0冻结 1启用 -1 删除
        var message ="";
        if (type == 1) {//标记已退积分
            message="确定标记已退"
        }
        if (type == 1) {
            msg = "请务必确认是否已退金额";
            setTips("手动处理", msg, "red");
            $("#ReduceBonusF").show();
            $("#contentTxt").data("oid", oid).data("optype", 1);// 扣积分超时处理
        }
        else if (type == 2) {
            msg = "请务必确认是否已扣券";
            setTips("手动处理", msg, "red");
            $("#SendCouponF").show();
            $("#contentTxt").data("oid", oid).data("optype", 2);// 发券超时处理
        }
        //$("#messageTips").modal("show");
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Gift/RefundOrder/UpdateRefundOrder",
                data: { MallID: Menu.mallID, ID: oid, type: type },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('操作成功');
                        getList(pageIndex);
                    }
                    else {
                        App.showTips(result.message || '操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var orderUpdate = function () {
        var oid = $("#contentTxt").data("oid");
        if (typeof (oid) == 'undefined' || oid == "") {
            App.showTips('请选择需要操作的订单！');
            return false;
        }
        var optype = $("#contentTxt").data("optype");
        var opval = 0;
        if (optype == 1) {
            opval = $("input[name='ReduceBonusF']:checked").val();
        }
        else {
            opval = $("input[name='SendCouponF']:checked").val();
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { "oid": oid, "optype": optype, "opval": opval },
            url: "/Gift/GiftOrder/UpdateGiftOrder",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#messageTips").modal("hide");
                    App.showTips('操作成功');
                    getList();
                }
                else {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var doShip = function (oid) {
        $('#ExpressCompany').val([""]).trigger('change');
        $("#TrackingNumber").val("");
        $("#expressTips").data("oid", oid).modal("show");
    }

    var doShipCommit = function () {
        var expressCode = $("#ExpressCompany").val();
        var expressName = $("#ExpressCompany").find("option:selected").text();
        var trackingNumber = $("#TrackingNumber").val();
        if ($.trim(expressCode) == "" || $.trim(trackingNumber) == "") {
            App.showTips('快递公司与运单号均为必填项！');
            return false;
        }
        var oid = $("#expressTips").data("oid");
        var data = { expressCode: expressCode, expressName: expressName, trackingNumber: trackingNumber, oid: oid };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: "/Gift/GiftOrder/confirmSend",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    $("#expressTips").modal("hide");
                    getList();
                }
                else {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    var showOrderItem = function (refundId, refundItemId) {
        var param = {
            refundId: refundId,
            mallId: Menu.mallID,
            refundItemId: refundItemId
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/Gift/RefundOrder/OrderItemView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#OrderItemView").html(res);
                    $('#divOrderItemView').modal('show');
                }
            },
            error: function (res) {
            }
        });
    }
    var doAuditReject = function () {
        var remark = $("#auditRemarks").val()
        var refundId = $("#auditRefundId").val()
        if (!remark) {
            App.showTips('请填写驳回原因');
            return
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallId: Menu.mallID, refundId: refundId, status: -1, operationDesc:remark },
            url: "/Gift/RefundOrder/AuditRefund",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#divAudit").modal("hide");
                    App.showTips('操作成功');
                    getList();
                }
                else {
                    App.showTips(res.message||"网络异常请稍后重试");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    var auditReject = function (id,expressType) {
        $("#auditRefundId").val(id)
        $("#auditRemarks").val("")
        $("#divAudit").modal("show");
    }
    var auditPass = function (id, expressType) {
        var message = ""
        if (expressType == 0) {
            message = "确认审核通过并为用户退款么?"
        } else if (expressType == 1) {
            message = "确定已收到用户退货并为用户处理退款么？请谨慎操作，否则可能造成损失。"
        } else {
        }
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { mallId: Menu.mallID, refundId: id, status: 1, operationDesc: "" },
                url: "/Gift/RefundOrder/AuditRefund",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功');
                        getList();
                    }
                    else {
                        App.showTips(res.message || "网络异常请稍后重试");
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    var selectOrderAll = function (obj)
    {
        var checked = $(obj).prop("checked")
        if (checked) {
            $("input[name=radGiftName]").prop("checked", true);
        } else {
            $("input[name=radGiftName]").prop("checked", false);
        }
    }
    var selectOrder = function (obj) {
        var checked = $(obj).prop("checked")
        if (!checked) {
            $("input[name=radGiftNameAll]").prop("checked", false);
        } else {
            $("input[name=radGiftName]").each(function () {
                if (!$(this).prop("checked")) {
                    checked = false
                }
            });
        }
        if (checked) {
            $("input[name=radGiftNameAll]").prop("checked", true);
        } else {
            $("input[name=radGiftNameAll]").prop("checked", false);
        }  
    }
    var batchAuditPass = function ()
    {
        var ids = [];
        $("input[name=radGiftName]").each(function () {
            if ($(this).prop("checked")) {
                ids.push($(this).val());
            }
        });
        if (ids.length <= 0) {
            App.showTips('请选择批量操作的退单！');
            return
        }
        if (confirm("确认审核通过并为用户退款么？如果订单已发货，请确保已收到用户退货?")) {
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { mallId: Menu.mallID, refundIds: ids, status: 1, operationDesc: "" },
                url: "/Gift/RefundOrder/BatchAuditRefund",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功');
                        getList();
                    }
                    else {
                        App.showTips(res.message || "网络异常请稍后重试");
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    var batchAuditReject = function ()
    {
        var ids = [];
        $("input[name=radGiftName]").each(function () {
            if ($(this).prop("checked")) {
                ids.push($(this).val());
            }
        });
        if (ids.length <= 0) {
            App.showTips('请选择批量操作的退单！');
            return
        }
        $("#auditBatchRemarks").val("")
        $("#divBatchAudit").modal("show");

    }
    var doBatchAuditReject = function ()
    {
        var ids = [];
        $("input[name=radGiftName]").each(function () {
            if ($(this).prop("checked")) {
                ids.push($(this).val());
            }
        });
        if (ids.length <= 0) {
            App.showTips('请选择批量操作的退单！');
            return
        }
        var remark = $("#auditBatchRemarks").val()
        if (!remark) {
            App.showTips('请填写驳回原因');
            return
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallId: Menu.mallID, refundIds: ids, status: -1, operationDesc: remark },
            url: "/Gift/RefundOrder/BatchAuditRefund",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#divBatchAudit").modal("hide");
                    App.showTips('操作成功');
                    getList();
                }
                else {
                    App.showTips(res.message || "网络异常请稍后重试");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var markStatus = function (id) {
        $("#markRefundId").val(id);
        $("#markStatusRemarks").val("");
        $("#markRefundTime").val("")
        $("#divMarkStatus").modal("show");

    }

    var doMarkStatus = function () {
        var remark = $("#markStatusRemarks").val()
        var refundId = $("#markRefundId").val()
        var refundTime = $("#markRefundTime").val()
        if (!remark) {
            App.showTips('请填写手动方式');
            return
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallId: Menu.mallID, refundId: refundId, operationDesc: remark, refundTime: refundTime },
            url: "/Gift/RefundOrder/MarkStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#divMarkStatus").modal("hide");
                    App.showTips('操作成功');
                    getList();
                }
                else {
                    App.showTips(res.message || "网络异常请稍后重试");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    }
    return {
        init: function () {
            $(document).ajaxComplete(function () {
                $("[data-toggle='tooltip']").tooltip();
            });
            $('#markRefundTime').daterangepicker({
                "timePicker": true,
                "singleDatePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
               }
            );

            $('#markRefundTime').on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            });

            $('#markRefundTime').on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });
            handleForm();
            getList();
        },
        getList: getList,
        recordExport: recordExport,
        showRecordListLog: showRecordListLog,
        reSendCoupon: reSendCoupon,
        refundStock: refundStock,
        returnedBonus: returnedBonus,
        commonDeal: commonDeal,
        orderUpdate: orderUpdate,
        doShip: doShip,
        doShipCommit: doShipCommit,
        showOrderItem: showOrderItem,
        auditReject: auditReject,
        doAuditReject: doAuditReject,
        auditPass: auditPass,
        selectOrderAll: selectOrderAll,
        selectOrder: selectOrder,
        batchAuditPass: batchAuditPass,
        batchAuditReject: batchAuditReject,
        doBatchAuditReject: doBatchAuditReject,
        markStatus: markStatus,
        doMarkStatus:doMarkStatus
    };
}();