//定义SKU的验证配置
$.validator.addMethod("cNumber", $.validator.methods.number, "此项应为数字");
$.validator.addClassRules("cNumber", { cNumber: true });
var Order = function () {
    //获取分页列表
    var _pageIndex = 1;
    var isPCL = 0;
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        _pageIndex = postData.PageIndex;
        var _url = "/Order/OrdersForShop";
        if (isPcl == 1) {
            _url = "/Order/OrdersForPCL";
        }
        if (isGroup) {
            _url = "/PCL/Order/OrdersForGroup";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange(_url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    var getDateFormat = function (nTime) {
        var format = "";
        format += nTime.getFullYear() + "-";
        format += (nTime.getMonth() + 1) < 10 ? "0" + (nTime.getMonth() + 1) : (nTime.getMonth() + 1);
        format += "-";
        format += nTime.getDate() < 10 ? "0" + (nTime.getDate()) : (nTime.getDate());
        format += " ";
        format += nTime.getHours() < 10 ? "0" + (nTime.getHours()) : (nTime.getHours());
        format += ":";
        format += nTime.getMinutes() < 10 ? "0" + (nTime.getMinutes()) : (nTime.getMinutes());
        format += ":";
        format += nTime.getSeconds() < 10 ? "0" + (nTime.getSeconds()) : (nTime.getSeconds());

        return format;
    }

    //加载数据
    var handleOrder = function () {
        $("#btnSearch").click(function () {
            getOrderList(1);
        });

        var flag = false;
        $("#btnSend").click(function () {
            if (sendType == 1) {
                sendByOnline();
                return;
            }
            if (flag == false) {
                flag = true;

                var ExpressList = [];

                for (var i = 0; i < 5; i++) {

                    var expressCompanyID = $("#expresscompanyid_" + i).val();
                    var expressCompanyNumber = $("#expressnumber_" + i).val();

                    if (expressCompanyID == "0" && expressCompanyNumber != "") {
                        App.showTips('请选择对应快递公司信息', 2500);
                        flag = false;
                        return false;
                    }
                    else if (expressCompanyNumber == "" && expressCompanyID != "0") {
                        App.showTips('请填写对应快递单号信息', 2500);
                        flag = false;
                        return false;
                    }

                    if (expressCompanyID != "0" && expressCompanyNumber != "") {
                        var OrderSendItem = {
                            ExpressCompanyID: expressCompanyID,
                            ExpressNumber: expressCompanyNumber,
                        };
                        ExpressList.push(OrderSendItem);
                    }
                }

                if (ExpressList.length == 0) {
                    App.showTips('请至少填写一个快递单号信息', 2500);
                    flag = false;
                    return false;
                }

                var data = $("#fahuoform").ToMVCData();
                data.ExpressList = ExpressList;
                data.MallID = $("#FaHuoMallId").val();
                data.groupId = groupId;
                var url = "/Order/Send";
                if (isPcl == 1) {
                    url = "/Order/PCLSend"
                }
                if (isGroup) {
                    url = "/PCL/Order/GroupSend"
                }
                $.ajax({
                    type: "POST",
                    data: data,
                    url: urlChange(url),
                    success: function (res) {
                        if (res.AlertMessage) {
                            flag = false;
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            if (res != null && res != "") {
                                $("#ExpressNumber").val("");
                                $('#fahuo').modal('hide');
                                flag = false;
                                App.showTips("保存成功", 2500, function () {
                                    Order.getOrderList(_pageIndex);
                                });
                            }
                        }
                    },
                    error: function (res) {
                        flag = false;
                        App.showTips("保存失败，请重试!");
                    },
                });
            }
        });

        $("#btnJDSend").click(function () {
            if (flag == false) {
                flag = true;
                var data = $("#jdfahuoform").ToMVCData();

                if (new Date($("#PickUpStartTime").val()) >= new Date($("#PickUpEndTime").val())) {
                    App.showTips("预约提货时间结束小于预约提货时间开始！");
                    flag = false;
                    return false;
                }
                else if (new Date($("#PickUpEndTime").val()) >= new Date($("#ExpectFinishTime").val())) {
                    App.showTips("期望送达时间小于预约提货时间结束！");
                    flag = false;
                    return false;
                }

                data.mallId = mallId;
                $.ajax({
                    type: "POST",
                    data: data,
                    url: urlChange("/Order/JDSend"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            flag = false;
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            if (res != null && res != "") {
                                $('#jdfahuo').modal('hide');
                                flag = false;
                                App.showTips("京东速配提交成功", 2500, function () {
                                    Order.getOrderList(_pageIndex);
                                });
                            }
                        }
                    },
                    error: function (res) {
                        flag = false;
                        App.showTips("京东速配提交，请重试!");
                    },
                });
            }
        });

        $("#btnSaveNote").click(function () {
            if (flag == false) {
                flag = true;

                var data = $("#orderNoteform").ToMVCData();
                var _url = "/Order/AddOrUpdateOrderNote";
                if (isPcl == 1) {
                    _url = "/Order/AddOrUpdateOrderNoteForPCL";
                }
                data.mallId = mallId;
                $.ajax({
                    type: "POST",
                    data: data,
                    url: urlChange(_url),
                    success: function (res) {
                        if (res.AlertMessage) {
                            flag = false;
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            if (res != null && res != "") {
                                $("#OrderNote").val("");
                                $("#OrderNoteOrderId").val(0);
                                $('#orderNote').modal('hide');
                                flag = false;
                                App.showTips("保存成功", 2500, function () {
                                    Order.getOrderList(_pageIndex);
                                });
                            }
                        }
                    },
                    error: function (res) {
                        flag = false;
                        App.showTips("保存失败，请重试!");
                    },
                });
            }
        });

        $('#MallIDs').on('change', function () {
            var mallID = $("#MallIDs").val();
            $("#MallID").val(mallID);
            $("#ShopID").val(0);
            $('#ShopIDs').attr("disabled", "disabled");
            if (mallID > 0) {
                $('#ShopIDs').empty();
                $('#ShopIDs').html("<option value='0'>全部</option>");
                $.ajax({
                    type: "POST",
                    data: {
                        MallId: mallID
                    },
                    url: urlChange("/Order/GetShops"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        } else {
                            if (res != null && res.model != "") {
                                for (var i = 0; i < res.model.length; i++) {
                                    $('#ShopIDs').append("<option value=" +
                                        res.model[i].ID +
                                        ">" +
                                        res.model[i].Name +
                                        "</option>");
                                }
                                $("#ShopIDs").removeAttr("disabled");
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips("保存失败，请重试!");
                    }
                });
            } else {
                $('#ShopIDs').attr("disabled", "disabled");
            }
        });

        $('#ShopIDs').on('change',
            function () {
                var shopID = $("#ShopIDs").val();
                $("#ShopID").val(shopID);
            });

        //导出订单信息
        $("#btnExport").click(function () {
            exportOrderList();
        });

        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });


        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#PayStartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#PayEndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#SBDTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $('#SBDTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $('#ReceiptTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#ReceiptTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
        var date = new Date();     //1. js获取当前时间
        var min = date.getMinutes();  //2. 获取当前分钟
        date.setMinutes(min + 30);
        $('#preTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            startView: 2,
            minView: 0,
            forceParse: 0,
            startDate: date,
        });

        laydate.render({
            elem: '#PickUpStartTime',
            type: 'datetime',
            min: getDateFormat(new Date())
        });

        laydate.render({
            elem: '#PickUpEndTime',
            type: 'datetime',
            min: getDateFormat(new Date())
        });

        //laydate.render({
        //    elem: '#ExpectFinishTime',
        //    type: 'datetime',
        //    min: getDateFormat(new Date())
        //});

        //手动添加数据
        $("#a_Expresss_Add").click(function () {
            ManualAdd();
        });
    }


    var flag = true;
    var accept = function (orderId) {
        if (flag) {
            flag = false;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var url = "/Order/Accept";
            if (isPcl == 1) {
                url = "/Order/AcceptPCL"
            }
            if (isGroup) {
                url = "/PCL/Order/AcceptGroup?mgroupId=" + groupId
            }
            $.ajax({
                type: "POST",
                data: {
                    orderId: orderId,
                    mallID: mallId,
                },
                url: urlChange(url),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    }
                    flag = true;
                    getOrderList(_pageIndex);
                },
                error: function (res) {
                    flag = true;
                }
            });
        }
    }

    var flag = true;
    var retry3TPPay = function (orderId) {
        if (flag) {
            flag = false;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {
                    orderId: orderId
                },
                url: urlChange("/Order/Retry3TPPay"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    }
                    flag = true;
                    getOrderList(_pageIndex);
                },
                error: function (res) {
                    flag = true;
                }
            });
        }
    }

    var retrySendCoupon = function (orderId) {
        if (flag) {
            flag = false;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: {
                    orderId: orderId
                },
                url: urlChange("/Order/RetrySendCoupon"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    }
                    flag = true;
                    getOrderList(_pageIndex);
                },
                error: function (res) {
                    flag = true;
                }
            });
        }
    }

    var getCouponDetailList = function (orderId) {

        $("#CouponDetailModelOrderID").val(orderId);

        var url = "/Order/GetCouponDetailList";
        if (isPcl == 1) {
            url = "/Order/GetCouponDetailListPCL";
        }
        $.ajax({
            type: "POST",
            timeout: 2000,
            data: { orderID: orderId, mallId: mallId },
            url: url,
            success: function (res) {
                $("#CouponDetailList").html("");
                if (res.success) {

                    if (res.model.CouponOrderDetails.length <= 0) {
                        $("#CouponDetailList").html('<tr><td colspan = "99" style = "text-align: center;" >暂无数据</td ></tr >');
                        return;
                    }
                    var html_Sec1 = '';
                    if (res.model.OrderType == 4) {
                        $(".coupon_temp").hide();
                    } else {
                        $(".coupon_temp").show();
                    }
                    //循环加载列表
                    $(res.model.CouponOrderDetails).each(function (index, item) {

                        var productName = item.ProductName.length > 60 ? item.ProductName.substring(0, 60) + "..." : item.ProductName;
                        html_Sec1 = '<tr><td  style="white-space:break-spaces" title="' + item.ProductName + '"> ' + productName + '</td>';
                        html_Sec1 += '<td>' + item.SpecName + '</td>';
                        if (res.model.OrderType != 4) {
                            html_Sec1 += '<td>' + item.CVRName + '</td>';
                            html_Sec1 += '<td>' + item.CVRNo + '</td>';
                        }
                        html_Sec1 += '<td>' + item.VCode + '</td>';
                        html_Sec1 += '<td>' + item.CODetailStatusName + '</td>';
                        if (res.model.OrderType != 4) {
                            html_Sec1 += '<td>' + (item.CODetailStatus == 2 ? item.SendFailMsg : "") + '</td>';
                        }
                        html_Sec1 += '</tr>';

                        $("#CouponDetailList").append(html_Sec1);
                    });
                }
                else {
                    $("#CouponDetailList").html('<tr><td colspan = "99" style = "text-align: center;" >查询失败，请重试</td ></tr >');
                }
            },
            error: function (res) {
                App.showTips("操作失败");
            }
        });
    }


    //取消京东速配订单
    var cancelJDSendOrder = function (orderId, msg) {
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        JDFahuoOrderId: orderId,
                        MallID: mallId
                    },
                    url: urlChange("/Order/JDSendCancel"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("取消京东速配单成功", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });
    }

    var informUserToReturn = function (orderId, msg) {
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                var url = "/Order/InformUserToReturn";
                if (isPcl == 1) {
                    url = "/Order/InformUserToReturnPCL";
                }
                if (isGroup) {
                    url = "/PCL/Order/InformUserToReturnGroup?mgroupId=" + groupId
                }
                $.ajax({
                    type: "POST",
                    data: {
                        orderId: orderId,
                        MallID: mallId,
                        mgroupId: groupId
                    },
                    url: urlChange(url),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("请联系用户发起线上退款", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });
    }

    //用于开普勒订单MQ接受失败后的异常处理，一键将订单置已发货状态
    var jdcptManulSend = function (orderId, msg) {
        App.showConfirm({
            msg: msg, yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        orderId: orderId
                    },
                    url: urlChange("/Order/JDCPTManulSend"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("已更新该订单为已发货状态", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });
    }

    var InboundOrder = function (orderId) {
        App.showConfirm({
            msg: "用户已拒收，确定已收到货，并通知用户申请退款(不含运费)吗？", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        orderId: orderId
                    },
                    url: urlChange("/Order/InboundOrder"),
                    success: function (res) {
                        if (res.AlertMessage) {
                            App.showTips(res.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("请联系用户发起线上退款(不退运费)", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });
    }

    //手动退款
    var refundByHand = function (orderId) {
        $("#inputOrderID").val(orderId);
        $("#txtRefundReason").val("");
        $("#div_orderRefundByHand").modal("show");
    }
    var confirmRefundByHand = function () {
        var reason = $("#txtRefundReason").val();
        var orderId = $("#inputOrderID").val();
        if (!reason) {
            App.showTips("请输入退款说明");
            return;
        }
        var postData = {
            orderId: orderId,
            refundReason: reason
        }
        App.showConfirm({
            msg: "是否确认退款？", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: urlChange("/ReturnOrder/JDOrderRefundByHand"),
                    success: function (res) {
                        if (res.Code != 1) {
                            App.showTips(res.Message, 2500);
                        } else {
                            App.showTips("操作成功", 2500);
                            getOrderList(_pageIndex);
                        }

                        $("#div_orderRefundByHand").modal("hide");
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });

    }

    var isOperate = false;
    //京东速配单 转成普通物流订单
    var JDSendToOrdinary = function (orderId) {
        $("#jdTransformOrderId").val(orderId);
        $("#jdTransform").modal("show")
    }
    var JDSendToOrdinarySubmit = function () {
        if (isOperate) {
            App.showTips(" 正在处理中")
            return;
        }
        var data = {
            orderId: $("#jdTransformOrderId").val(),
            expressCompanyId: $("#txtExpresscompanyid").val(),
            expressNumber: $("#txtExpressNumber").val(),
        }
        if (!data.expressCompanyId) {
            App.showTips("请选择物流公司")
            return
        }

        if (!data.expressNumber) {
            App.showTips("请填写物流编号")
            return
        }
        data.mallId = mallId;
        isOperate = true;
        $.ajax({
            type: "POST",
            data: data,
            url: urlChange("/Order/JDSendToOrdinary"),
            success: function (res) {
                if (res.Code == 1) {
                    $("#jdTransform").modal("hide")
                    App.showTips("调整成功", 1500);
                    getOrderList(_pageIndex);
                }
                else {
                    App.showTips("调整失败：" + res.Message, 1500);
                }
                isOperate = false;

            },
            error: function (res) {
                isOperate = false;
            },
        });

    }

    var OrderAcceptBatch = function () {
        var orderIds = [];
        $.each($("#orderTableInfo tbody input[type='checkbox']:checked"), function (index, item) {
            orderIds.push($(item).data("id"));
        });
        if (orderIds.length == 0) {
            App.showTips("请选择需要处理的订单");
            return;
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        App.showConfirm({
            msg: "确认批量受理所选订单吗？", yesBtnShow: true, yesBtnCallback: function () {
                var rqData = {
                    mallID: $("#MallID").val(),//取mallID
                    orderIds: orderIds,//取所有选择的商品ID集合
                    shopID: $("#ShopID").val(),//取mallID
                    groupId: groupId
                };
                var url = "/Order/AcceptBatch";
                if (isGroup) {
                    url = "/PCL/Order/AcceptBatchForGroup";
                }
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: urlChange(url),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        getOrderList(_pageIndex);
                        App.showTips(res.Message, 4000);
                    },
                    error: function (res) {
                        App.showTips('批量受理失败，请重试!');
                    }
                });
            }, cancelBtnShow: true, cancelBtnCallback: function () {
                App.unblockUI(pageContent);
            }
        })
    }

    var OrderAcceptAll = function () {
        var pageContent = $('#divList');
        var postData = $("#form1").ToMVCData();
        App.blockUI(pageContent, false);
        App.showConfirm({
            msg: "确认一键受理已支付订单？仅针对当前筛选订单生效", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: urlChange("/Order/AcceptAll"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        getOrderList(_pageIndex);
                        App.showTips(res.Message, 4000);
                    },
                    error: function (res) {
                        App.showTips('批量受理失败，请重试!');
                    }
                });
            }, cancelBtnShow: true, cancelBtnCallback: function () {
                App.unblockUI(pageContent);
            }
        })
    }

    var changeSendType = function (type) {
        if (type == 1) {
            $("#sendByOnline").show();
            $("#sendByOffline").hide();
            $("#cl_online").addClass("active");
            $("#cl_offline").removeClass("active");
        } else {
            $("#sendByOnline").hide();
            $("#sendByOffline").show();
            $("#cl_offline").addClass("active");
            $("#cl_online").removeClass("active");

        }
        sendType = type;
    }



    // 线上发货
    var sendType = 1;//1  线上发货  2 自主发货
    var deliveryCompanyList = [];
    //var getConfigDelivery = function () {
    //    $.ajax({
    //        type: "POST",
    //        data: {},
    //        url: urlChange("/WxMiniExpressConfig/GetConfigDelivery?shopId=" + $("#ShopID").val()),
    //        success: function (res) {
    //            var str = "";
    //            deliveryCompanyList = res.Data || [];
    //            if (res.Code == 1) {
    //                for (var i = 0; i < res.Data.length; i++) {
    //                    var item = res.Data[i];
    //                    var checked = "";
    //                    if (i == 0) {
    //                        checked = "checked";
    //                    }
    //                    str += '<label class="radio-inline"> <input type="radio" name="deliveryId" ' + checked + '  onclick="Order.selectServiceType()" value="' + item.DeliveryId + '" > ' + item.DeliveryName + ' </label>';
    //                }
    //            }
    //            $("#deliveryCompany").html(str)
    //            selectServiceType();
    //        },
    //        error: function (res) {
    //            /*App.showTips('获取物流公司失败，请重试!');*/
    //        }
    //    });
    //}

    var selectServiceType = function () {
        var deliveryId = $("#deliveryCompany input[name='deliveryId']:checked").val();
        $("#serviceType").empty();
        for (var i = 0; i < deliveryCompanyList.length; i++) {
            if (deliveryCompanyList[i].DeliveryId == deliveryId) {
                for (var e = 0; e < deliveryCompanyList[i].ServiceTypeList.length; e++) {
                    var item = deliveryCompanyList[i].ServiceTypeList[e];
                    $("#serviceType").append('<option value="' + item.Type + '">' + item.Name + '</option>');
                }
                break;
            }
        }
        if (orderOnlieDelivery != null) {
            $("#serviceType").val(orderOnlieDelivery.ServiceType);
        }
    }
    var shopAddress = [];
    var getShopAddress = function () {
        $("#preAddress").empty();
        $.ajax({
            type: "POST",
            data: {},
            url: urlChange("/ShopAddress/GetShopAddressList?shopId=" + $("#ShopID").val() + "&mallId=" + $("#MallID").val()),
            success: function (res) {
                shopAddress = res.shopAddressList || [];
                for (var i = 0; i < shopAddress.length; i++) {
                    var item = shopAddress[i];
                    $("#preAddress").append('<option value="' + item.ID + '">' + item.Province + item.City + item.District + item.Address + '</option>');
                }
                setFormUser();
            },
            error: function (res) {
                /*App.showTips('获取物流公司失败，请重试!');*/
            }
        });
    }
    var setFormUser = function () {
        var val = $("#preAddress").val();
        $("#fromUser").val("");
        $("#fromMobile").val("");
        for (var i = 0; i < shopAddress.length; i++) {
            if (shopAddress[i].ID == val) {
                $("#fromUser").val(shopAddress[i].Contact);
                $("#fromMobile").val(shopAddress[i].Mobile);
                break;
            }
        }
    }

    var IsInsured = function () {
        var insured = $("input[name='insured']:checked").val() == 1;
        $("#InsuredPriceDiv").hide();
        if (insured) {
            $("#InsuredPriceDiv").show();
        }
    }

    var sendByOnline = function () {
        var data = $("#fahuoform").ToMVCData();
        data.mallId = $("#MallID").val();
        data.shopId = $("#ShopID").val();
        data.orderId = data.FaHuoOrderId;
        data.shopAddressID = data.preAddressId;

        data.insured = data.insured == 1;
        for (var i = 0; i < deliveryCompanyList.length; i++) {
            if (deliveryCompanyList[i].DeliveryId == data.deliveryId) {
                data.deliveryCompany = deliveryCompanyList[i].DeliveryName;
                for (var e = 0; e < deliveryCompanyList[i].ServiceTypeList.length; e++) {
                    if (data.serviceType == deliveryCompanyList[i].ServiceTypeList[e].Type) {
                        data.serviceName = deliveryCompanyList[i].ServiceTypeList[e].Name;
                        break;
                    }
                }
            }
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: urlChange("/Order/DeliveryOnline?shopId=" + $("#ShopID").val()),
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("发货成功");
                    getOrderList(_pageIndex);
                    $("#fahuo").modal("hide")
                } else {
                    App.showTips("发货失败:" + res.Message);
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    var flag_Delivery = false;
    var orderOnlieDelivery = null;
    var getOrderDelivery = function (mallId, shopId, orderId) {
        if (flag_Delivery) {
            return;
        }
        var data = {
            mallId,
            shopId,
            orderId
        }
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        flag_Delivery = true;
        $.ajax({
            type: "POST",
            data: data,
            url: urlChange("/Order/GetOrderOnlieDelivery"),
            success: function (res) {
                if (res.Code == 1) {
                    var str = "";
                    deliveryCompanyList = res.Data.WxDeliveryCompanyList || [];
                    orderOnlieDelivery = res.Data.OrderOnlieDelivery;
                    for (var i = 0; i < deliveryCompanyList.length; i++) {
                        var item = deliveryCompanyList[i];
                        var checked = "";
                        if (i == 0 && orderOnlieDelivery == null) {
                            checked = "checked";
                        } else if (orderOnlieDelivery != null && orderOnlieDelivery.DeliveryID == item.DeliveryId) {
                            checked = "checked";
                        }
                        str += '<label class="radio-inline"> <input type="radio" name="deliveryId" ' + checked + '  onclick="Order.selectServiceType()" value="' + item.DeliveryId + '" > ' + item.DeliveryName + ' </label>';
                    }
                    $("#deliveryCompany").html(str)
                    selectServiceType();
                    if (!res.Data.CanOnlineDelivery) {
                        changeSendType(2);
                        $(".express_tab").hide();
                    } else {
                        changeSendType(1);
                        $(".express_tab").show();
                    }
                    if (orderOnlieDelivery != null) {
                        $("#preAddress").val(orderOnlieDelivery.ShopAddressID);
                        setFormUser();
                        $("#preTime").val(formatSpecTime(orderOnlieDelivery.PreTime));
                        $("#fromUser").val(orderOnlieDelivery.FromUser);
                        $("#fromMobile").val(orderOnlieDelivery.FromMobile);
                        $("#pakages").val(orderOnlieDelivery.Pakages);
                        $("#weight").val(orderOnlieDelivery.Weight);
                        $("#length").val(orderOnlieDelivery.Length);
                        $("#width").val(orderOnlieDelivery.Width);
                        $("#height").val(orderOnlieDelivery.Height);
                        $("input[type='radio'][name='insured'][value='" + (orderOnlieDelivery.Insured ? 1 : 2) + "']").attr("checked", true)
                        $.uniform.update($(':radio[name="insured"]'))
                        IsInsured()
                        $("#insuredPrice").val(orderOnlieDelivery.InsuredPrice);

                    }
                } else {
                    changeSendType(2);
                }
                if (isPCL == 1) {
                    changeSendType(2);
                    $(".express_tab").hide();
                }
                $("#fahuo").modal("show");

                flag_Delivery = false;
                App.unblockUI(pageContent);
            },
            error: function (res) {
                flag_Delivery = false;
                App.unblockUI(pageContent);
            }
        });
    }

    var onlieDeliveryCancel = function (mallId, shopId, orderId) {
        if (flag_Delivery) {
            return;
        }
        flag_Delivery = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        App.showConfirm({
            msg: "确定取消线上叫快递？", yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "POST",
                    data: {},
                    url: urlChange("/Order/onlieDeliveryCancel" + "?mallId=" + mallId + "&shopId=" + shopId + "&orderId=" + orderId),
                    success: function (res) {
                        if (res.Code == 1) {
                            App.showTips("取消成功");
                            getOrderList(_pageIndex);

                        } else {
                            App.showTips("取消失败：" + res.Message);
                        }
                        flag_Delivery = false;
                        App.unblockUI(pageContent);
                    },
                    error: function (res) {
                        flag_Delivery = false;
                        App.unblockUI(pageContent);
                    }
                });
            }, cancelBtnShow: true
        });

    }
    // 线上发货

    ///抖音订单强制退
    var refundByForce = function (orderid, mallid) {
        App.showConfirm({
            msg: "<h4>确定为用户进行退款处理？</h4><br/><span style='color:red'>涉及退货处理时请确保已收到用户的退货，否则可能产生损失。当前退款处理仅针对超时撤销核销的订单生效</span>", yesBtnShow: true, yesBtnCallback: function () {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: {
                        OrderID: orderid,
                        MallID: mallid
                    },
                    url: urlChange("/ReturnOrder/RefundForceForTiktok"),
                    success: function (res) {
                        if (res.Code != 1) {
                            App.showTips(res.Message, 2500);
                            return;
                        }
                        else {
                            App.showTips("强制退款成功", 2500, function () {
                                getOrderList(_pageIndex);
                            });
                        }
                    },
                    error: function (res) {
                    },
                    complete: function (res) {
                        App.unblockUI(pageContent);
                    },
                });
            }, cancelBtnShow: true
        });
    }

    return {
        init: function (_isPCL) {
            isPCL = _isPCL;
            handleOrder();
            getOrderList(1);
            //window.ManualAdd = ManualAdd;
            /* getConfigDelivery();*/
            getShopAddress();

        },
        getOrderList: getOrderList,
        accept: accept,
        retry3TPPay: retry3TPPay,
        retrySendCoupon: retrySendCoupon,
        getCouponDetailList: getCouponDetailList,
        //DelField: DelField,
        informUserToReturn: informUserToReturn,
        jdcptManulSend: jdcptManulSend,
        InboundOrder: InboundOrder,
        cancelJDSendOrder: cancelJDSendOrder,
        refundByHand: refundByHand,
        confirmRefundByHand: confirmRefundByHand,
        JDSendToOrdinary: JDSendToOrdinary,
        JDSendToOrdinarySubmit: JDSendToOrdinarySubmit,
        OrderAcceptBatch: OrderAcceptBatch,
        OrderAcceptAll: OrderAcceptAll,
        selectServiceType: selectServiceType,
        getShopAddress: getShopAddress,
        IsInsured: IsInsured,
        sendByOnline: sendByOnline,
        changeSendType: changeSendType,
        getOrderDelivery: getOrderDelivery,
        onlieDeliveryCancel: onlieDeliveryCancel,
        setFormUser: setFormUser,
        refundByForce: refundByForce
    };

}();