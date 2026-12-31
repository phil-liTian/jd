var List = function () {
    //获取分页列表
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallId: Menu.mallID,
            InvoiceOrderNo: $("#InvoiceOrderNo").val(),
            BusinessOrderNo: $("#BusinessOrderNo").val(),
            BusinessType: $("#BusinessType").val(),
            Buyer: $("#Buyer").val(),
            RatNo: $("#RatNo").val(),
            InvoiceStatus: $("#InvoiceStatus").val(),
            OrderNo: $("#OrderNo").val(),
            jsFunc: "List.getOrderList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        
        var timeArea = $("#CreateTime").val();
        if (timeArea != "") {
            var times = timeArea.split("~");
            postData.StartTime = times[0];
            postData.EndTime = times[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Order/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {

            }
        });
    };

    var exportOrders = function () {
        var postData = {
            MallId: Menu.mallID,
            InvoiceOrderNo: $("#InvoiceOrderNo").val(),
            BusinessOrderNo: $("#BusinessOrderNo").val(),
            BusinessType: $("#BusinessType").val(),
            Buyer: $("#Buyer").val(),
            RatNo: $("#RatNo").val(),
            InvoiceStatus: $("#InvoiceStatus").val(),
            OrderNo: $("#OrderNo").val(),
        };
        var timeArea = $("#CreateTime").val();
        if (timeArea != "") {
            var times = timeArea.split("~");
            postData.StartTime = times[0];
            postData.EndTime = times[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Order/ExportOrders",
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message);
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {

            }
        });
    };

    var initList = function () {
        $('#CreateTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().add(-1, 'days').format('YYYY-MM-DD')],
                '近7天': [moment().add(-6, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-29, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '本月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
            },
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        });

        $('#CreateTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#CreateTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        window.onload = function () {
            if ($("#InvoiceOrderNo").val()) {
                $("#CreateTime").val("");
            }
            getOrderList();
        }

        $("#refreshOrders").click(function () {
            List.refreshMonthOrders();
        });
    };

    var showProjects = function (val) {
        var items = JSON.parse(val);
        var rowHtml = "";
        $.each(items, function (index, item) {
            rowHtml += "<tr>";
            rowHtml += "<td>" + item.spmc + "</td>";
            rowHtml += "<td>" + item.sl + "</td>";
            rowHtml += "<td>" + item.je + "</td>";
            rowHtml += "<td>" + item.se + "</td>";
            rowHtml += "</tr>";
        });
        $("#projectModal tbody").html(rowHtml);
        $("#projectModal").modal("show");
    }

    var showOrderList = function (val) {
        var items = JSON.parse(val);
        var rowHtml = "";
        $.each(items, function (index, item) {
            rowHtml += "<tr>";
            rowHtml += "<td>" + item.OrderNo + "</td>";
            rowHtml += "</tr>";
        });
        $("#orderListModel #ordertab tbody").html(rowHtml);
        $("#orderListModel").modal("show");
    }

    var showLogs = function (oid) {
        $.ajax({
            type: "POST",
            data: { oid: oid },
            url: "/Order/LogView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#logsModal .modal-body').html(res);
                    $("#logsModal").modal("show");
                }
            },
            error: function (res) {
            }
        });
    }

    var rejectOrder = function (oid) {
        $.ajax({
            type: "POST",
            data: {
                MallId: Menu.mallID,
                oid: oid
            },
            url: "/Order/Reject",
            success: function (res) {
                getOrderList($('.pagination.fl>li.active>a').html());
            },
            error: function (res) {
            }
        });
    };

    var refreshMonthOrders = function () {
        $.ajax({
            type: "POST",
            data: {
                mid: Menu.mallID
            },
            async: true,
            url: "/Order/RefreshMonthOrders",
            timeout: 3000,
            success: function (res) {
                if (res.Code === 1) {
                    List.getOrderList();
                    App.showTips(res.Meg);
                } else {
                    App.showTips(res.Meg);
                }
            },
            error: function (res) {
                App.showTips("请三分钟后刷新页面查看");
            }
        });

    };

    return {
        init: function () {
            initList();
           
        },
        getOrderList: getOrderList,
        showProjects: showProjects,
        showLogs: showLogs,
        rejectOrder: rejectOrder,
        refreshMonthOrders: refreshMonthOrders,
        showOrderList: showOrderList,
        exportOrders: exportOrders
    };

}();