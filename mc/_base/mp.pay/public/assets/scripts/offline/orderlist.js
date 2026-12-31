var List = function () {

    var getting = false;

    var declareDTime = function () {
        var startDate = $("#startTime").val();
        var endDate = $("#endTime").val();
        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    var getModel = function () {
        return {
            OrderNo: $("#txt_Id").val(),
            TransactionId: $("#txt_tranno").val(),
            Status: $("#sel_status").val(),
            PayType: $("#sel_paytype").val(),
            PayMethod: $("#sel_paymethod").val(),
            DevShopId: $("#txt_shopid").val(),
            PosId: $("#txt_posid").val(),
            PosOrderId: $("#txt_posorderid").val(),
            StartTime: $("#startTime").val(),
            EndTime: $("#endTime").val(),
            MallId: $("#mallId").val()
        };
    }

    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        if (declareDTime()) {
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
                url: mpGlobalUtils.createRequestPath("/PosOrder/OrderListView"),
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
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                        $('#pager').html('');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    $('#divList').html("暂无数据");
                    $('#pager').html('');
                },
                complete: function () {
                    getting = false;
                }
            });
        } else {
            getting = false;
        }
    }

    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                searchModel: getModel()
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/PosOrder/OrderExport"),
                contentType: "application/json",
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
    }

    var handForm = function () {

        $('#txt_paytime').daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
            "endDate": new Date()
        }, function (start, end, label) {
            $("#startTime").val(start.format('YYYY-MM-DD HH:mm:ss'));
            $("#endTime").val(end.format('YYYY-MM-DD HH:mm:ss'));
        });
        $('#txt_paytime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            $("#startTime").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
            $("#endTime").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#txt_paytime').on('cancel.daterangepicker', function (ev, picker) {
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

        $(document).delegate("label[name=check]", 'click', function () {
            var id = $(this).data("id");
            $.ajax({
                url: mpGlobalUtils.createRequestPath('/PosOrder/Check/' + id),
                type: 'GET',
                success: function (res) {
                    if (res && res.m === 1) {
                        var data = {
                            entity: res.d.Entity || {}
                        };
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'modelDetail',
                            templateId: 'c-template',
                            data: data
                        });
                        $("#myModal").modal('show');
                    } else {
                        $("#divMsg").html("获取数据失败");
                        $("#divTipsForm").modal('show');
                    }
                },
                error: function () {
                    $("#divMsg").html("获取数据失败");
                    $("#divTipsForm").modal('show');
                }
            });
        });
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }

}();
