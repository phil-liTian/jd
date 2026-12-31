var PCUserInfo = function () {
    /* 填写手机号之后 发送验证码按钮出现 */
    var showSendCode = function () {
        if ($("#txtMobile").val().replace(/\s/g, "") != "") {
            $("#btnVerifi").attr("disabled", false);
            $("#btnVerifi").attr("style", "background-color:#337ab7;width: 120px;color: white;font-size:14px;");
        } else {
            $("#btnVerifi").attr("disabled", true);
            $("#btnVerifi").attr("style", "background-color:gray;width: 120px;color: white;font-size:14px;");
        }
    };
    /*判断是否手机号*/
    var isMobile = function (value) {
        var tMobile = /^1[0-9]\d{9}$/;
        if (value != undefined && value != "" && tMobile.test(value)) {
            return true;
        }
        else return false;
    }
    /* 弹出修改手机号按钮 */
    var showModifyMobileDiv = function () {
        $("#myModal").modal('show');
    };

    /* 初始化上传 */
    var handleUploadify = function () {
        var folder = "sp_mall";
        App.uploadifive("AvatarUploadify", "修改图片", 56, 25, "divQueueForUploadify", folder, 1, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 200 || ph != 200) {
                            //ShowError("请上传200像素*200像素的图片");
                            $("#modalTipsContent").html("请上传200像素*200像素的图片");
                            $("#modalTips").modal('show');
                            $("#txtMobile").attr('readOnly', false);
                            window.setTimeout(function () {
                                $("#modalTips").modal('hide');
                            }, 2000);
                            return false;
                        }
                        $("#imgAvatar").attr("src", App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 500, 1));
                        $("#txtUserImg").val(folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    /* 倒计时 */
    var wait = 60;
    /* 设置倒计时 */
    var SetTime = function (o) {
        if (wait <= 0) {
            o.attr("disabled", false);
            o.val("发送验证码");
            $("#btnVerifi").attr("style", "background-color:#337ab7;width: 120px;color: white;font-size:14px;");
            wait = 60;
        } else {
            $("#btnVerifi").attr("style", "background-color:gray;width: 120px;color: white;font-size:14px;");
            o.attr("disabled", true);
            o.val(wait + "秒后重试");
            wait--;
            setTimeout(function () {
                SetTime(o);
            },
                1000)
        }
    };

    /* 点击发送验证码按钮 */
    var sendCode = function () {
        //$("#txtMobile").attr('readOnly', true);
        var mobile = $("#txtMobile").val().replace(/\s/g, "");//判断手机号是否正确
        if (!isMobile(mobile)) {
            $("#modalTipsContent").html("请输入正确的手机号");
            $("#modalTips").modal('show');
            $("#txtMobile").attr('readOnly', false);
            window.setTimeout(function () {
                $("#modalTips").modal('hide');
            }, 2000);
        } else {
            /*发送验证码*/
            var rqData = {};
            rqData.Mobile = mobile;
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Home/SendSMSCode",
                success: function (res) {
                    if (res.code == 1) {
                        $("#btnVerifi").attr("style", "background-color:gray;width: 120px;color: white;");
                        //$("#modalTipsContent").html("验证码已发送");
                        //$("#modalTips").modal('show');
                        SetTime($("#btnVerifi"));
                        //$("#txtMobile").attr('readOnly', false);
                        //window.setTimeout(function () {
                        //    $("#modalTips").modal('hide');
                        //}, 2000);
                    } else {
                        alert(res.mess);
                    }
                }, error: function (res) {
                    $("#btnVerifi").attr("disabled", false);
                    $("#txtMobile").attr('readOnly', false);
                }

            });
        }
    };

    /* 填写验证码按钮之后确定按钮可用 */
    var showSureBtn = function () {
        if ($("#txtCode").val().replace(/\s/g, "") != "") {
            $("#btnModifyMobile").attr("disabled", false);
        } else {
            $("#btnModifyMobile").attr("disabled", true);
        }
    };

    /* 点击确认修改手机号的按钮 */
    var ModifyMobile = function () {
        var mobile = $("#txtMobile").val().replace(/\s/g, "");
        var veriCode = $("#txtCode").val().replace(/\s/g, "");
        if (!isMobile(mobile)) {
            $("#modalTipsContent").html("请输入正确的手机号");
            $("#modalTips").modal('show');
            window.setTimeout(function () {
                $("#modalTips").modal('hide');
            }, 2000);
            return;
        }
        if (veriCode == "") {
            $("#modalTipsContent").html("请输入验证码");
            $("#modalTips").modal('show');
            window.setTimeout(function () {
                $("#modalTips").modal('hide');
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
                    $("#lblMobile").html(mobile);//把展示的手机号修改为之后的值
                    /* 关闭弹出层并且把详细页面展示的手机号修改为新的手机号 */
                    $("#myModal").modal('hide');
                    $("#txtMobile").val("");
                    $("#txtCode").val("");
                    $("#txtMobile").attr('readOnly', false);
                    $("#btnVerifi").attr("style", "background-color:gray;width: 120px;color: white;font-size:14px;");
                } else {
                    $("#modalTipsContent").html(res.mess);
                    $("#modalTips").modal('show');
                    window.setTimeout(function () {
                        $("#modalTips").modal('hide');
                    }, 2000);
                }
            }, error: function (res) {

            }
        });
    };

    /* 点击取消修改手机号按钮 */
    var hidModifyMobileDiv = function () {
        /* 直接关闭弹出层 */
    };

    /* 点击修改帐号信息按钮 */
    var ModifyUserInfo = function () {
        /* 
         修改头像与真实姓名
        */
        var userImg = $("#txtUserImg").val();
        var realName = $("#txtRealName").val();
        var postData = {};
        postData.UserID = $("#hidUserID").val();
        postData.RealName = realName;
        postData.UserImg = userImg;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Home/ModifyMPUserInfo",
            success: function (res) {
                if (res.code == 3) {
                    $('#modalTipsContent').html(res.mess);
                    $('#modalTips').modal('show');

                    setTimeout(function () {
                        $('#modalTips').modal('hide');
                        window.location.href = safeUrl($("#hidCallBackUrl").val());
                    }, 2000)
                } else {
                    var message = res.code == 1 ? "用户信息修改成功！" : res.mess;
                    if (res.code == 1) {
                        window.location.href = safeUrl($("#hidCallBackUrl").val());
                    } else {
                        $('#modalTipsContent').html(message);
                        $('#modalTips').modal('show');
                        setTimeout(function () {
                            $('#modalTips').modal('hide');
                        }, 3000);
                    }

                }
            }, error: function (res) {

            }
        });

    };

    var safeUrl = function (url) {
        var domain = document.domain;
        var env = "";
        if (domain.indexOf("mp-t.mallcoo.cn") >= 0) {
            env = "-t";
        } else if (domain.indexOf("mp-p.mallcoo.cn") >= 0) {
            env = "-p";
        }
        if (url.indexOf("mallcoo.cn") >= 0) {
            return url;
        } else {

            return "https://mp" + env + ".mallcoo.cn/a/commpage/nosafe?callbackurl=" + encodeURIComponent(url);
        }
    }

    /* 初始化数据 */
    var handForm = function () {
        /* 发送验证码 */
        $("#btnVerifi").click(function () {
            sendCode();
        });
        /*修改手机号*/
        $("#btnModifyMobile").click(function () {
            ModifyMobile();
        });
        /* 修改帐号信息 */
        $("#btnModifyUserInfo").click(function () {
            ModifyUserInfo();
        });
        /**/
        $("#btnMobileTips").click(function () {
            showModifyMobileDiv();
        });
        /* 图片 */
        handleUploadify();
    };

    /* 初始 */
    return {
        init: function () {
            handForm();
        },
        showSendCode: showSendCode,
        showSureBtn: showSureBtn
    }
}();