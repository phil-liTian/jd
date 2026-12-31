var List = function () {

    var declareDTime = function () {
        var startDate = $("#startRefundTime").val();
        var endDate = $("#endRefundTime").val();

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("退款结束时间必须大于退款开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    };

    var getlist = function (pageIndex) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID: $("#txt_RefundOrderId").val(),
                    RefundTradeNo: $("#txt_RefundTradeNo").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartRefundTime: $("#startRefundTime").val(),
                    EndRefundTime: $("#endRefundTime").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/RefundFlow/ListView"),
                contentType: "application/json;charset=UTF-8",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        var dataList = res.d.List || [];
                        var appListData = res.d.AppAccountList || [];
                        var payChannelDictData = res.d.ChannelInfoList || [];
                        dataList.forEach(function(item) {
                            var appAccountName = '';
                            if (appListData && appListData.length > 0) {
                                for (var j = 0; j < appListData.length; j++) {
                                    if (String(appListData[j].ID) === String(item.PayTarget)) {
                                        appAccountName = appListData[j].Name;
                                        break;
                                    }
                                }
                            }
                            item.AppAccountName = appAccountName;
                            var payChannelName = '';
                            if (payChannelDictData && payChannelDictData.length > 0) {
                                for (var k = 0; k < payChannelDictData.length; k++) {
                                    if (String(payChannelDictData[k].EnumValue) === String(item.PayChannel)) {
                                        payChannelName = payChannelDictData[k].DisplayName;
                                        break;
                                    }
                                }
                            }
                            item.PayChannelName = payChannelName;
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
                            pageIndex: pageIndex || 1,
                            pageSize: App.PageSize,
                            totalPageCount: res.d.TotalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.getlist({0})"
                        });
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#divList').html("暂无数据");
                }
            });
        }
    };

    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID: $("#txt_RefundOrderId").val(),
                    RefundTradeNo: $("#txt_RefundTradeNo").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartRefundTime: $("#startRefundTime").val(),
                    EndRefundTime: $("#endRefundTime").val()
                }
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/RefundFlow/RefundFlowExport"),
                contentType: "application/json;charset=UTF-8",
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
    };

    var handForm = function () {
        $("#startRefundTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#startRefundTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#startRefundTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        $("#endRefundTime").daterangepicker({
            singleDatePicker: true,
            timePicker: true,
            timePickerSeconds: true,
            timePicker24Hour: true,
            autoUpdateInput: false,
            startDate: moment().endOf('day'),
            locale: {
                format: 'YYYY-MM-DD HH:mm:ss',
                applyLabel: '确定',
                cancelLabel: '取消',
            }
        });
        $("#endRefundTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#endRefundTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            dataExport();
        });
    };

    return {
        init: function (initData) {
            initData = initData || {};
            appList = initData.appList || [];
            payChannelDict = initData.payChannelDict || [];
            handForm();
            getlist();
        },
        getlist: getlist
    };
}();
