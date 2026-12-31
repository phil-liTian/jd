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
    var getRecordList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Menu.mallID,
            status: $("#RewardStatus").val(),
            name: $("#Name").val(),
            iuid: $("#InviteUID").val(),
            imobile: $("#InviteMobile").val(),
            iid: $("#IID").val(),
            startDate: $('#StartDate').val(),
            endDate: $('#EndDate').val(),
            recordStatus: $("#recordStatus").val(),
            jsFunc: "List.getRecordList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/InviteActivity/RecordListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    var exportRecordList = function () {
        var param = "mallId=" + Menu.mallID + "&status=" + $("#RewardStatus").val() + "&name=" + $("#Name").val() + "&iid=" + $("#IID").val() + "&iuid=" + $("#InviteUID").val() + "&imobile=" + $("#InviteMobile").val() + "&recordStatus="+$("#recordStatus").val();
        location.href = "/InviteActivity/ExportRecordList?" + param;
    }

    return {
        init: function () {
            init();
            getRecordList();
        },
        getRecordList: getRecordList,
        exportRecordList: exportRecordList
    };

}();