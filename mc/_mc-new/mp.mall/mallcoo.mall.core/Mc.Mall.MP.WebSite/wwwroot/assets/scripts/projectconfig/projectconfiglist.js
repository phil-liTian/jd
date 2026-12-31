var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&name=" + $('#form #Name').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ProjectConfig/ProjectConfigListView?groupID=" + App.getQueryStringByName('groupID'),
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

    ////删除明细
    //var changeDeleteStatus = function (id) {
    //    $('#divConfirm').modal('show');
    //    $("#btnConfirm").one("click", (function () {
    //        var rqData = {
    //            id: id
    //        };

    //        $.ajax({
    //            type: "POST",
    //            data: rqData,
    //            url: "/ProjectConfig/ChangeDeleteStatus_PC",
    //            success: function (res) {
    //                App.showTips(res.success ? "删除成功！" : res.err);
    //                searchData();
    //            },
    //            error: function (res) {
    //                App.showTips('删除失败，请重试!');
    //            }
    //        });
    //    }));
    //}

    ////执行启用操作
    //var changeEnabledStatus = function (id) {
    //    $('#divEnabled').modal('show');
    //    $("#btnEnabled").one("click", (function () {
    //        var rqData = {
    //            id: id
    //        };

    //        $.ajax({
    //            type: "POST",
    //            data: rqData,
    //            url: "/ProjectConfig/ChangeEnabledStatus_PC",
    //            success: function (res) {
    //                App.showTips(res.success ? "启用成功！" : res.err);
    //                searchData();
    //            },
    //            error: function (res) {
    //                App.showTips('启用失败，请重试!');
    //            }
    //        });
    //    }));
    //}

    ////执行禁用操作
    //var changeDisabledStatus = function (id) {
    //    $('#divDisabled').modal('show');
    //    $("#btnDisabled").one("click", (function () {
    //        var rqData = {
    //            id: id
    //        };

    //        $.ajax({
    //            type: "POST",
    //            data: rqData,
    //            url: "/ProjectConfig/ChangeDisabledStatus_PC",
    //            success: function (res) {
    //                App.showTips(res.success ? "禁用成功！" : res.err);
    //                searchData();
    //            },
    //            error: function (res) {
    //                App.showTips('禁用失败，请重试!');
    //            }
    //        });
    //    }));
    //}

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
            //window.changeDeleteStatus = changeDeleteStatus;
            //window.changeEnabledStatus = changeEnabledStatus;
            //window.changeDisabledStatus = changeDisabledStatus;
        },
    };
}();