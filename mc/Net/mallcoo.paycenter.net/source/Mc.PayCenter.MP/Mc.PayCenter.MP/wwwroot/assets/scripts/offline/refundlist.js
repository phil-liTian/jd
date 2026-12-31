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
            EndTime: $("#endTIme").val(),
            MallId: $("#mallId").val(),
    };
    }

    //查询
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
                data: postData,
                url: "/PosOrder/RefundListView",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
    }
    //导出
    var dataExport = function () {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                searchModel: getModel(),
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PosOrder/RefundExport",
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


    //初始化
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
                "format": "YYYY-MM-DD HH:mm:ss",
            },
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
        //var date = new Date();
        //$("#endPaymentTime").val(date.Format('yyyy-MM-dd hh:mm'));
        //查询
        $("#btnSearch").click(function () {
            getlist();
        });

        //导出数据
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