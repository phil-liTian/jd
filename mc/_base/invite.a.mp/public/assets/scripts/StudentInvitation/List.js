var StudentInvitationList = function () {
    
    var init = function () {
        $('#StartTime,#EndTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#StartTime,#EndTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#StartTime,#EndTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }
    //获取分页列表
    var getInviteList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: Menu.mallID,
            status: $("#Status").val(),
            name: $("#Name").val(),
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            jsFunc: "StudentInvitationList.getInviteList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/StudentInvitation/ListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var exportInviteList = function () {
        var param = "mallId=" + Menu.mallID + "&status=" + $("#Status").val() + "&name=" + $("#Name").val() + "&startTime=" + $("#StartTime").val() + "&endTime=" + $("#EndTime").val();
        location.href = "/StudentInvitation/ExportInviteList?" + param;
    }

    var ChangeStatus = function (inviteID, target) {

        var oldStatus = $(target).data('status');
        var intStatus = 0;
        if (oldStatus == 'OnLine') {
            var msg = "您确定要下线该活动么？";
            if (!confirm(msg)) {
                return;
            }
            intStatus = 1;
        } else {
            var msg = "上线该活动会同步下线其他活动，确定上线么？";
            if (!confirm(msg)) {
                return;
            }
            intStatus = 2;
        }
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallID: Menu.mallID, id: inviteID, status: intStatus },
            url: "/StudentInvitation/ChangeInviteActivityStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                            location.href = `${Menu.sitePath}/StudentInvitation/InviteList?mallID=${Menu.mallID}&groupID=${Menu.groupID}`;
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });



    }

    return {
        init: function () {
            init();
            getInviteList();
        },
        getInviteList: getInviteList,
        exportInviteList: exportInviteList,
        ChangeStatus: ChangeStatus,
    };

}();