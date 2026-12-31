var List = function () {
    var form = $('#formInfo');

    //删除配置
    var deleteConfig = function (id) {
        if (confirm("确定要删除该配置？")) {
            var rqData = "id=" + id;
            var pageContent = $('#list');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/AuthConfig/Delete",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            searchData();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }

    //搜索数据
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = {
            orgType: $("#selOrgType").val(),
            orgID: $("#txtID").val(),
            orgName: $("#txtName").val(),
            isAutoLogOut: $("#selAutoLogOut").val(),
            isAuth: $("#selIsAuth").val(),
            authType: $("#selAuthType").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsfunc: "searchData"
        };

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/AuthConfig/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //固定表格右侧
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //清空搜索条件
    var clearSearch = function () {
        $("#selOrgType").val("");
        $("#txtID").val("");
        $("#txtName").val("");
        $("#selAutoLogOut").val("");
        $("#selIsAuth").val("");
        $("#selAuthType").val("");
    }
    var handleForm = function () {

        //绑定Enter键查询
        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData();
            }
        });
        //绑定清空
        $('#btnClear').click(function () {
            clearSearch();
        });
        //绑定查询
        $('#btnSearch').click(function () {
            searchData();
        });
        searchData();
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
        }
    };
}();