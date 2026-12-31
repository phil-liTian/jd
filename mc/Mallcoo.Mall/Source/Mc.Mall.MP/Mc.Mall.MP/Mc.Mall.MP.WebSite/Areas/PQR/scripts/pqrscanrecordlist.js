var List = function () {
    var pageContent = $('#divList');
    //获取列表
    var getList = function (pageIndex) {

        if (DateDiff($("#startTime").val(), $("#endTime").val()) != 2)
            return;

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsfunc: "List.getList",
            mallID: Menu.mallID,
            startTime: $("#startTime").val(),
            endTime: $("#endTime").val(),
            scene: $("#scene").val(),
            location: $("#location").val(),
            qrCodeType: $("#main-select").val(),
            businessType: $("#sub-select").val(),
            statisticType: $("#statisticType").val(),
        };
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/PQRCode/PQRScanRecordListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };


    //日期判断
    function DateDiff(startDate, endDate) {
        if (startDate == "" || endDate == "") {
            alert("请选择统计时间!");
            return 0;//表示结束日
        }
        var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
        var endTime = (new Date(endDate)).getTime()

        if (endTime < startTime) {
            alert("结束日期不能小于开始日期!");
            return 0;//表示结束日期不能小于开始日期
        }
        if (parseInt(Math.abs(startTime - endTime) / 1000 / 60 / 60 / 24) > 92) {
            alert("统计时间条件最长仅支持92天跨度的时间段，请更改后重新查询!");
            return 1;//大于15天不允许查询
        }
        return 2;
    }

    //初始化
    var handleForm = function () {

        //查询
        $("#btnSearch").click(function () {
            getList();
        });
        $('.daterangepicker-medium').daterangepicker({
            "autoUpdateInput": false,
            "singleDatePicker": true,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD HH:mm:ss",
            },
            "startDate": $(this).data("time"),
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        }).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        const subOptions = {
            "0": [
                { value: "1", text: "停车场" },
                { value: "2", text: "场内WiFi" },
                { value: "3", text: "场内海报" },
                { value: "4", text: "商户店铺" },
                { value: "5", text: "地推人员" },
                { value: "6", text: "其它" }
            ],
            "1": [
                { value: "1", text: "商户" },
                { value: "2", text: "商场" },
                { value: "3", text: "其它" }
            ]
        };

        $('#main-select').change(function () {
            const mainValue = $(this).val();
            const $subSelect = $('#sub-select');

            $subSelect.empty();
            $subSelect.append('<option value="">请选择场景</option>');

            if (mainValue) {
                subOptions[mainValue].forEach(function (option) {
                    $subSelect.append(`<option value="${option.value}">${option.text}</option>`);
                });
            }
        });
    };

    //导出
    var exportData = function () {

        if (DateDiff($("#startTime").val(), $("#endTime").val()) != 2)
            return;

        var rqData = "mallID=" + Menu.mallID;
        rqData += "&startTime=" + $('#startTime').val();
        rqData += "&endTime=" + $('#endTime').val();
        rqData += "&scene=" + $('#scene').val();
        rqData += "&location=" + $('#location').val();
        rqData += "&qrCodeType=" + $('#main-select').val();
        rqData += "&businessType=" + $('#sub-select').val();
        rqData += "&" + Math.random();
        qrCodeType: $("#main-select").val(),
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/PQRCode//ExportPQRScanRecordData?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }
    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        exportData: exportData
    };
}();