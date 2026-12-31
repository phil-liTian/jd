var Detail = function () {
    var pageContent = $('.page-content');

    var updateMallPluginStatus = function (id) {
        $("#updateMPSModal").modal("show");
        var status = $("#mallPluginStatus").find("p").data("value");
        // 提示文案 1:启用 -2:禁用
        $("#mpsMessage").text(status == 2 ? "确认将此应用状态修改为”已禁用”" : "确认将此应用状态修改为”已启用”");
        $("#mpsRemark").val($("#mallPluginRemark").text());
        $("#mpsRemark").data("id", id);
        $("#mpsRemark").data("status", status == 2?-2:2);
    }

    var isRemark = function (value) {
        if (value=="")
        {
            return true;
        }
        var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
        return regex.test(value)}

    var mpsSubmit = function () {
        // 校验
        if (!isRemark($("#mpsRemark").val()))
        {
            App.showTips("备注只能输入汉字、数字、字母");
            return false;
        }

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mpid: $("#mpsRemark").data("id"), status: $("#mpsRemark").data("status"), remark: $("#mpsRemark").val() },
            async: false,
            url: "/MallPlugIn/UpdateMallPluginStatus",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.success) {
                    App.showTips("修改成功");
                    // 关闭弹框
                    $("#mallPluginStatus").find("p").data("value", $("#mpsRemark").data("status")).text($("#mpsRemark").data("status") == -2 ? "已禁用" : "已启用");
                    $("#mallPluginStatus").find("button").text($("#mpsRemark").data("status") == -2 ? "启用" : "禁用");
                    $("#mallPluginRemark").text($("#mpsRemark").val());
                    $("#updateMPSModal").modal("hide");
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


    var updateOrderAmount = function (oid) {
        $("#updateMPAModal").modal("show");
        // 金额
        $("#mpaAmuount").data("id", oid).val($("#serviceCyclePrice_"+oid).text());
        // 备注
        $("#mpaRemark").val($("#serviceCycleRemark_" + oid).text());
    }

    var mpaSubmit = function () {
        // 校验
        if (!isRemark($("#mpaRemark").val())) {
            App.showTips("备注只能输入汉字、数字、字母!");
            return false;
        }
        if (!App.isPrice($("#mpaAmuount").val())) {
            App.showTips("金额输入不合法!");
            return false;
        }
        
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { oid: $("#mpaAmuount").data("id"), amount: $("#mpaAmuount").val(), remark: $("#mpaRemark").val() },
            async: false,
            url: "/MallPlugIn/UpdateOrderAmount",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.success) {
                    App.showTips("修改成功");
                    // 关闭弹框
                    $("#serviceCyclePrice_" + $("#mpaAmuount").data("id")).text($("#mpaAmuount").val());
                    $("#serviceCycleRemark_" + $("#mpaAmuount").data("id")).text($("#mpaRemark").val());
                    $("#updateMPAModal").modal("hide");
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


    var updateOrderStatus = function (oid, type) {
        // 提示文案修改
        $("#mpcRemark").val($("#OrderStatusRemark_"+oid).val());
        $("#mpcRemark").data("id",oid);
        $("#mpcRemark").data("type",type);
        if (type == 1) {
           // $("#mpcRemarkDiv").hide();
            $("#mpcMessage").text("确认将此订单状态修改为已付款？");
        }
        else
        {
            //$("#mpcRemarkDiv").show();
            $("#mpcMessage").text("订单取消后不能撤回，是否确认取消？");
        }
        $("#updateMPCModal").modal("show");
        // type 1:确认付款 -2:取消订单

    }

    var mpcSubmit = function () {
        if (!isRemark($("#mpcRemark").val())) {
            App.showTips("备注只能输入汉字、数字、字母!");
            return false;
        }
        App.blockUI(pageContent, false);
        var paramData = { oid: $("#mpcRemark").data("id"), status: $("#mpcRemark").data("type"), remark: $("#mpcRemark").val() };
        $.ajax({
            type: "POST",
            data: paramData,
            url: "/MallPlugIn/UpdateOrderStatus",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.success) {
                    App.showTips("修改成功");
                    if (paramData.status == -2)
                    {
                        // 刷新
                        window.location.reload();
                    }
                    // 关闭弹框
                    $("#OrderStatusRemark_" + paramData.oid).val(paramData.remark);
                    $("#OrderStatusRemark_" + paramData.oid).siblings("p").text(paramData.status == 1 ? "已付款" : "已取消");
                    if (paramData.status == 1) {
                        $("#OrderStatusRemark_" + paramData.oid).siblings("button[data-type='pay']").remove(); //cancel
                    }
                    else
                    {
                        $("#OrderStatusRemark_" + paramData.oid).siblings("button[data-type='cancel']").remove(); //cancel
                    }
                   
                    $("#updateMPCModal").modal("hide");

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

    var addSettleStruct = function (oid, type) {
        // type 1 付款流水
        $("#addSettleStructModal").modal("show");
        $("#ASSSerialNo").data("id", oid);
        $("#ASSSerialNo").data("type", type);

        // 初始化
        $("#ASSSerialNo").val("");
        $("#ASSAmount").val(0);
        $("#ASSRemark").val("");

        $("#sssMessage").text(type==1?"付款":"结算");
    }

    var assSubmit = function () {
        if (!isRemark($("#ASSSerialNo").val())) {
            App.showTips("交易流水号只能输入汉字、数字、字母!");
            return false;
        }
        if (!isRemark($("#ASSRemark").val())) {
            App.showTips("备注只能输入汉字、数字、字母!");
            return false;
        }
        if (!App.isPrice($("#ASSAmount").val())) {
            App.showTips("金额输入不合法!");
            return false;
        }
        if(confirm("是否确认添加?")){
            App.blockUI(pageContent, false);
            var paramData = { oid: $("#ASSSerialNo").data("id"), opType: $("#ASSSerialNo").data("type"), serialNo: $("#ASSSerialNo").val(), amount: $("#ASSAmount").val(), remark: $("#ASSRemark").val() };
            $.ajax({
                type: "POST",
                data: paramData,
                url: "/MallPlugIn/AddSettleStruct",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res.success) {
                        App.showTips("添加成功");
                        $("#addSettleStructModal").modal("hide");
                        var rowTemplate = "<tr data-id='" + res.sid + "'><td><label>" + paramData.serialNo + "</label></td><td><label>金额（元）：" + paramData.amount + "</label></td><td><label>备注：" + paramData.remark + "</label></td><td><a class='btn default btn-xs blue' href='javascript:;'  onclick='Detail.removeAss(this)'><i class='icon-remove'></i>删除</a></td></tr>";
                        if (paramData.opType == 1)
                        {
                            $("#payList_" + paramData.oid).find("tbody").append(rowTemplate);
                        }
                        else
                        {
                            $("#settleList_" + paramData.oid).find("tbody").append(rowTemplate);
                        }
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
    }


    var updateSettleStatus = function (oid) {
        $("#updateMPSettleModal").data("id",oid);
        $("#updateMPSettleModal").modal("show");

    }

    var mposSubmit = function () {
        App.blockUI(pageContent, false);
        var paramData = { oid: $("#updateMPSettleModal").data("id") };
        $.ajax({
            type: "POST",
            data: paramData,
            url: "/MallPlugIn/UpdateSettleStatus",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.success) {
                    App.showTips("修改成功，请上传结算流水号");
                    // 关闭弹框
                    $("#SettlementStatus_" + paramData.oid).siblings("p").text("已结算");
                    $("#SettlementStatus_" + paramData.oid).remove();
                    $("#updateMPSettleModal").modal("hide");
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

    var updateContractNo = function (oid) {
        $("#updateContractNoModal").modal("show");
        // 原合同编号
        if ($("#contractNo_" + oid).text() == "--")
        {
            $("#srcContractNo").text("无");
        }
        else
        {
            $("#srcContractNo").text($("#contractNo_" + oid).text());
        }
        $("#newContractNo").data("id", oid);
        // 备注
        //$("#mpaRemark").val($("#serviceCycleRemark_" + oid).text());
    }

    var contractNoSubmit = function () {
        // 校验
        if (!isRemark($("#contractNoRemark").val())) {
            App.showTips("备注只能输入汉字、数字、字母!");
            return false;
        }
        if ($("#newContractNo").val() == "" || $("#newContractNo").val() == null) {
            App.showTips("未输入合同编号!");
            return false;
        }

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { oid: $("#newContractNo").data("id"), contractNo: $("#newContractNo").val(), remark: $("#contractNoRemark").val() },
            url: "/MallPlugIn/UpdateOrderContractNo",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res.success) {
                    App.showTips("修改成功");
                    $("#updateContractNoModal").modal("hide");
                    location.reload();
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
    
    var removeAss = function(target)
    {
        var opRow = $(target).closest("tr");
        var id = $("#ID").val();
        var type = $(opRow).closest("table").attr("id") == "settleList_" + id ? 2 : 1;
        if (confirm("是否确认删除?")) {
            var paramData = { oid: id, sid: $(opRow).data("id"), opType: type };
            $.ajax({
                type: "POST",
                data: paramData,
                url: "/MallPlugIn/RemoveSettleStruct",
                success: function (res) {

                    if (res != null && res.success) {
                        $(target).closest("tr").remove();
                    }
                    else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
        
    }

    return {
        init: function () {
           
        },
        // 修改商场应用状态
        updateMallPluginStatus: updateMallPluginStatus,
        mpsSubmit:mpsSubmit,
        // 修改订单金额
        updateOrderAmount: updateOrderAmount,
        mpaSubmit:mpaSubmit,
        // 修改订单状态
        updateOrderStatus: updateOrderStatus,
        mpcSubmit:mpcSubmit,
        // 添加付款/结算流水号
        addSettleStruct: addSettleStruct,
        assSubmit:assSubmit,
        // 修改结算状态
        updateSettleStatus: updateSettleStatus,
        mposSubmit: mposSubmit,
        updateContractNo: updateContractNo,
        contractNoSubmit: contractNoSubmit,
        removeAss: removeAss
    };
}();