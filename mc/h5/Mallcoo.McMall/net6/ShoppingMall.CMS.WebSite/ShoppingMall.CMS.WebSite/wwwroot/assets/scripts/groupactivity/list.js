
var List = function () {
    var regNum = /^[0-9]*$/;
    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/GroupActivity/ListView";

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


    var confirmDelete = function (id, orderCount) {
        var confirmMessage = "确定删除该拼团活动？";
        if (orderCount > 0) {
            confirmMessage = "该活动存在订单，确定删除？";
        }

        if (confirm(confirmMessage)) {
            doDelete(id);
        }
    };



    var doDelete = function (id) {

        var postData = {
            ID: id,
            mallId: $('#MallID').val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/DoDelete"),
            success: function (res) {
                if (res.success) {
                    App.showTips("删除成功！", 1500, function () {
                        window.location.href = "/GroupActivity/Index?mallID=" + $('#MallID').val();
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
        if (confirm("确定需上线该拼团活动？")) {
            doOnline(id, true);
        }
    }
    var confirmOffline = function (id) {
        if (confirm("确定需下线该拼团活动？")) {
            doOnline(id, false);
        }
    };
    var doOnline = function (id, isOnline) {

        var postData = {
            ID: id,
            isOnline: isOnline,
            mallId: $('#MallID').val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/DoOnline"),
            success: function (res) {
                if (res.success) {
                    App.showTips("操作成功！", 1500, function () {
                        window.location.href = "/GroupActivity/Index?mallID=" + $('#MallID').val();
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

    //var doOffline = function (id) {

    //    var postData = {
    //        mallId: $("#MallID").val(),
    //        ID: id,
    //    };

    //    $.ajax({
    //        type: "POST",
    //        async: false,
    //        data: postData,
    //        url: urlChange("/Seckill/DoOffline"),
    //        success: function (res) {
    //            if (res.success) {
    //                App.showTips("下线成功！", 1500, function () {
    //                    window.location.href = "/Seckill/Index?mallID=" + $('#MallID').val();
    //                });
    //            }
    //            else {
    //                App.showTips('下线失败！' + res.err);
    //            }

    //        },
    //        error: function (res) {
    //            App.showTips('操作失败，请重试！');
    //        }
    //    });
    //};

    // 验证权重
    var validateRank = function (rank) {
        if (!regNum.test(rank) || rank == "") {
            App.showTips("权重必须大于等于0且小于等于9999的正整数");
            return false;
        }
        if (rank < 0 || rank > 9999) {
            //flag = false;
            App.showTips("权重必须大于等于0且小于等于9999");
            return false;
        }
        return true;
    }

    var beginChangeRank = function (id, rank) {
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
            Id: id,
            Rank: rank,
            mallId: $('#MallID').val()
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/DoChangeRank"),
            success: function (res) {
                if (res.success) {
                    App.showTips("操作成功！", 1500, function () {
                        window.location.href = "/GroupActivity/Index?mallID=" + $('#MallID').val();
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
            ID: $("#GroupSettingID").val(),
            IsDisplayIndex: $("#ckbIsDisplayIndex").is(":checked"),
            Title: $("#Title").val(),
            SubTitle: $("#SubTitle").val(),
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/GroupActivity/DoSaveSetting"),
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
    var copyModal = function (url) {
        var str = "<div style='word-wrap:break-word;'>活动链接【仅支持小程序跳转】：<br>" + url + "<br><br></div>";
        App.showTips(str, 1000 * 60)
    }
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
    }

    return {
        init: function () {
            handle();
            getList(0);

            window.getList = getList;
            window.copyModal = copyModal;
        },
        getList: getList,
        confirmDelete: confirmDelete,
        confirmOffline: confirmOffline,
        confirmOnline: confirmOnline,

        clearStartTime: clearStartTime,
        clearEndTime: clearEndTime,
        beginChangeRank: beginChangeRank,
    };
}();