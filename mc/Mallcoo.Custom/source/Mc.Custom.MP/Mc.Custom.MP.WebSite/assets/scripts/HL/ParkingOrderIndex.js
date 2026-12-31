var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "OrderNo=" + $('#OrderNo').val().trim();
        rqData += "&UserName=" + $('#UserName').val().trim();
        rqData += "&CardNo=" + $('#CardNo').val();
        rqData += "&Mobile=" + $('#Mobile').val();
        rqData += "&ParkingNo=" + $('#ParkingNo').val();
        rqData += "&OrderStatus=" + $('#OrderStatus').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({ 
            type: "POST",
            data: rqData,
            url: "/HL/ParkingOrderList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
        return false;
    }

    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });


        $('#SetOperatorModal').on('show.bs.modal', function (obj) {
            $.ajax({
                type: "POST",
                data: { mallid: $("#MallID").val(), selected:true},
                url: "/HL/ParkingOperatorList",
                success: function (res) {
                    $("#table").html(res);
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        });


        $("#btnokSetOperator").click(function () {
            let Operatorid = null;
            let OperatorName = null;
            $.each($("#table").find("input[type='radio']"), function (index, ele) {
                if ($(ele).attr("checked")) {
                    Operatorid = $(ele).val()
                    OperatorName = $(ele).data("nickname")
                }
            })
            if (!Operatorid) {
                App.showTips('请选择操作员!');
            }
            if (confirm("确定给选中的订单指派给" + OperatorName+"嘛？")) {

                orderids = []
                $.each($("#parkingOrders tbody tr"), function (index, ele) {
                    orderids.push($(ele).data("datasource").ID)
                });
                if (orderids.length == 0) {
                    App.showTips('未选择订单!');
                }
                $.ajax({
                    type: "POST",
                    data: { mallid: $("#MallID").val(), Operatorid: Operatorid, orderids: orderids },
                    url: "/HL/SetOperatorOfParkingOrder",
                    success: function (res) {
                        if (res.success) {
                            App.showTips('指派成功!');
                            $('#SetOperatorModal').modal('hide')
                            searchData()
                        } else {
                            App.showTips(res.message);
                        }
                    },
                    error: function (res) {
                        App.showTips('处理失败，请重试!');
                    }
                });
            }
        });


        $("#btndownload").click(function () {
            var rqData = "OrderNo=" + $('#OrderNo').val().trim();
            rqData += "&UserName=" + $('#UserName').val().trim();
            rqData += "&CardNo=" + $('#CardNo').val();
            rqData += "&Mobile=" + $('#Mobile').val();
            rqData += "&ParkingNo=" + $('#ParkingNo').val();
            rqData += "&OrderStatus=" + $('#OrderStatus').val();
            rqData += "&mallId=" + $('#MallID').val();
            window.open("/HL/ParkingOrderExport?" + rqData)
        });

    }     
    var RowClick = function (then) {
        if ($(then).find("input[type='checkbox']").attr("checked")) {
            $(then).find("input[type='checkbox']").removeAttr("checked")
        } else {
            $(then).find("input[type='checkbox']").attr("checked", "checked")
        }
    }
    var CheckAll = function (then) {
        $.each($("tr td input[type='checkbox']"), function (index, ele) {
            if ($(then).attr("checked")) {
                $(ele).attr("checked", $(then).attr("checked"));
            } else {
                $(ele).removeAttr("checked");
            }
        })
       
    }
    var SetOperator = function (then, ev) {
        var ev = ev || event;
        ev.cancelBubble = true;
        $(then).parents("tr").find("td input[type='checkbox']").attr("checked", "checked")

        $('#SetOperatorModal').modal('show')
    }

    var LockOrder = function (orderID) {

        if (confirm("确定要将订单编号为" + orderID + "的工单操作结单嘛？")) {
            $.ajax({
                type: "POST",
                data: { mallid: $("#MallID").val(), OrderNo: orderID },
                url: "/HL/LockParkingOrder",
                success: function (res) {
                    if (res.success) {
                        App.showTips('结单成功!');
                        searchData()
                    } else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.showTips('处理失败，请重试!');
                }
            });
        }

    }

    var lookLog = function (then, ev) {
        var ev = ev || event;
        ev.cancelBubble = true;
        let logs = $(then).parents("tr").data("datasource").Log
        html = "";
        for (let i = 0; i < logs.length; i++) {
            html += `<span>${logs[i].txtProduceTime + logs[i].txtProduceMenberType}[${logs[i].ProduceMenberName}]${logs[i].Explain}，订单状态更改为：${logs[i].txtOrderStatus}</span><br/>`;
        }
        $("#LogsInfo").html(html)
        $("#LookLogModal").modal('show')
    }


    var lookAppraise = function (content, time) {
        var html = `<span>评价时间：${time}</span><br/>`;
        html += `<span>评价内容：${content}</span><br/>`;
        $("#AppraiseInfo").html(html)
        $("#LookAppraiseModal").modal('show')
    }


    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        RowClick: RowClick,
        CheckAll: CheckAll,
        SetOperator: SetOperator,
        LockOrder: LockOrder,
        lookLog: lookLog,
        lookAppraise: lookAppraise
    };
}();