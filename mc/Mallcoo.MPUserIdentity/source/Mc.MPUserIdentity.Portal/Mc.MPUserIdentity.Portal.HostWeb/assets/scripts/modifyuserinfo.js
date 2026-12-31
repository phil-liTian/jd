var Info = function () {

    /* 真实姓名保存按钮 */
    var RealNameChange = function () {
        if ($("#txtRealName").val().replace(/\s/g, "") != "") {
            $("#saveRealName").attr("class", "s_btn_lg");
        } else {
            $("#saveRealName").attr("class", "s_btn_lg disable");
        }
    };

    /* 修改真实姓名 */
    var ModifyRealName = function () {
        if ($("#txtRealName").val().replace(/\s/g, "") == "")
        {
            $("#error").html("请输入真实姓名");
            $("#error").show();
            window.setTimeout(function () {
                $("#error").hide();
            }, 2000);
        } else {
            var realNa = $("#txtRealName").val();
            var rqData = {};
            rqData.ParaType = 2;
            rqData.ParaValue = realNa;
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Home/ModifyUserInfoPost",
                success: function (res) {
                    if (res.code == 1) {
                        location.href = "ConfirmInfo?callbackUrl=" + $("#hidCallBackUrl").val();
                    } else {
                        $("#error").html(res.mess);
                        $("#error").show();
                        window.setTimeout(function () {
                            $("#error").hide();
                        }, 2000);
                    }
                }, error: function (res) {

                }

            });
        }
    }
    var wait = 60;
    /* 设置倒计时 */
    var SetTime = function (o) {
        if (wait == 0) {
            o.attr("class", "");
            o.html("发送验证码");
            wait = 60;
        } else {
            o.attr("class", "disable");
            o.html(wait+"秒后重试");
            $("#lblTime").html(wait);
            wait--;
            setTimeout(function () {
                SetTime(o);
            },
            1000)
        }
    };

    /*获取手机验证码*/
    var ObtainCode = function () {
        if (!util.isMobile($("#txtmobile").val().replace(/\s/g, ""))) {
            $("#error").html("请输入正确的手机号");
            $("#error").show();
            window.setTimeout(function () {
                $("#error").hide();
            }, 2000);
        } else {
            /*发送验证码*/
            var realNa = $("#txtmobile").val();
            var rqData = {};
            rqData.Mobile = realNa;
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Home/SendSMSCode",
                success: function (res) {
                    if (res.code == 1) {
                        $("#error").html("验证码已发送");
                        $("#error").show();
                        SetTime($("#btnObtainCode"));
                        window.setTimeout(function () {
                            $("#error").hide();
                        }, 2000);
                    } else {
                        alert(res.mess);
                    }
                }, error: function (res) {

                }

            });
        }
    };

    /* 修改手机号按钮是否可点击 */
    var MobileBtnDisable = function () {
        if ($("#txtVerifi").val().replace(/\s/g, "") != "") {
            $("#saveMobile").attr("class", "s_btn_lg");
        } else {
            $("#saveMobile").attr("class", "s_btn_lg disable");
        }
    };

    /*修改手机号比对手机号验证码是否正确*/
    var ModifyMobile = function () {
        var mobile = $("#txtmobile").val().replace(/\s/g, "");
        var veriCode = $("#txtVerifi").val().replace(/\s/g, "");
        if (!util.isMobile(mobile)) {
            $("#error").html("请输入正确的手机号");
            $("#error").show();
            window.setTimeout(function () {
                $("#error").hide();
            }, 2000);
            return;
        }
        if (veriCode == "") {
            $("#error").html("请输入验证码");
            $("#error").show();
            window.setTimeout(function () {
                $("#error").hide();
            }, 2000);
            return;
        }
        var rqData = {};
        rqData.Mobile = mobile;
        rqData.VeriCode = veriCode;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Home/ModifyMobile",
            success: function (res) {
                if (res.code == 1) {
                    location.href = "ConfirmInfo?callbackUrl=" + $("#hidCallBackUrl").val();
                } else {
                    $("#error").html(res.mess);
                    $("#error").show();
                    window.setTimeout(function () {
                        $("#error").hide();
                    }, 2000);
                }
            }, error: function (res) {

            }
        });
    };


    /* 初始化 */
    var handForm = function () {
        /* 选择修改的类型 */
        var type = $("#hidType").val();
        switch (type) {
            case "1"://真实姓名
                $("#divRealName").show();
                $("#divPhoneNumber").hide();
                break;
            case "2"://手机号
                $("#divRealName").hide();
                $("#divPhoneNumber").show();
                break;
        };

        /* 真实姓名保存 */
        $("#saveRealName").click(function () {
            ModifyRealName();
        });

        /*获取验证码*/
        $("#btnObtainCode").click(function () {
            ObtainCode();
        });
         
        /* 保存手机号 */
        $("#saveMobile").click(function () {
            ModifyMobile();
        });
    };

    return {
        init: function () {
            handForm();            
        },
        RealNameChange: RealNameChange,
        MobileBtnDisable: MobileBtnDisable
    }
}();