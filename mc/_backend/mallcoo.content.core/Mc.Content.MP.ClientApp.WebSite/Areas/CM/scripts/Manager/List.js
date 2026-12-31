
var CMManagerList = function () {
    var pageContent = $('#divList');
    //删除
    var showStatus = function (id, status) {
        var text="";
        if (status ==1) {
            text = "冻结";
        } else if (status == 0) {
            text = "正常"
        }
        if (confirm("是否将状态改为" + text)) {
            updateStatus(id, status);
        }
    }

    //执行删除操作
    var updateStatus = function (id, status) {
        var rqData = {
            id: id,
            status: status,
            type:1
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CM/Manager/UpdateStatus",
            success: function (res) {
                if (res == true) {
                    App.showTips("状态修改成功");
                    searchData();
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }


    var searchData = function (pageIndex) {
        var postData = {
            mallID: Tools.GetParam("mallID"),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/CM/Manager/ListView",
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
    }



    return {
        init: function () {
            searchData();//加载List
            window.searchData = searchData;
            window.showStatus = showStatus;
        }
    };
}();