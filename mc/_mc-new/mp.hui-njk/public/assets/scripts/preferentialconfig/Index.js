var Index = function () {

    /**
     * 查询规则列表
     * */
    var getList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: Tools.GetParam("mallID")
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/hui/PpreferentialConfig/IndexView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if ( renderTable ) {
                    renderTable(res);
                } else if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }


                //$(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    }

    /**
     * 修改规则状态
     * */
    var updateStatus = function (mallid, orderRecord, status,name) {        
        if (status == 1) {
            changeDisabledStatus(mallid, orderRecord, status, name)
        } else {
            changeEnabledStatus(mallid, orderRecord, status, name)
        }
    }

    //执行启用操作
    var changeEnabledStatus = function (mallid, orderRecord, status, name) {
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click", function () {
            var postData = {
                MallID: mallid,
                OrderRecord: orderRecord,
                Status: status
            }
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/hui/PpreferentialConfig/SetDiscountSet",
                success: function (res) {
                    App.showTips(res.m == 1 ? "启用成功！" : res.err);
                    getList();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (mallid, orderRecord, status, name) {
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click", function () {
            var postData = {
                MallID: mallid,
                OrderRecord: orderRecord,
                Status: status
            }
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/hui/PpreferentialConfig/SetDiscountSet",
                success: function (res) {
                    App.showTips(res.m == 1 ? "禁用成功！" : res.err);
                    getList();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html("禁用异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    }

    var handForm = function () {
        getList();
    }

    return {
        init: function () {
            handForm();
        },
        updateStatus: updateStatus
    }
}();