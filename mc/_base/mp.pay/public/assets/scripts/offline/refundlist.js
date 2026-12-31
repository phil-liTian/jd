var List = function () {

    var getModel = function () {
        return {
            RefundId: $("#txt_Id").val(),
            RefundTranId: $("#txt_tranno").val(),
            OrderId: $("#txt_OrderId").val(),
            PosRefundId: $("#txt_posrefundid").val(),
            Status: $("#sel_status").val(),
            RefundType: $("#sel_refundmethod").val(),
            PosId: $("#txt_posid").val(),
            ShopId: $("#txt_shopid").val(),
            StartTime: $("#startTime").val(),
            EndTime: $("#endTime").val(),
            MallId: $("#mallId").val()
        };
    }

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            searchModel: getModel(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/PosOrder/RefundListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        dataList: res.d.List || []
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data
                    });
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                } else {
                    $('#divList').html("暂无数据");
                    $('#pager').html('');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $('#divList').html("暂无数据");
                $('#pager').html('');
            }
        });
    }

    var dataExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            searchModel: getModel()
        }

        $.ajax({
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PosOrder/RefundExport"),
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

    var handForm = function () {

        $('#txt_applytime').daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD HH:mm:ss"
            }
        }, function (start, end, label) {
            $("#startTime").val(start.format('YYYY-MM-DD HH:mm:ss'));
            $("#endTime").val(end.format('YYYY-MM-DD HH:mm:ss'));
        });
        $('#txt_applytime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            $("#startTime").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            $("#endTime").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#txt_applytime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $("#startTime").val('');
            $("#endTime").val('');
        });

        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            dataExport();
        });

        getlist();
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }

}();
