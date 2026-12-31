var List = function () {
    
    var init = function () {

    }
    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Menu.mallID,
            title: $("#Title").val(),
            jsFunc: "List.getList",
            cardLevel: $("#CardLevel").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        //debugger;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/XHJ/MemberCardRightsListView?groupID=" + App.getQueryStringByName('groupID'),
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
                App.unblockUI(pageContent);
            }
        });
    }

    var ChangeStatus = function (inviteID, target) {
        var msg = "您确定要删除该权益么？";
        if (!confirm(msg)) {
            return;
        }
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallID: Menu.mallID, id: inviteID},
            url: "/XHJ/ChangeMemberCardRightStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                            location.href = "/XHJ/MemberCardRights?mallID=" + Menu.mallID + "&groupID=6";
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
            getList();
        },
        getList: getList,
        ChangeStatus: ChangeStatus,
    };

}();