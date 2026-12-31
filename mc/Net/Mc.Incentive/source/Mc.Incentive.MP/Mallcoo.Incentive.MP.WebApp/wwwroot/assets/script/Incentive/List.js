var List = function () {
    /* 满赠列表 */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var selDateTime = $("#txt_EnableTime").val();
        var dateArr = selDateTime.split('~');

        var postData = {};
        postData.param = {
            MallID: $("#mallID").val(),
            Name: $("#txt_RuleName").val(),
            LevelType: $("#sel_LevelType").val(),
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
            url: "/Incentive/ListView",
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
            window.location.href = "/GiveGift/Edit?mallID=" + Tools.GetParam("mallID") + "&baseId=" + baseId + "&__its=1&groupID=1";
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
                        }, 1500);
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
                        }, 1500);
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

    //显示配置弹窗
    var showConfig = function () {
        $.ajax({
            type: "POST",
            data: null,
            url: "/Incentive/GetConfig?mallID=" + $("#mallID").val(),
            success: function (res) {
                if (!res.success) {
                    App.showTips('操作失败，请重试！');
                    return;
                }

                var cantStackConsume = false;
                if (res.data) {
                    cantStackConsume = res.data.CantStackConsume;
                }
                doChecked("cb_CantStackConsume", cantStackConsume);

                $("#divShowConfig").modal('show');
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });

    }

    var saveConfigIng = false;
    //保存配置信息
    var saveConfig = function () {
        var postData = {
            MallID: $("#mallID").val(),
            CantStackConsume: $("#cb_CantStackConsume").prop("checked")
        };
        if (saveConfigIng) {
            App.showTips('提交数据中，请勿重复操作！');
            return;
        }
        saveConfigIng = true;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Incentive/SaveConfig",
            success: function (res) {
                saveConfigIng = false;
                App.showTips(res.Message);
            },
            error: function (res) {
                saveConfigIng = false;
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //操作多选框
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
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

        //配置 按钮点击事件绑定
        $(document).delegate("#btn_config", "click", showConfig);

        //配置弹窗 保存按钮点击事件绑定
        $(document).delegate("#btn_config_save", "click", saveConfig);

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