
var List = function () {
    var activityType = 2;
    var classify = 1;// 1 商场 2 商户
    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;
        postData.ActivityType = activityType || 1;
        postData.classify = classify;
        var url = "/Seckill/ListView";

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

    var clearActivityDate = function () {
        $("#ActivityDate").val("");
    };

    var confirmDelete = function (id, orderCount) {
        var confirmMessage = "确定删除？";
        if (orderCount > 0) {
            confirmMessage = "该活动存在订单，确定删除？";
        }

        if (confirm(confirmMessage)) {
            doDelete(id);
        }
    };

    var confirmOffline = function (id) {
        if (confirm("确定下线？")) {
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
            url: urlChange("/Seckill/DoDelete"),
            success: function (res) {
                if (res.success) {
                    App.showTips("删除成功！", 1500, function () {
                        //window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
                        getList(1);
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
        if (confirm("确定上线？")) {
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
            url: urlChange("/Seckill/DoOnline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("上线成功！", 1500, function () {
                        //window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
                        getList(1);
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
            url: urlChange("/Seckill/DoOffline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("下线成功！", 1500, function () {
                        //window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
                        getList(1);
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

    // 验证权重
    var validateRank = function (rank) {
        if (rank < 0 || rank > 9999) {
            flag = false;
            App.showTips("权重必须大于等于0且小于等于9999");
            return false;
        }
        return true;
    }

    var beginChangeRank = function (id,rank) {
        $("#textRank").val(rank);
        $("#changeRankOKModal #ID").val(id);
        $("#changeRankOKModal").modal("show");
    };

    var changeRankOK = function () {
        var id = $("#changeRankOKModal #ID").val();
        var rank = $("#textRank").val();

        if (!validateRank(rank)) {
            return;
        }

        var postData = {
            mallId: $("#MallID").val(),
            ID: id,
            Rank: rank
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/DoChangeRank"),
            success: function (res) {
                if (res.success) {
                    App.showTips("操作成功！", 1500, function () {
                        getList(1);
                        $("#changeRankOKModal").modal("hide");
                        //window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('操作失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });

    };

    var doSaveSetting = function () {

        var postData = {
            mallId: $("#MallID").val(),
            ID: $("#SeckillSettingID").val(),
            IsDisplayIndex: $("#ckbIsDisplayIndex").is(":checked"),
            OpenShopSetting: $("#ckbOpenShopSetting").is(":checked"),
            OpenAudit: $("#ckbOpenAudit").is(":checked"),
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/DoSaveSetting"),
            success: function (res) {
                if (res.success) {
                    App.showTips("操作成功！", 1500, function () {
                        window.location.reload()
                    });
                }
                else {
                    App.showTips('操作失败！' + res.err);
                }

            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handle = function () {

        $('#ActivityDate').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $("#btnSearch").click(function () {
            getList(1);
        });

        // 确定修改权重
        $("#btnChangeRankOK").click(function () {
            changeRankOK();
        });

        $("#btnSetting").click(function () {
            var isDisplayIndex = $("#IsDisplayIndex").val() == "true";
            $('#ckbIsDisplayIndex').bootstrapSwitch('state', isDisplayIndex);
            $("#settingModal").modal("show");
        });

        $("#btnSettingOK").click(function () {
            doSaveSetting();
        });

        //开关切换
        //$('#ckbIsDisplayIndex').on('switchChange.bootstrapSwitch', function (event, state) {
        //    $("#IsDisplayIndex").val($("#ckbIsDisplayIndex").is(':checked'));
        //});

        $('#ckbOpenShopSetting').on('switchChange.bootstrapSwitch', function (event, state) {
            $('#ckbOpenAudit').bootstrapSwitch('state', $("#ckbOpenShopSetting").is(":checked"));
        });
    }

    var getTabList = function (type) {
        activityType = type;
        classify = 1;
        if (type == 3) {
            activityType = 2;
            classify = 2;
        }
        getList(1);
    }

    var isProssing = false;
    var approve = function (id, mallid, shopid) {
        if (isProssing) {
            return;
        }
        isProssing = true;
        App.confirm
        var postData = {
            mallId: mallid,
            seckillId: id,
            shopId: shopid,
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/Seckill/Approve"),
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("操作成功！", 1500);
                    getList(1);
                }
                else {
                    App.showTips('操作失败！' + res.Message);
                }
                isProssing = false;
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
                isProssing = false;
            }
        });
    }

    var reject = function () {
        rejectData.rejectReason = $("#reject_reason").val();
        if (!rejectData.rejectReason) {
            App.showTips("请输入驳回理由", 2000);
            return;
        }
        if (rejectData.rejectReason.length > 50) {
            App.showTips("驳回理由最多50个字", 2000);
            return;
        }
        if (isProssing) {
            return;
        }
        isProssing = true;
        $.ajax({
            type: "POST",
            async: false,
            data: rejectData,
            url: urlChange("/Seckill/Reject"),
            success: function (res) {
                if (res.Code==1) {
                    App.showTips("操作成功！", 1500);
                    getList(1);
                    $("#reject_Modal").modal("hide");
                }
                else {
                    App.showTips('操作失败！' + res.Message);
                }
                isProssing = false;
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
                isProssing = false;
            }
        });
    }

    var rejectData = {
        seckillId: 0,
        mallId: 0,
        shopId: 0,
        rejectReason:""
    }
    var rejectShow = function (id, mallid, shopid,type) {
        rejectData.seckillId = id;
        rejectData.mallId = mallid;
        rejectData.shopId = shopid;
        $("#reject_Modal").modal("show");
        if (type == 1) {
            $("#reject_btn").show();
        } else {
            $("#reject_btn").hide();
        }
    }

    return {
        init: function () {
            handle();
            getList(1);

            window.getList = getList;
        },
        getList: getList,
        confirmDelete: confirmDelete,
        confirmOffline: confirmOffline,
        confirmOnline: confirmOnline,

        clearActivityDate: clearActivityDate,
        beginChangeRank: beginChangeRank,
        getTabList: getTabList,
        activityType: activityType,
        classify: classify,
        approve: approve,
        reject: reject,
        rejectShow: rejectShow,
    };
}();