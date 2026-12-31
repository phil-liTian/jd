var OPList = function () {

    /* 查询 */
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_date").val();
        var dateArr = selDateTime.split('~');
        var postData = {
            mallId: Menu.mallID,
            opType: $("#selOpType").val(),
            catSendID:Tools.GetParam("catSendID"),
            jsFunc: "OPList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        if (dateArr.length == 2) {
            postData.startTime = dateArr[0];
            postData.endTime = dateArr[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatCoupon/OpRecordListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.Data && res.Data.List) {
                    var container = document.getElementById('divListView');
                    var template = document.getElementById('oprecord-listview-template').innerHTML;
                    var data = {
                        list: res.Data.List
                    };
                    container.innerHTML = nunjucks.renderString(template, data);

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.Data.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "OPList.getlist({0})"
                    });
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    /* 初始 */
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
            getlist(0);
        });
        getlist(0);

        $("#btnOfflineExport").click(function () {
            opRecordListExport();
        });
    }


    /* 导出 */
    var opRecordListExport = function () {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_date").val();
        var dateArr = selDateTime.split('~');

        var postData = {
            mallId: Menu.mallID,
            catSendID: Tools.GetParam("catSendID"),
            opType: $("#selOpType").val()
        }
        if (dateArr.length == 2) {
            postData.startTime = dateArr[0];
            postData.endTime = dateArr[1];
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatCoupon/OpRecordListExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && resres.Code == 1) {
                    $("#divMsg2").html(res.Message);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.Message);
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