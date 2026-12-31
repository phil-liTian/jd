var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData ="&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/OutSource/McReceiptPersonnelListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //修改上线状态
    var showChangeEnable = function (id,type) {
        $("#selReceiptPersonnelID").val(id);
        $("#isEnable").val(type);
        if (type == 0) {
            $("#isEnableTips").text("禁用");
        } else {
            $("#isEnableTips").text("启用");
        }
        
        $("#divIsEnable").modal("show");
    }

    var changeEnable = function () {
        var rqData = "id=" + $("#selReceiptPersonnelID").val();
        rqData += "&type=" + $("#isEnable").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/OutSource/UpdateReceiptPersonnelIsEnable",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.err);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }

    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnConfirm").click(function () {
            changeEnable();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showChangeEnable = showChangeEnable;
        }
    };
}();