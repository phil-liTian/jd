
var List = function () {
    //切换table
    var getTabList = function (refType) {
        $("#RefTypeTable").val(refType);
        getList(1);
    };

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        if (postData.SCOnlineStatus == 1) {
            postData.IsOnline = true;
        }
        else if (postData.SCOnlineStatus == 2) {
            postData.IsOnline = false;
        }

        postData.RefType = postData.RefTypeTable;

        var url = "/SCActivity/ListView";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var clearActivityStartDate = function () {
        $("#ActivityStartDate").val("");
    };
    var clearActivityEndDate = function () {
        $("#ActivityEndDate").val("");
    };

    var confirmDelete = function (id) {
        var confirmMessage = "确定需删除补差活动？删除后商户将无法享受补差优惠";

        if (confirm(confirmMessage)) {
            doDelete(id);
        }
    };

    var confirmOffline = function (id) {
        if (confirm("确定需下线补差活动？下线后商户将无法享受补差优惠")) {
            doOffline(id);
        }
    };

    var doDelete = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/SCActivity/DoDelete"),
            success: function (res) {
                if (res.success) {
                    App.showTips("删除成功！", 1500, function () {
                        window.location.href = "/SCActivity/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('删除失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var confirmOnline = function (id) {
        if (confirm("确定需上线补差活动？")) {
            doOnline(id);
        }
    }

    var doOnline = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/SCActivity/DoOnline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("上线成功！", 1500, function () {
                        window.location.href = "/SCActivity/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('上线失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var doOffline = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/SCActivity/DoOffline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("下线成功！", 1500, function () {
                        window.location.href = "/SCActivity/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('下线失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handle = function () {

        $('#ActivityStartDate').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        }).on('click', function (e) {
            $("#ActivityStartDate").datetimepicker("setEndDate", $("#ActivityEndDate").val());
        });
        $('#ActivityEndDate').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        }).on('click', function (e) {
            $("#ActivityEndDate").datetimepicker("setStartDate", $("#ActivityStartDate").val());
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.getTabList = getTabList;
        },
        getTabList: getTabList,
        getList: getList,
        confirmDelete: confirmDelete,
        confirmOffline: confirmOffline,
        confirmOnline: confirmOnline,

        clearActivityStartDate: clearActivityStartDate,
        clearActivityEndDate: clearActivityEndDate
    };
}();