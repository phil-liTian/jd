var List = function () {

    var init = function () {
        $('.daterangepicker-biglarge').each(function () {
            $this = $(this);
            $this.daterangepicker({
                //"dateLimit": { month: 1 },
                "timePicker": false,
                //"timePicker24Hour": true,
                //"timePickerSeconds": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": "~",
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    //此控件的格式化参数是YYYY-MM-DD
                    "format": "YYYY-MM-DD"
                }
            });
            $this.on('apply.daterangepicker', function (ev, picker) {
                //此控件的格式化参数是YYYY-MM-DD
                $this = $(this);
                $this.next().val(picker.startDate.format('YYYY-MM-DD'));
                $this.next().next().val(picker.endDate.format('YYYY-MM-DD'));
                $this.val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            });
            $this.on('cancel.daterangepicker', function (ev, picker) {
                $this = $(this);
                $this.val('');
                $this.next().val('');
                $this.next().next().val('');
            });
        });
    }
    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Menu.mallID,
            SportsDatebegin: $("#SportsDatebegin").val(),
            SportsDateend: $("#SportsDateend").val(),
            Mobile: $('#Mobile').val(),
            Distancebegin: $('#Distancebegin').val(),
            Distanceend: $("#Distanceend").val(),
            Energybegin: $("#Energybegin").val(),
            Energyend: $("#Energyend").val(),
            TotalDistancebegin: $("#TotalDistancebegin").val(),
            TotalDistanceend: $("#TotalDistanceend").val(),
            TotalEnergybegin: $("#TotalEnergybegin").val(),
            TotalEnergyend: $("#TotalEnergyend").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/TGL/GetTGLSportsRecordDataListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    var exportRecordList = function (baseUrl) {
        var postData = {
            mallId: Menu.mallID,
            SportsDatebegin: $("#SportsDatebegin").val(),
            SportsDateend: $("#SportsDateend").val(),
            Mobile: $('#Mobile').val(),
            Distancebegin: $('#Distancebegin').val(),
            Distanceend: $("#Distanceend").val(),
            Energybegin: $("#Energybegin").val(),
            Energyend: $("#Energyend").val(),
            TotalDistancebegin: $("#TotalDistancebegin").val(),
            TotalDistanceend: $("#TotalDistanceend").val(),
            TotalEnergybegin: $("#TotalEnergybegin").val(),
            TotalEnergyend: $("#TotalEnergyend").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/TGL/GetTGLSportsRecordDataListDownload?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                if (res.success) {
                    if (confirm("已经添加到下载队列，是否跳转下载中心下载？")) {
                        window.open(baseUrl + "/Export/ExportExcelList?mallID=" + Menu.mallID + "&groupID=6")
                    }
                } else {
                    App.showTips(res.message,);
                }
            },
            error: function (res) {
            }
        });
    }

    return {
        init: function () {
            init();
            getList();
        },
        getList: getList,
        exportRecordList: exportRecordList,
    };

}();