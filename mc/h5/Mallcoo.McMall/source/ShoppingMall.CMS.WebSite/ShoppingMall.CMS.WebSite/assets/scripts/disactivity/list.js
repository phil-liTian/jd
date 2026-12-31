
var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/DisActivity/ListView";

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

    var clearStartTime = function () {
        $("#StartTime").val("");
    };

    var clearEndTime = function () {
        $("#EndTime").val("");
    };

    var confirmDelete = function (id) {
        var confirmMessage = "确定删除？";
       
        if (confirm(confirmMessage)) {
            doDelete(id);
        }
    };

    var confirmOffline = function (id) {
        if (confirm("确定下线？")) {
            doOffline(id);
        }
    };
   
    var confirmOnline = function (id) {
        if (confirm("确定上线？")) {
            doOnline(id);
        }
    }

    var doDelete = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/DoDelete"),
            success: function (res) {
                if (res.success) {
                    App.showTips("删除成功！", 1500, function () {
                        window.location.href = "/DisActivity/Index?mallID=" + $('#MallID').val();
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

    var doOnline = function (id) {

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/DoOnline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("上线成功！", 1500, function () {
                        window.location.href = "/DisActivity/Index?mallID=" + $('#MallID').val();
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
            url: urlChange("/DisActivity/DoOffline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("下线成功！", 1500, function () {
                        window.location.href = "/DisActivity/Index?mallID=" + $('#MallID').val();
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

        $('#StartTime,#EndTime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    var settingShow = function () {
        $("#showSetting_Modal").modal("show");
        updateDisConfigVal();
    }

    var updateDisConfigVal = function () {
        $("input[type=radio][name=BindingType][value='" + bindingType + "']").click();
        $.uniform.update($(':radio[name="BindingType"]'));
        $("input[type=radio][name=SelfBuyingBrokerage][value='" + selfBuyingBrokerage + "']").click();
        $.uniform.update($(':radio[name="SelfBuyingBrokerage"]'));
    }

    var confirmSetting = function () {
        bindingType = $("input[type=radio][name='BindingType']:checked").val();
        selfBuyingBrokerage = $("input[type=radio][name='SelfBuyingBrokerage']:checked").val();

        var postData = {
            ID: disConfigID,
            MallID: $("#MallID").val(),
            BindingType: bindingType,
            SelfBuyingBrokerage: selfBuyingBrokerage
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/DoEditDisConfig"),
            success: function (res) {
                if (res.success) {
                    updateDisConfigVal();
                    App.showTips("保存成功！", 1500, function () {
                        $("#showSetting_Modal").modal("hide");
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.settingShow = settingShow;
            window.confirmSetting = confirmSetting;
        },
        getList: getList,
        confirmDelete: confirmDelete,
        confirmOffline: confirmOffline,
        confirmOnline: confirmOnline,

        clearStartTime: clearStartTime,
        clearEndTime: clearEndTime

    };
}();