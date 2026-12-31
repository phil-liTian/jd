var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "gId=" + $('#GroupID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 15;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ProjectConfig/GroupProjectListView",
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
    //处理表单
    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData();
        });
    }
    var removeProject = function (groupID,projectID) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").one("click", (function () {
            var rqData = {
                projectID: projectID,
                groupID: groupID
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/ProjectConfig/RemoveGroupProject",
                success: function (res) {
                    App.showTips(res.success ? "移除成功！" : res.err);
                    searchData();
                },
                error: function (res) {
                    App.showTips('移除失败，请重试!');
                }
            });
        }));
    };

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            //window.changeDeleteStatus = changeDeleteStatus;
            //window.changeEnabledStatus = changeEnabledStatus;
            //window.changeDisabledStatus = changeDisabledStatus;
            window.removeProject = removeProject;
        },
    };
}();