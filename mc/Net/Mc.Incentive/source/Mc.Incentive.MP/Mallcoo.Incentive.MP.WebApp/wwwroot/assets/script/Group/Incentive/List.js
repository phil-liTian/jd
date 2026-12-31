var List = function () {
    /* 满赠列表 */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var selDateTime = $("#txt_EnableTime").val();
        var dateArr = selDateTime.split('~');

        var postData = {};
        postData.param = {
            MallID: $("#MallID").val(),
            MGroupID: $("#mGroupID").val(),
            Name: $("#txt_RuleName").val(),
            JsFunc: "List.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        };
        if (dateArr.length == 2) {
            postData.param.StartTime = dateArr[0];
            postData.param.EndTime = dateArr[1];
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Group/Incentive/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 复制 */
    var copyIncentive = function (baseId) {
        $("#divOneMsg").html("确定复制吗？");
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            App.blockUI($("#btnOneSure"), false);
            window.location.href = "/Group/GiveGift/Edit?mGroupID=" + Tools.GetParam("mGroupID") + "&baseId=" + baseId + "&__its=1&groupID=1";
        });
    }
    /* 删除 */
    var delIncentive = function (id) {
        $("#divOneMsg").html("一旦删除后不可恢复，确认删除吗?");
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                ruleId: id,
                status: -1
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Incentive/ModifyStatus",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divOneShow").modal('hide');
                    if (res.success != true) {
                        $("#divMsg2").html("删除失败");
                        $('#divShow').modal('show');
                    } else {
                        $("#divMsg2").html("删除成功");
                        $('#divShow').modal('show');
                        window.setTimeout(function () {
                            $("#divShow").modal('hide');
                        }, 2000);
                        getList(1);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });
        });
    }
    /* 更改状态 */
    var changeStatus = function (id, status, mess) {
        $("#divOneMsg").html(mess);
        $("#divOneShow").modal('show');
        $("#btnOneSure").unbind().click(function () {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                ruleId: id,
                status: status
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Incentive/ModifyStatus",
                success: function (res) {
                    $("#divOneShow").modal('hide');
                    App.unblockUI(pageContent);
                    if (res.success != true) {
                        $("#divMsg2").html(res.mess);
                        $('#divShow').modal('show');
                    } else {
                        $("#divMsg2").html("更改成功");
                        $('#divShow').modal('show');
                        window.setTimeout(function () {
                            $("#divShow").modal('hide');
                        }, 2000);
                        getList(1);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });
        });
    }
    /* 初始化 */
    var handForm = function () {
        /* 活动展示时间 */
        $('#txt_EnableTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 搜索 */
        $("#btnSearch").click(function () {
            getList(1);
        });
        getList(1);
    }

    return {
        init: function () {
            handForm();
            List.getList = getList;
            List.changeStatus = changeStatus;
            List.delIncentive = delIncentive;
            List.copyIncentive = copyIncentive;
        }
    }
}();