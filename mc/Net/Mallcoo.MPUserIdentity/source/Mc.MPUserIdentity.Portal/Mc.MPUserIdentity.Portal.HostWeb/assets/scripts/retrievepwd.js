var RetrievePwd = function () {

    /*判断是否手机号*/
    var isMobile = function (value) {
        var tMobile = /^1[0-9]\d{9}$/;
        if (value != undefined && value != "" && tMobile.test(value)) {
            return true;
        }
        else return false;
    }

    /* 倒计时 */
    var wait = 60;
    /* 设置倒计时 */
    var SetTime = function (o) {
        if (wait <= 0) {
            o.attr("disabled", false);
            o.val("发送验证码");
            $("#btnSendVCode").attr("style", "background-color:#337ab7;color: white;");
            wait = 60;
        } else {
            $("#btnSendVCode").attr("style", "background-color:gray;color: white;");
            o.attr("disabled", true);
            o.val(wait + "秒后重试");
            wait--;
            setTimeout(function () {
                SetTime(o);
            },
            1000)
        }
    };

    /**
     发送验证码
    */
    var sendVcode = function () {
        $("#btnSendVCode").attr("disabled", true)
        var postData = validateData(true);
        //发送验证码的存储手机号与用户名 修改密码的时候对比 发生变更则不让修改         
        if (!postData) {
            $("#btnSendVCode").attr("disabled", false)
            return;
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Home/SendBackendUserVcode",
            success: function (res) {
                //Metronic.stopPageLoading();
                if (res.code == 1) {
                    SetTime($("#btnSendVCode"));
                    //成功
                    $("#hidUserName").val($("#txt_UserName").val());
                    $("#hidUserMobile").val($("#txt_Mobile").val());
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                } else {
                    //失败
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            },
            error: function (res) {
               // Metronic.stopPageLoading();

                $('#modal_tip_body').html('发送失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        })
    };

    /**
     确认修改密码
    */
    var modifyPassWord = function () {
        $("#btnSave").attr("disabled", true)
        var postData = validateData(false);      
        if (!postData) {
            $("#btnSave").attr("disabled", false);
            return;
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Home/ModifyPasswordByMobile",
            success: function (res) {
                if (res.code == 1) {                   
                    //成功                  
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        //修改成功之后跳转到登录界面
                        window.location.href = "/home/Login?callbackUrl=" + $("#callbackUrl").val();
                    }, 1000);
                } else {
                    //失败
                    $("#btnSave").attr("disabled", false);
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            },
            error: function (res) {
                $("#btnSave").attr("disabled", false);
                $('#modal_tip_body').html('发送失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        })
    };

    /**
     点击按钮之前参数判断
     @isSendVCode 是否发送验证码 true:是;false:否;
    */
    var validateData = function (isSendVCode) {
        var retrieveData = {};
        var _userName = $("#txt_UserName").val().replace(/\s/g, "");
        if (_userName == "") {
            $("#modal_tip_body").html("用户名不能为空！");
            $("#modal_tip").modal('show');
            return false;
        }
        retrieveData.UserName = _userName;
        var _userPhone = $("#txt_Mobile").val().replace(/\s/g, "");
        if (_userPhone == "") {
            $("#modal_tip_body").html("手机号不能为空！");
            $("#modal_tip").modal('show');
            return false;
        }
        //验证手机号格式
        if (!isMobile) {
            $("#modal_tip_body").html("请输入正确的手机号！");
            $("#modal_tip").modal('show');
            return false;
        }
        retrieveData.Mobile = _userPhone;
        //如果不是点击发送验证码按钮，验证码与密码需要验证
        if (!isSendVCode) {
            //首先判断获取验证码的手机号与用户名与现在的是否一致
            if ($("#hidUserName").val().replace(/\s/g, "") != _userName) {
                $("#modal_tip_body").html("获取验证码时的用户名与现在的用户名不一致！");
                $("#modal_tip").modal('show');
                return false;
            }
            if ($("#hidUserMobile").val().replace(/\s/g, "") != _userPhone) {
                $("#modal_tip_body").html("获取验证码时的手机号与现在的手机号不一致！");
                $("#modal_tip").modal('show');
                return false;
            }
            var _vcode = $("#txt_VCode").val().replace(/\s/g, "");
            if (_vcode == "") {
                $("#modal_tip_body").html("验证码不能为空！");
                $("#modal_tip").modal('show');
                return false;
            }
            retrieveData.VeriCode = _vcode;
            var _password = $("#txt_Password").val().replace(/\s/g, "");
            if (_password == "") {
                $("#modal_tip_body").html("密码不能为空！");
                $("#modal_tip").modal('show');
                return false;
            }
            retrieveData.UserPassport = _password;
            var _confirmpassword = $("#txt_ConfirmPassword").val().replace(/\s/g, "");
            if (_password != _confirmpassword) {
                $("#modal_tip_body").html("两次输入密码不一致！");
                $("#modal_tip").modal('show');
                return false;
            }
            retrieveData.UserPassportTwo = _confirmpassword;
        }
        return retrieveData;
    };

    /**
    初始化
    */
    var handForm = function () {
        $("#btnSendVCode").click(function () {
            sendVcode();
        });
        /**
        修改密码
        */
        $("#btnSave").click(function () {
            modifyPassWord();
        });
    };

    return {
        init: function () {
            handForm();
        }
    }
}();