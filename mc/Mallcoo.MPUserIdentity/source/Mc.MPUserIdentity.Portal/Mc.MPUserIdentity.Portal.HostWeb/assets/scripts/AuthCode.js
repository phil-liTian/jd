var AuthCode = function () {
    var postCode = function (isbind) {
        var postdata = {};
        if (isbind) {
            //绑定框的code
            postdata.code = $("#bindCode").val();
        } else {
            //验证框的code
            postdata.code = $("#verifycode").val();
        }
        if (!postdata.code) {
            alert("请输入6位数字验证码");
            return;
        }
        postdata.secretKey = $("#secretKey").val();
        postdata.isBind = isbind;
        postdata.firstLogin = false;
        var Login = Tools.GetParam("firstLogin");
        if (!!Login) {
            postdata.firstLogin = true;
        }
        $.ajax({
            type: "POST",
            data: postdata,
            url: "/Check/ChecGooglekCode",
            success: function (res) {
                if (res.success) {
                    if (isbind) {
                        showhide(2);
                        countdown();
                    } else {
                        callback();
                    }
                } else {
                    alert(res.message);
                }
            },
            error: function (res) {
                alert("验证失败");
            }
        });
    };
    //弹窗提示
    var alert = function (message) {
        $('#modal_tip_body').html(message);
        $('#modal_tip').modal('show');
        Metronic.stopPageLoading();
        setTimeout(function () {
            $("#modal_tip").modal("hide");
        }, 2000);
    }

    //跳转倒计时
    var countdown = function () {
        var n = 3;
        setInterval(function () {
            $("#autocallback").html("" + n-- + " 秒后自动跳转");
            if (n == 0) {
                callback();
            }
            if (n < 1) {
                n = 1;
            }
        }, 1000);
    }

    //切换显示
    var showhide = function (index) {
        $("ul li").removeClass('active');
        $(".page").hide();
        $("ul li:eq(" + index + ")").addClass('active');
        if (index == 0) {
            $(".qrcode").show();
        }
        if (index == 1) {
            $(".getcode").show();
        }
        if (index == 2) {
            $(".bindsuccess").show();
        }
    }

    //回调
    var callback = function () {
        window.location.href = safeUrl(decodeURIComponent(Tools.GetParam("url")));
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

    var handle = function () {
        //下一步
        $("#btnnext").click(function () {
            showhide(1);
        });
        //上一步
        $("#btnprev").click(function () {
            showhide(0);
        });
        //绑定
        $("#btnSumit").click(function () {
            postCode(true);
        });
        //令牌验证
        $("#btnConfirm").click(function () {
            postCode(false);
        });
        document.onkeydown = function (e) {
            // 兼容FF和IE和Opera
            var theEvent = window.event || e;
            var code = theEvent.keyCode || theEvent.which || theEvent.charCode;
            if (code == 13) {
                var code = $("#bindCode").val();
                if (code) {
                    postCode(true);
                } else {
                    postCode(false);
                }
            }
        }
    }

    return {
        init: function () {
            handle();
            window.callback = callback;
        }
    };

}();