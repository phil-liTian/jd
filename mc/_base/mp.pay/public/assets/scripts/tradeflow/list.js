var List = function () {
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
        var startDate = $("#startTradeTime").val();
        var endDate = $("#endTradeTime").val();

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("交易结束时间必须大于交易开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    };

    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID: "",
                    PayOrderId: $("#txt_PayOrderId").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_TransactionId").val(),
                    StartTradeTime: $("#startTradeTime").val(),
                    EndTradeTime: $("#endTradeTime").val()
                }
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/TradeFlow/TradeFlowExport"),
                contentType: "application/json;charset=UTF-8",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function () {
                    App.unblockUI(pageContent);
                }
            });

        }
    };

    //查询列表
    var getlist = function (pageIndex) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                searchModel: {
                    MallID: $("#hidmallID").val(),
                    ID: "",
                    PayOrderId: $("#txt_PayOrderId").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_TransactionId").val(),
                    StartTradeTime: $("#startTradeTime").val(),
                    EndTradeTime: $("#endTradeTime").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/TradeFlow/ListView"),
                contentType: "application/json;charset=UTF-8",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        var list = res.d.List || [];
                        var appList = res.d.AppAccountList || [];
                        var channelList = res.d.ChannelInfoList || [];

                        for (var i = 0; i < list.length; i++) {
                            var item = list[i];
                            if (!item.PayChannelName) {
                                var ch = null;
                                for (var j = 0; j < channelList.length; j++) {
                                    if (channelList[j].EnumValue == item.PayChannel) {
                                        ch = channelList[j];
                                        break;
                                    }
                                }
                                item.PayChannelName = ch ? ch.DetailName : '';
                            }
                            if (!item.AppAccountName) {
                                var app = null;
                                for (var k = 0; k < appList.length; k++) {
                                    if (appList[k].ID == item.PayTarget) {
                                        app = appList[k];
                                        break;
                                    }
                                }
                                item.AppAccountName = app ? app.Name : '';
                            }
                        }

                        var data = {
                            dataList: list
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
                    } else {
                        $('#divList').html("暂无数据");
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    $('#divList').html("暂无数据");
                }
            });
        }

    };

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $("#startTradeTime").daterangepicker({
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
        $("#startTradeTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#startTradeTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        $("#endTradeTime").daterangepicker({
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
        $("#endTradeTime").on('apply.daterangepicker', function(ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $("#endTradeTime").on('cancel.daterangepicker', function() {
            $(this).val('');
        });

        ///点击查询
        $("#btnSearch").click(function () {
            getlist();
        });

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });

    };

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    };
}();