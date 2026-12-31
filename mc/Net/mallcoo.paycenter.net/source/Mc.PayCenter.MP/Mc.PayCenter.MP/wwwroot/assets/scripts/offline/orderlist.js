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
        var startDate = $("#startPaymentTime").val();
        var endDate = $("#endPaymentTime").val();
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
            MallId: $("#mallId").val(),
    };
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
                searchModel: getModel(),
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PosOrder/OrderListView",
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
    }
    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                searchModel: getModel(),
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PosOrder/OrderExport",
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


    //初始化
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
                "format": "YYYY-MM-DD HH:mm:ss",
            },
            "startDate": new Date(),
            "endDate": new Date(),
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
        $(document).delegate("label[name=check]", 'click', function () {
            var id = $(this).data("id");
            $.ajax({
                url: '/PosOrder/Check/' + id,
                type: 'get',
                success: function (res) {
                    $("#modelDetail").html(res);
                    $("#myModal").modal('show');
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
            window.inputmaskHMS = inputmaskHMS;
        },
        getlist: getlist
    }

}();