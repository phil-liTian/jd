var List = function () {

    var getting = false;

    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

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
        var timeDiff = endDateTime.getTime() - startDateTime.getTime();
        var yearsDiff = timeDiff / (1000 * 60 * 60 * 24 * 366);
        if (yearsDiff >= 1) {
            $("#divMsg").html("查询订单创建时间间隔不能超过一年");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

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
                    StartCreateTime: $("#startCreateTime").val(),
                    EndCreateTime: $("#endCreateTime").val(),
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PaymentOrders/CombineOrderListView"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        var dataList = res.d.List || [];
                        var appAccountList = res.d.AppAccountList || [];
                        var channelInfoList = res.d.ChannelInfoList || [];
                        dataList.forEach(function (item) {
                            var appEntity = appAccountList.find(function (x) { return x.ID == item.PayTarget; });
                            item.AppAccountName = appEntity ? appEntity.Name : '';
                            var channelInfo = channelInfoList.find(function (x) { return x.EnumValue == item.Channel; });
                            item.PayChannelName = channelInfo ? channelInfo.DetailName : '';
                        });

                        var data = {
                            dataList: dataList
                        };
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'divList',
                            templateId: 'b-template',
                            data: data
                        });
                        $("#pager").mcPager({
                            pageIndex: pageIndex,
                            pageSize: App.PageSize,
                            totalPageCount: res.d.TotalCount || res.d.totalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.getlist({0})"
                        });
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    getting = false;
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    getting = false;
                }
            });
        }
        else {
            getting = false;
        }
    }

    var dataExport = function () {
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
                    StartCreateTime: $("#startCreateTime").val(),
                    EndCreateTime: $("#endCreateTime").val(),
                }
            }

            $.ajax({
                type: "POST",
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PaymentOrders/CombineOrderExport"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    App.unblockUI(pageContent);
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
                    "format": "YYYY-MM-DD HH:mm:ss",
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm:ss'));
                $("#" + inputId).val(start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + end.format('YYYY-MM-DD HH:mm:ss'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
        }
    }

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));
        timer.initTimer("time", "startCreateTime", "endCreateTime");
        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            dataExport();
        });
        $("#clearTime").click(function () {
            $("#endPaymentTime").val('');
            $("#startPaymentTime").val('');
        });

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
