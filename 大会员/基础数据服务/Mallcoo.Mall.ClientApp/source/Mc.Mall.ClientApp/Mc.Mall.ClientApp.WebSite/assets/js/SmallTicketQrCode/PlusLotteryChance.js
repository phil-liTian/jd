var lottery = {
    JumpType: 1,                     //领抽奖机会
    canClick_btnGet: true,          //立即领取按钮是否可以点击（True：可以点击）
    lotteryUrl: "",                 //抽奖页面跳转地址
    isUse: false,                   //该小票二维码是否可用（True：可用）（可用当作可以领取，其它当作不能领取）
    btnGetNormal: "立即领取",       //正常的展示状态
    btnGetOK: "已领取",             //操作成功的展示状态
    btnGetError: "领取失败",        //立即领取按钮提交数据失败的文字
    btnGetWait: "提交数据中……",   //立即领取按钮提交数据等待的文字
    getDetail: function () {
        if (data.m == 1 && data.d) {
            $("#p_count").html(data.d.EPCount);
            $("#p_name").html(data.d.Name);
            //抽奖跳转地址拼接
            lotteryUrl = $Site_Lottery + $mid + "/?biid=" + data.d.ThirdPartyID +"&_needLogin=1";

            lottery.isUse = true;
        }
        else {
            lottery.showFail(data);
        }

        //var postData = {
        //    ID: id,
        //    MallID: $mid,
        //    JumpType: lottery.JumpType 
        //}
        //invokeAPI($SiteDomain_API + "SmallTicketQrCode/GetSTQRCodeInfo", postData, {
        //    successCallback: function (res) {
        //        $("#p_count").html(res.d.EPCount);
        //        $("#p_name").html(res.d.Name);
        //        //抽奖跳转地址拼接
        //        lotteryUrl = $Site_Lottery + $mid + "/?biid=" + res.d.ThirdPartyID;

        //        lottery.isUse = true;
        //    },
        //    errorCallback: function (res) {
        //        if (res.m == 613) {
        //            app.gotoPage($SiteErrorUrl + "?msg=数据不存在或机会已被别人领取&callbackUrl=" + $HomeUrl)
        //        }
        //        else if (res.m == 617) {
        //            app.gotoPage($SiteErrorUrl + "?msg=机会已过有效期，无法领取&callbackUrl=" + $HomeUrl);
        //        }
        //        else {
        //            lottery.showFail(res);
        //        }
        //    }
        //});
    },
    showFail: function (res, message) {
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            ui_ctrl.showError(errMsg(res));
        }
        $("#btn_Get").attr("class", "disabled");
        $("#btn_Get").html(lottery.btnGetError);
        lottery.canClick_btnGet = false;
    },
    init: function () {
        lottery.getDetail();

        //立即领取
        $(document).tapDelegate("#btn_Get", function () {
            if (lottery.canClick_btnGet) {
                $("#btn_Get").html(lottery.btnGetWait);
                lottery.canClick_btnGet = false;
                var postData = {
                    ID: id,
                    MallID: $mid,
                    JumpType: lottery.JumpType
                }
                invokeAPI($SiteDomain_API + "SmallTicketQrCode/Use", postData, {
                    successCallback: function (res) {
                        ui_ctrl.mcDialog("领取成功", "去抽奖", function () {
                            app.gotoPage(lotteryUrl);
                        }, "关闭");
                        $("#btn_Get").attr("class", "disabled");
                        $("#btn_Get").html(lottery.btnGetOK);

                        lottery.isUse = false;
                    },
                    errorCallback: function (res) {
                        if (res.m == 663) {
                            ui_ctrl.mcAlert("<p style='Color:red;text-align:center;'>你来晚了，该机会已被别人领取</p>", "领取失败", null, "确定")
                            $("#btn_Get").attr("class", "disabled");
                            $("#btn_Get").html(lottery.btnGetError);
                            lottery.isUse = false;
                        }
                        else if (res.m == 617) {
                            app.gotoPage($SiteErrorUrl + "?msg=机会已过有效期，无法领取&callbackUrl=" + $HomeUrl);
                        }
                        else {
                            lottery.showFail(res);
                        }
                    }
                });
            }
        })

        //查看抽奖
        $(document).tapDelegate("#div_View", function () {
            if (lottery.isUse) {
                ui_ctrl.mcDialog("你还没有领取抽奖机会哦", "我先随便看看", function () {
                    app.gotoPage(lotteryUrl);
                }, "关闭");
            }
            else {
                app.gotoPage(lotteryUrl);
            }
        });
    }
};