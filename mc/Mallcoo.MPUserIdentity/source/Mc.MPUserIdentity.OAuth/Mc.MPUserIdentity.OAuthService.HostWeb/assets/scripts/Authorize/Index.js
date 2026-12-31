/// <reference path="../../plugins/jquery-1.10.2.min.js" />
/// <reference path="../app.js" />
jQuery(document).ready(function () {
    Index.init();
});

var Index = {
    //初始化
    init: function () {
        //判断是否登录
        if (Index.isLogin && Index.redirect_Uri != "-1") {
            $("#div_AuthorizeLogin").hide();
            $("#div_Authorize").show();
            $("#div_Error").hide();
            $("#a_Authorize").click(function () {
                Index.Authorize();
            });
        } else if(!Index.isLogin &&Index.redirect_Uri == "-1") {
            $("#div_AuthorizeLogin").hide();
            $("#div_Authorize").hide();
            $("#div_Error").show();            
        } else {
            $("#div_AuthorizeLogin").show();
            $("#div_Authorize").hide();
            $("#div_Error").hide();
            $("#a_AuthorizeLogin").click(function () {
                Index.AuthorizeLogin();
            });
        }
    },
    //是否在已经登录过
    isLogin: true,
    //回调地址
    redirect_Uri: "",
    //登录
    AuthorizeLogin: function () {
        /*
         * 表单验证
         */
        if ($("#txt_LoginId").val() == "") {
            Index.isShowError(1, "用户名不能为空");
            return false;
        }

        if ($("#txt_LoginPwd").val() == "") {
            Index.isShowError(2, "密码不能为空");
            return false;
        }

        if ($("#txt_LoginPwd").val().length < 6) {
            Index.isShowError(2, "密码不得小于6位");
            return false;
        }
        Index.isShowError(0);

        //移除授权登录按钮点击事件
        $("#a_AuthorizeLogin").unbind("click");

        var postData = {};
        postData.AppId = Tools.GetParam("AppId");
        postData.LoginId = $("#txt_LoginId").val().trim();
        postData.LoginPwd = $("#txt_LoginPwd").val().trim();
        postData.Redirect_Uri = Tools.GetParam("Redirect_Uri");

        $.ajax({
            type: "Post",
            dataType: "json",
            data: postData,
            url: "/Authorize/AuthorizeLogin/",
            success: function (res) {
                //判断是否操作成功
                if (res.success) {
                    //重定向到指定页面
                    window.location.href = res.Redirect_Uri;
                } else {
                    Index.isShowError(3, res.err);
                    $("#a_AuthorizeLogin").click(function () {
                        Index.AuthorizeLogin();
                    });
                }
            },
            error: function (res, b, c) {
                Index.isShowError(3, "网络异常，操作失败！请重试...");
                $("#a_AuthorizeLogin").click(function () {
                    Index.AuthorizeLogin();
                });
            }
        });
    },
    //是否显示错误消息
    isShowError: function (type, msg) {
        switch (type) {
            case 1:
                $("#span_Login_LoginId").text(msg).show();
                $("#span_Login_LoginPwd").hide();
                $("#span_Login_Error").hide();
                break;
            case 2:
                $("#span_Login_LoginPwd").text(msg).show();
                $("#span_Login_Error").hide();
                $("#span_Login_LoginId").hide();
                break;
            case 3:
                $("#span_Login_Error").text(msg).show();
                $("#span_Login_LoginPwd").hide();
                $("#span_Login_LoginId").hide();
                break;
            default:
                $("#span_Login_Error").hide();
                $("#span_Login_LoginPwd").hide();
                $("#span_Login_LoginId").hide();
                break;
        }
    },
    //授权
    Authorize: function () {
        //移除授权登录按钮点击事件
        $("#a_Authorize").unbind("onclick");

        var postData = {};
        postData.AppId = Tools.GetParam("AppId");
        postData.Redirect_Uri = Tools.GetParam("Redirect_Uri");

        $.ajax({
            type: "Post",
            dataType: "json",
            data: postData,
            url: "/Authorize/Authorize/",
            success: function (res) {
                //判断是否操作成功
                if (res.success) {
                    if (!res.isLogin) {
                        Index.isLogin = res.isLogin;
                        Index.init();
                    } else {
                        //重定向到指定页面
                        window.location.href = res.Redirect_Uri;
                    }            
                }
                else {
                    Index.isShowError(3, res.err);
                    $("#a_Authorize").click(function () {
                        Index.AuthorizeLogin();
                    });
                }
            },
            error: function (res, b, c) {
                Index.isShowError(3, "网络异常，操作失败！请重试...");
                $("#a_Authorize").click(function () {
                    Index.AuthorizeLogin();
                });
            }
        });
    }
}
