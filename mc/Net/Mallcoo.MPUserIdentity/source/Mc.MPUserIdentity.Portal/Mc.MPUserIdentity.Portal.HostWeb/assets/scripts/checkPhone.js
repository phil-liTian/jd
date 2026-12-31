var CheckPhone = function () {

    //获取验证码
    var getCode = function () {
        var $mid = $("#mallID").val();
        var mobile = $("#phone").val();
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        if ($("#getCode").hasClass('disabled')) { return false }
        var postData = { Mobile: mobile, MallID: $mid, SMSType: 2, Scene: 4, GraphicType: 2, Keyword: keyword, GraphicVCode: "" };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Check/GetCode",
            success: function (res) {
                if (res.code == 1) {
                    countdown();
                    alert("发送验证码成功");
                } else {
                    alert(res.message);
                }

            }, error: function (res) {
                switch (res.code) {
                    case 332:
                        alert(res.message);
                        break;
                    default:
                        alert(res.message);
                        break;
                }

            }
        });

    }

    //校验验证码并登录
    var login = function () {
        var $mid = $("#mallID").val();
        var mobile = $("#phone").val();
        var code = $("#password").val();
        var firstLogin = false;
        var Login = Tools.GetParam("firstLogin");
        if (!!Login) {
            firstLogin = true;
        }
        if (code == "" || code == null) {
            alert("请输入验证码");
            return;
        }
        var requestData = {
            MallID: $mid,
            Mobile: mobile,
            VCode: code,
            SMSType: 2,
            OauthID: null,
            Pwd: '',
            LoginType: 2,
            Keyword: "",
            Scene: 4,
            GraphicVCode: ""
        };
        $.ajax({
            type: "POST",
            data: {
                "request": requestData,
                "userName": "",
                "passWord": "",
                "isPersistent": false,
                "persistentDays": 30,
                "firstLogin": firstLogin
            },
            url: "/Check/CheckCode",
            success: function (res) {
                if (res.code == 1) {
                    window.location.href = safeUrl(decodeURIComponent(Tools.GetParam("url")));
                } else {
                    alert(res.message);
                }

            }, error: function (res) {
                switch (res.code) {
                    case 329://手机号不存在
                        alert("手机号不存在");
                        break;
                    case 312:
                    case 328:
                        alert("您的验证码错误");
                        break;
                    case 330:
                        alert("您的账号已冻结");
                        break;
                    case 331:
                        alert("您的账号已删除");
                        break;
                    default:
                        alert("错误代码:" + res.status);
                        break;
                }

            }
        });

    }

    var alert = function (message) {
        $('#modal_tip_body').html(message);
        $('#modal_tip').modal('show');
        Metronic.stopPageLoading();
        setTimeout(function () {
            $("#modal_tip").modal("hide");
        }, 2000);
    }
    //验证码倒计时
    var countdown = function () {
        var n = 60;
        lib.hideError();
        $("#getCode").addClass('disabled');
        var t = setInterval(function () {
            if (n == 0) {
                clearInterval(t);
                $("#getCode").html("发送验证码");
                $("#getCode").removeClass('disabled');
                n = 60;
                return false;
            }
            $("#getCode").html("" + n-- + " 秒后重试");
        }, 1000);
    }
    var handleLogin = function () {
        var phone = $("#phone").val();
        if (phone == "" || phone == null || phone == "null") {
            $("#phone").attr("disabled", false);
        } else {
            $("#phone").val(phone);
        }


        $('.indexbd input').keypress(function (e) {
            if (e.which == 13) {
                e.preventDefault();
                login();
            }
        });

        $('#getCode').click(function () {
            getCode();
        });
        $('#btnLogin').click(function () {
            login();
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

        init: function () {

            handleLogin();

        }

    };

}();