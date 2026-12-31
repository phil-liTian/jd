
var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&name=" + $('#Name').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CustomPageItem/CustomPageItemListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }


    var changeStatus = function (id, status) {
        var action;
        if (status == -1) {
            action = "删除";
        }
        else if (status == 1) {
            action = "启用";
        }
        else if (status == 0) {
            action = "禁用";
        }
        else {
            return;
        }
        var successMsg = action + "成功！";
        var errorMsg = action + "失败，请重试!";


        var rqData = {
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/CustomPageItem/ChangeStatus",
            success: function (res) {
                App.showTips(res.success ? successMsg : res.err);
                searchData();
            },
            error: function (res) {
                App.showTips(errorMsg);
            }
        });
    }

    //删除
    var changeDeleteStatus = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").one("click", (function () {
            changeStatus(id, -1);
        }));
    }

    //启用
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click", (function () {
            changeStatus(id, 1);
        }));
    }

    //禁用
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").one("click", (function () {
            changeStatus(id, 0);
        }));
    }


    //处理表单
    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();

            window.searchData = searchData;
            window.changeDeleteStatus = changeDeleteStatus;
            window.changeEnabledStatus = changeEnabledStatus;
            window.changeDisabledStatus = changeDisabledStatus;
        },

    };
}();