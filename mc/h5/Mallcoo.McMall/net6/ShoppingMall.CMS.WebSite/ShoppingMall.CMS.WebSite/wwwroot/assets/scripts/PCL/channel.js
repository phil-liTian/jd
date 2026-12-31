var PCLProduct = function () {
    var getProductChannelList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        if (pageIndex != null) {
            $("#PageIndex").val(pageIndex);
        }
        postData.PageIndex = $("#PageIndex").val();
        var url = "/PCLChannel/PCLChannels";
        if (isGroup) {
            url = "/PCL/PCLChannel/PCLChannelsForGroup";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    //执行删除操作
    var DeleteChannel = function (id, status) {

        var msg;
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: urlChange("/PCLChannels/DeleteChannel"),
            success: function (res) {
                getProductChannelList();
            },
            error: function (res) {
                App.showTips('渠道删除：' + msg + '失败，请重试!');
            }
        });
    };


    var handleForm = function () {
        $("#btnSearch").click(function () {
            $("#PageIndex").val("1");
            getProductChannelList();
        });
        getProductChannelList();

        $('#CreatedOn_Start').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#CreatedOn_End').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    };

    var GetJDVOPBalance = function (type) {
        $.ajax({
            type: "POST",
            data: null,
            url: urlChange("/PCLChannel/VopAccountBalance?type=" + type),
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips('获取余额失败:' + res.Message);
                    return;
                }
                App.showTips("当前账户余额：" + res.Data + "元", 10000);
            },
            error: function (res) {
                App.showTips('获取余额失败');
            }
        });
    };

    //获取指定渠道的清结算中心资金池余额列表
    var getSettlementBalance = function (channelID) {
        var postData = {
            ChannelID: channelID
        };

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $("#div_SettlementBlance").modal('show');

        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange("/PCLChannel/SettlementBalanceList"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    if (res != null && res != "") {
                        $('#div_SettlementBlanceList').html(res);
                    } else {
                        $('#div_SettlementBlanceList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('获取清结算中心资金池余额失败');
            }
        });
    };

    return {
        init: function () {
            handleForm();
            window.getProductChannelList = getProductChannelList;
        },
        DeleteChannel: DeleteChannel,
        GetJDVOPBalance: GetJDVOPBalance,
        getSettlementBalance: getSettlementBalance
    };
}();