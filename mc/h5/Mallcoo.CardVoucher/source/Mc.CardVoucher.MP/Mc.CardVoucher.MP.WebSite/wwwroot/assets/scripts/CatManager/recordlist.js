var RecordList = function () {

    /* 查询列表 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_date").val();
        var dateArr = selDateTime.split('~');
        var postData = {
            mallId: $("#mallID").val(),
            cvrNo: $("#txt_cvrNo").val(),
            verType: $("#sel_verType").val(),
            verficationName: $("#txt_verficationName").val(),
            sendName: $("#txt_sendName").val(),
            phone: $("#txt_phone").val(),
            userCard: $("#txt_userCard").val(),
            sendType: $("#sel_sendType").val(),
            sendResult: $("#sel_sendResult").val(),
            jsFunc: "RecordList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,

        }
        if (dateArr.length == 2) {
            postData.startTime = dateArr[0];
            postData.endTime = dateArr[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatSendVoucher/RecordListView",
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
    };

    /*  初始  */
    var handForm = function () {
        /* 初始化时间选择控件 */
        //$('#txt_date').daterangepicker({
        //    "timePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "locale": {
        //        "separator": "~",
        //        "applyLabel": "确认",
        //        "cancelLabel": "取消",
        //        "format": "YYYY-MM-DD HH:mm:ss",
        //    },
        //    //"startDate": _startDate,
        //    dateLimit: {
        //        days: 29
        //    }
        //    //"endDate": "2017-02-20 12:34:56"
        //}, function (start, end, label) {
        //    // alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + end.format('YYYY-MM-DD HH:mm:ss'));
        //});
        $('#txt_date').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 点击查询按钮 */
        $("#btnSearch").click(function () {
            getlist(1);
        });
        getlist(1);

        $("#btnOfflineExport").click(function () {
            recordListExport();
        });
    }


    /* 导出 */
    var recordListExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_date").val();
        var dateArr = selDateTime.split('~');

        var postData = {
            mallId: $("#mallID").val(),
            cvrNo: $("#txt_cvrNo").val(),
            verType: $("#sel_verType").val(),
            verficationName: $("#txt_verficationName").val(),
            sendName: $("#txt_sendName").val(),
            phone: $("#txt_phone").val(),
            sendType: $("#sel_sendType").val(),
            sendResult: $("#sel_sendResult").val()
        }
        if (dateArr.length == 2) {
            postData.startTime = dateArr[0];
            postData.endTime = dateArr[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CatSendVoucher/RecordListExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.mess);
                    $('#divShow').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }
}();