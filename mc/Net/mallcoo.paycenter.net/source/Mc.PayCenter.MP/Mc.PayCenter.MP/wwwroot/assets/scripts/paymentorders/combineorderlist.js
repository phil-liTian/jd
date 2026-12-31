var List = function () {

    var getting = false;
    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startCreateTime").val();
        var endDate = $("#endCreateTime").val();
        if (startDate == "" || endDate == "") {
            $("#divMsg").html("订单创建时间不能为空");
            $("#divTipsForm").modal('show');
            return false;
        }

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }

        var startDateTime = new Date(startDate);
        var endDateTime = new Date(endDate);
        // 计算时间差（以毫秒为单位）
        var timeDiff = endDateTime.getTime() - startDateTime.getTime();
        // 将时间差转换为年数
        var yearsDiff = timeDiff / (1000 * 60 * 60 * 24 * 366);
        if (yearsDiff >= 1) {
            $("#divMsg").html("查询订单创建时间间隔不能超过一年");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    //查询
    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    ID: $("#txt_Id").val(),
                    CombineOrderNo: $("#txt_combineOrderNo").val(),
                    PayState: $("#sel_PayState").val(),
                    Channel: $("#sel_PayChannel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartCreateTime: $("#startCreateTime").val(),// == "" ? "" : $("#startPaymentTime").val() + " " + $("#startPaymentTime_HH").val(),
                    EndCreateTime: $("#endCreateTime").val(),// == "" ? "" : $("#endPaymentTime").val() + " " + $("#endPaymentTime_HH").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PaymentOrders/CombineOrderListView",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#divList').html(res);
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    getting = false;
                },
                error: function (res) {
                    //alert("获取列表失败");
                    getting = false;
                }
            });
        }
        else {
            getting = false;
        }
    }
    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            debugger;
            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    ID: $("#txt_Id").val(),
                    CombineOrderNo: $("#txt_combineOrderNo").val(),
                    PayState: $("#sel_PayState").val(),
                    Channel: $("#sel_PayChannel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartCreateTime: $("#startCreateTime").val(),//== "" ? "" : $("#startPaymentTime").val() + " " + $("#startPaymentTime_HH").val(),
                    EndCreateTime: $("#endCreateTime").val(),// == "" ? "" : $("#endPaymentTime").val() + " " + $("#endPaymentTime_HH").val()
                }
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PaymentOrders/CombineOrderExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "清除",
                    "format": "YYYY/MM/DD HH:mm",
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + endName + "]").val(end.format('YYYY/MM/DD HH:mm'));
                $("#" + inputId).val(start.format('YYYY/MM/DD HH:mm') + ' 至 ' + start.format('YYYY/MM/DD HH:mm'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY/MM/DD HH:mm') + ' 至 ' + picker.endDate.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
        }
    }


    //初始化
    var handForm = function () {

        Inputmask("hh:mm:ss").mask($(".inputmask"));
        timer.initTimer("time", "startCreateTime", "endCreateTime");
        //查询
        $("#btnSearch").click(function () {
            getlist();
        });

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });
        $("#clearTime").click(function () {
            $("#endPaymentTime").val('');
            $("#startPaymentTime").val('');
        });

        //复制支付中心合单号
        var combineOrderId = $.trim(App.getURLParameter("combineOrderId"));
        if (combineOrderId) {
            $("#txt_Id").val(combineOrderId);
        }
        getlist();
    }

    return {
        init: function () {
            handForm();
            window.inputmaskHMS = inputmaskHMS;

        },
        getlist: getlist
    }

}();