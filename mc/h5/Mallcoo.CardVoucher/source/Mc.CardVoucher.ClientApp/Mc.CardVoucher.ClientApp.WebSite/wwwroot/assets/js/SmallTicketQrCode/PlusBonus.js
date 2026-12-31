var bonus = {
    JumpType:3,                     //领积分
    canClick_btnGet: true,          //立即领取按钮是否可以点击（True：可以点击）
    btnGetNormal: "立即领取",       //正常的展示状态
    btnGetOK: "已领取",             //操作成功的展示状态
    btnGetError: "领取失败",        //立即领取按钮提交数据失败的文字
    btnGetWait: "提交数据中……",   //立即领取按钮提交数据等待的文字
    getDetail: function () {
        if (data.m == 1 && data.d) {
            $("#em_bonus").html(res.d.EPCount);
        }
        else {
            lottery.showFail(data);
        }

        //var postData = {
        //    ID: id,
        //    MallID: $mid,
        //    JumpType: bonus.JumpType 
        //}
        //invokeAPI($SiteDomain_API + "SmallTicketQrCode/GetSTQRCodeInfo", postData, {
        //    successCallback: function (res) {
        //        $("#em_bonus").html(res.d.EPCount);
        //    },
        //    errorCallback: function (res) {
        //        if (res.m == 613) {
        //            app.gotoPage($SiteErrorUrl + "?msg=数据不存在或积分已被别人领取&callbackUrl=" + $HomeUrl)
        //        }
        //        else if (res.m == 617) {
        //            app.gotoPage($SiteErrorUrl + "?msg=积分已过有效期，无法领取&callbackUrl=" + $HomeUrl);
        //        }
        //        else {
        //            bonus.showFail(res);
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
        $("#btn_Get").html(bonus.btnGetError);
        bonus.canClick_btnGet = false;
    },
    init: function () {
        bonus.getDetail();

        //立即领取
        $(document).tapDelegate("#btn_Get", function () {
            if (bonus.canClick_btnGet) {
                $("#btn_Get").html(bonus.btnGetWait);
                bonus.canClick_btnGet = false;
                var postData = {
                    ID: id,
                    MallID: $mid,
                    JumpType: bonus.JumpType
                }
                invokeAPI($SiteDomain_API + "SmallTicketQrCode/Use", postData, {
                    successCallback: function (res) {
                        ui_ctrl.mcDialog("领取成功", "确定");
                        $("#btn_Get").attr("class", "disabled");
                        $("#btn_Get").html(bonus.btnGetOK);
                    },
                    errorCallback: function (res) {
                        if (res.m == 663) {
                            ui_ctrl.mcAlert("<p style='Color:red;text-align:center;'>你来晚了，该积分已被别人领取啦</p>", "领取失败", null, "确定")
                            $("#btn_Get").attr("class", "disabled");
                            $("#btn_Get").html(bonus.btnGetError);
                        }
                        else if (res.m == 617) {
                            app.gotoPage($SiteErrorUrl + "?msg=积分已过有效期，无法领取&callbackUrl=" + $HomeUrl);
                        }
                        else if (res.m == 2003) {
                            ui_ctrl.mcAlert("<p style='Color:red;text-align:center;'>已达今日积分上限咯，明天再来吧</p>", "领取失败", null, "确定")
                            $("#btn_Get").attr("class", "disabled");
                            $("#btn_Get").html(bonus.btnGetError);
                        }
                        else {
                            bonus.showFail(res);
                        }
                    }
                });
            }
        })
    }
};