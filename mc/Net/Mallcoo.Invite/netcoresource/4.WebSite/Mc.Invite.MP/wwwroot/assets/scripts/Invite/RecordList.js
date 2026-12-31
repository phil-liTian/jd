var List = function () {
    
    var init = function () {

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
            jsFunc: "List.getRecordList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Invite/RecordListView?groupID=" + App.getQueryStringByName('groupID'),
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
        var param = "mallId=" + Menu.mallID + "&status=" + $("#RewardStatus").val() + "&name=" + $("#Name").val()+ "&iid=" + $("#IID").val() + "&iuid=" + $("#InviteUID").val() + "&imobile=" + $("#InviteMobile").val();
        location.href = "/Invite/ExportRecordList?" + param;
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