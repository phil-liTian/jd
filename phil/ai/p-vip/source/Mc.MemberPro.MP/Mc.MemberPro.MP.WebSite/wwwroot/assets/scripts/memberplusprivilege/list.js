
var List = function () {
    var _MallID = $('#MallID').val();
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + _MallID;
        rqData += "&status=" + 1;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MemberPlusPrivilege/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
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

    //处理表单
    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData();
        });
    }

    var beginChangeStatus = function (id, status) {
        if (status) {
            changeEnabledStatus(id);
        }
        else {
            changeDisabledStatus(id);
        }
    }

    //启用
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind("click");
        $("#btnEnabled").one("click", (function () {
            changeStatus(_MallID, id, 1);
        }));
    }

    //禁用
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind("click");
        $("#btnDisabled").one("click", (function () {
            changeStatus(_MallID, id, 0);
        }));
    }

    //删除
    var beginDelete = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind("click");
        $("#btnConfirm").one("click", (function () {
            changeStatus(_MallID, id, -1);
        }));
    }

    var changeStatus = function (mallID, id, status) {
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
            mallID : mallID,
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MemberPlusPrivilege/ChangeStatus",
            success: function (res) {
                App.showTips(res.success ? successMsg : res.err, 1500);
                searchData();
            },
            error: function (res) {
                App.showTips(errorMsg);
            }
        });
    }


    return {
        init: function () {
            handleForm();
            searchData();

            window.searchData = searchData;
        },
        changeEnabledStatus: changeEnabledStatus,
        changeDisabledStatus: changeDisabledStatus,
        beginChangeStatus: beginChangeStatus,
        beginDelete: beginDelete,

    };
}();