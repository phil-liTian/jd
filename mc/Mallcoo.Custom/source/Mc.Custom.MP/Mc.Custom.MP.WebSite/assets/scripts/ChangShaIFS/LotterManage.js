var List = function () {
    let initControll = function () {
        $(".select2_lottery").select2();

        $("input[name='Count']").TouchSpin({
            min: -999999999999999,
            max: 999999999999999
        });
        $("#Submit").click(function () {
            if ($("select[name='lottrey']").val()== -1) {
                App.showTips('请选择抽奖类型!');
                return false;
            }
            if ($("#menberMobild").val() == "") {
                App.showTips('会员手机号不能为空');
                return false;
            }
            if ($("input[name='Count']").val() == 0) {
                App.showTips('增减次数为非0的数值!');
                return false;
            }
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            let rqData = {
                mallid: $("#MallID").val(),
                mobile: $("#menberMobild").val()
            }
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/ChangShaIFSLotter/GetMenberInfo",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        let msg = "确定给【";
                        if (res.data.UserName) {
                            msg += res.data.UserName;
                        }
                        else if (res.data.NickName) {
                            msg += res.data.NickName;
                        }
                        else {
                            msg += "手机号为" + res.data.Mobile;
                        }
                        msg += "】添加" + $("input[name='Count']").val() + "次" + $("select[name='lottrey']").find("option:selected").text() + "抽奖机会吗？";
                        if (confirm(msg)) {
                            let saveData = {
                                Mobile: res.data.Mobile,
                                UserName: res.data.UserName,
                                UserNickName: res.data.NickName,
                                UserID: res.data.ID,
                                LotteryId: $("select[name='lottrey']").val(),
                                LotteryName: $("select[name='lottrey']").find("option:selected").text(),
                                Count: $("input[name='Count']").val(),
                                MallID: $("#MallID").val()
                            }
                            $.ajax({
                                type: "POST",
                                data: saveData,
                                url: "/ChangShaIFSLotter/SaveData",
                                success: function (saveres) {
                                    App.unblockUI(pageContent);
                                    if (saveres.success) {
                                        App.showTips('保存成功');
                                        searchData()
                                    } else {
                                        App.showTips(saveres.msg);
                                    }
                                },
                                error: function (res) {
                                    App.unblockUI(pageContent);
                                    App.showTips('操作失败，请重试!');
                                }
                            });
                        }
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });

        });
        $(".searchButton").click(function () {
            searchData()
        });
        $(".download").click(function () {
            var rqData = "&mobile=" + $('#menberMobile').val();
            rqData += "&Creater=" + $('#Creater').val();
            rqData += "&LotterId=" + $('#sel_lotteryType').val();
            rqData += "&menberName=" + $('#menberName').val();
            rqData += "&menberCard=" + $('#menberCard').val();
            rqData += "&mallId=" + $('#MallID').val();
            window.open("/ChangShaIFSLotter/download?" + rqData)
        })
    }
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "&mobile=" + $('#menberMobile').val();
        rqData += "&Creater=" + $('#Creater').val();
        rqData += "&LotterId=" + $('#sel_lotteryType').val();
        rqData += "&menberName=" + $('#menberName').val();
        rqData += "&menberCard=" + $('#menberCard').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ChangShaIFSLotter/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });
        return false;
    }
    return {
        init: function () {
            initControll();
            searchData()
        },
        searchData: searchData
    }
}();