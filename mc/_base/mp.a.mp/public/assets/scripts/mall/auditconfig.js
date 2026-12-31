var AuditConfig = function () {
    var formCardVoucher = $('#formCardVoucher');

    var LoadMallCardSetting = function () {
        var rqData = "mallID=" + $("#MallID").val();
        var pageContent = $('#mallcardsetting');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: CallUrl.clientUserUrl + "/Service/MallCardSettingAudit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#mallcardsetting").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("卡配置加载失败!");
            }
        });
    }

    ///启用微信券体系
    var changeWX = function () {
        if ($("#IsWXCoupon").is(":checked")) {
            $("#divwx").slideDown();
        } else {
            $("#divwx").slideUp();
        }
    }
    ///启用口令核销
    var changeCD = function () {
        if ($("#IsPwdForVerify").is(":checked")) {
            $("#divpass").slideDown();
        } else {
            $("#divpass").slideUp();
        }
    }


    return {
        init: function () {
            //LoadMallCardSetting();
            changeWX();
            changeCD();
        }
    };
}();