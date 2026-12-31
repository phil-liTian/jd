var Login = function () {
    var postLogin = function () {
        var userName = $("#username").val().replace(/\s/g, "");
        var password = $("#password").val().replace(/\s/g, "");
        if (userName == "" || password == "") {
            $('#modal_tip_body').html("用户名或密码不能为空！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000);
            return false;
        }
        if (password.length < 6) {
            $('#modal_tip_body').html("密码不能少于六位！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000);
            return false;
        }
        var ispersistent = $("#idivCheck").attr('checked') == "checked";
        //var rqData = "username=" + escape(userName);
        //rqData += "&password=" + password;
        //rqData += "&ispersistent=" + ispersistent;

        //if (isCrossDomain) {
        //    rqData += "&isCrossDomain=true"
        //}
        Metronic.startPageLoading({ "message": "登录中..." })
        var secret = CryptoJS.secret(password).toString();
        $.ajax({
            type: "POST",
            data: {
                username: userName,
                password: secret,
                ispersistent: ispersistent,
                isCrossDomain: isCrossDomain
            },
            url: "/Home/PostLogin",
            success: function (res) {
                if (res != null && res != "") {
                    var mallID = res.mallID;
                    var mobile = res.mobile;
                    var isCheckPhoneForLogin = res.IsCheckPhoneForLogin;
                    var isCheckAuthCode = res.isCheckAuthCode;
                    var isPersistent = res.isPersistent;
                    var persistentDays = res.persistentDays;
                    var pwd = res.passWord;
                    if (res.success) {
                        $(".page-loading span").html("页面跳转中...");
                        var tourl = $("#callbackUrl").val();
                        if (tourl != "") {
                            if (isCrossDomain) {
                                //跨域加Ticket
                                var url = util.addUrlParams(tourl, {
                                    ticket: res.ticket
                                });
                                if (isCheckPhoneForLogin && mallID > 0) {

                                    window.location.href = "/Check/Login?url=" + encodeURIComponent(url);
                                }
                                else if (isCheckAuthCode) {
                                    window.location.href = "/Check/AuthCode?url=" + encodeURIComponent(url);
                                }
                                else {
                                    window.location.href = safeUrl(url);
                                }
                            }
                            else {
                                if (isCheckPhoneForLogin && mallID > 0) {
                                    window.location.href = "/Check/Login?url=" + encodeURIComponent(tourl);
                                }
                                else if (isCheckAuthCode) {
                                    window.location.href = "/Check/AuthCode?url=" + encodeURIComponent(tourl);
                                }
                                else {
                                    window.location.href = safeUrl(tourl);
                                }
                            }
                        } else {
                            window.location.href = "/";
                        }
                    }
                    else if (res.firstLogin)//首次登录，跳转到修改页面页面
                    {
                        var callbackUrl = $("#callbackUrl").val().replace("#", "");
                        var url = "/Home/PasswordChange?callbackUrl=" + encodeURIComponent(callbackUrl) + "&isFirst=true";
                        if (res.forceModifyPw == 1) {
                            //强制修改密码
                            url = "/Home/PasswordChange?callbackUrl=" + encodeURIComponent(callbackUrl) + "&isFirst=false&isForceModifyPW=true";
                        }
                        if (isCheckPhoneForLogin && mallID > 0) {
                            if (res.forceModifyPw == 1) {
                                window.location.href = "/Check/Login?url=" + encodeURIComponent(url) + "&isForceModifyPW=true";
                            }
                            else {
                                window.location.href = "/Check/Login?firstLogin=true&url=" + encodeURIComponent(url);
                            }
                        } else if (isCheckAuthCode) {
                            if (res.forceModifyPw == 1) {
                                window.location.href = "/Check/AuthCode?url=" + encodeURIComponent(url) + "&isForceModifyPW=true";
                            } else {
                                window.location.href = "/Check/AuthCode?firstLogin=true&url=" + encodeURIComponent(url);
                            }
                        } else {
                            window.location.href = safeUrl(url);
                        }

                    }
                    else {
                        $('#modal_tip_body').html(res.err);
                        $('#modal_tip').modal('show');
                        Metronic.stopPageLoading();
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                    }
                }
            },
            error: function (res) {
                Metronic.stopPageLoading();

                $('#modal_tip_body').html('登录失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    }

    var CheckSel = function () {
        if ($(".bein").hasClass("cur")) {
            $(".bein").removeClass("cur");
        } else {
            $(".bein").addClass("cur");
        }
    }

    var handleLogin = function () {
        $('.indexbd input').keypress(function (e) {
            if (e.which == 13) {
                e.preventDefault();
                postLogin();
            }
        });

        $('#btnLogin').click(function () {
            postLogin();
        });

        $('#idivCheck').click(function () {
            CheckSel();
        });
        //找回密码
        $("#btnForgetPwd").click(function () {
            window.location.href = "/home/RetrievePwd?callbackUrl=" + $("#callbackUrl").val();
        });

        $("#input_clear").click(function () {
            if ($("#password").attr("type") == "password") {
                $("#password").attr("type", "text");
                $("#input_clear").removeClass('glyphicon-eye-close').addClass('glyphicon-eye-open');
            } else {
                $("#password").attr("type", "password");
                $("#input_clear").removeClass('glyphicon-eye-open').addClass('glyphicon-eye-close');
            }
        });
    }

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

    return {
        //main function to initiate the module
        init: function () {

            handleLogin();

            //$.backstretch([

            //    "assets/img/bg/5.jpg",
            //    "assets/img/bg/4.jpg"
            //], {
            //    fade: 1000,
            //    duration: 6000
            //});

        }

    };

}();