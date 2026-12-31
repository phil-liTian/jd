var CouponConfigEdit = function () {
    /**
     * 获取优惠配置
     * */
    var getConfigSet = function () {
        var postData = {
            mallID : Tools.GetParam("mallID")
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/vip/PpreferentialConfig/GetCouponConfig",
            success: function (res) {
                if (res.Code == 1) {
                    showConfig(res.Data);
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取券优惠规则配置异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };

    var showConfig = function (data) {
        $("#hidId").val(data.ID);
        doToggle("checkIsIntellegent", data.IsIntellegent);
        MpTools.selectRadioV2("CouponLimitType", data.CouponLimitType, "divCouponLimitType");
        if (data.CouponLimitType == 1) {
            $("#txtLimitByTicket").attr("readOnly", true);
            $("#txtLimitByDay").attr("readOnly", false);
            $("#txtLimitByDay").val(data.CouponUseNumber);
            $("#txtLimitByTicket").val("");
        } else if (data.CouponLimitType == 2) {
            $("#txtLimitByTicket").attr("readOnly", false);
            $("#txtLimitByDay").attr("readOnly", true);
            $("#txtLimitByTicket").val(data.CouponUseNumberEverytime);
            $("#txtLimitByDay").val("");
        } else {
            $("#txtLimitByTicket").attr("readOnly", true);
            $("#txtLimitByDay").attr("readOnly", true);
            $("#txtLimitByDay").val("");
            $("#txtLimitByTicket").val("");
        }
    }

    var couponLimitTypeChange = function () {
        $("#divCouponLimitType [name='CouponLimitType']").live("change", function () {
            var checkValue = $("#divCouponLimitType [name='CouponLimitType']:checked").val();            
            if (checkValue == "1") {
                $("#txtLimitByTicket").attr("readOnly", true);
                $("#txtLimitByDay").attr("readOnly", false);
                $("#txtLimitByDay").val("");
                $("#txtLimitByTicket").val("");
            } else if (checkValue == "2") {
                $("#txtLimitByTicket").attr("readOnly", false);
                $("#txtLimitByDay").attr("readOnly", true);
                $("#txtLimitByDay").val("");
                $("#txtLimitByTicket").val("");
            } else {
                $("#txtLimitByTicket").attr("readOnly", true);
                $("#txtLimitByDay").attr("readOnly", true);
                $("#txtLimitByDay").val("");
                $("#txtLimitByTicket").val("");
            }
        });
    }

    var saveCouponConfig = function () {
        var checkValue = $("#divCouponLimitType [name='CouponLimitType']:checked").val();
        var dayLimit = $("#txtLimitByDay").val();
        var ticketLimit = $("#txtLimitByTicket").val();
        if (checkValue == "1") {
            if (dayLimit == "" || dayLimit == "0") {
                App.showTips("请输入每天可用券数量限制");
                return;
            }
            ticketLimit = 0;
        } else if (checkValue == "2") {
            if (ticketLimit == "" || ticketLimit == "0") {
                App.showTips("请输入每单可用券数量限制");
                return;
            }
            dayLimit = 0;
        } else {
            checkValue = 0;
        }
        var postData = {
            mallID: Tools.GetParam("mallID"),
            CouponType: 1,
            CouponLimitType: checkValue,
            CouponUseNumber: dayLimit,
            CouponUseNumberEverytime: ticketLimit,
            IsIntellegent: $("#checkIsIntellegent").is(":checked")
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/vip/PpreferentialConfig/EditCouponRightsSet",
            success: function (res) {
                res.Code == 1 ? App.showTips("设置成功") : App.showTips(res.Message);
                window.location.href = "/a/vip/PpreferentialConfig/Index?mallID=" + Tools.GetParam("mallID") +"&groupID=1";
            },
            error: function (res) {
                $('#modal_tip_body').html("设置券优惠规则配置异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    }

    /**
     * 初始化
     * */
    var handForm = function () {
        $("#btn_Save").click(function () {
            saveCouponConfig();
        });
        getConfigSet();

        couponLimitTypeChange();
    }

    return {
        init: function () {
            handForm();
        }
    }

}();