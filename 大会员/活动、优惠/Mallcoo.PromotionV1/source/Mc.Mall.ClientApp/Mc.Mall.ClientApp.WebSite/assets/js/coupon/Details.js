/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../app.js?v=1.1" />
/// <reference path="../global.js" />
;
window.$mcMoveIcon = { hasHome: true, hasRefresh: true, hasTop: true };
var details = {
    //是否启用口令核销
    IsPwdForVerify: false,
    //是否通过手机号码验证
    IsAuth: false,
    //是否结束加载数据
    isOver: false,
    //是否点击
    isClick: false,
    //初始化数据
    initData: {},
    //是否点击啦核销按钮
    isVeripopClick: false,
    //停车场券核销列表页面
    ParkCouponUsePageUrl: "",
    //检查手机号是否通过验证的ajax是否执行完成（True：执行完成）
    isLoadCheckMobileAuth: false,
    //初始化
    init: function (data) {
        //设置券的状态
        switch (data.UseState) {
            case 1:
                $("#div_Overdue").hide();
                $("#div_NotOverdue").hide();
                $("#div_Validity").show();
                $("#veripop").hide();
                break;
            case 2:
                $("#div_Overdue").show();
                $("#div_NotOverdue").hide();
                $("#div_Validity").hide();
                $("#veripop").hide();
                break;
            case 3:
                $("#div_Overdue").hide();
                $("#div_NotOverdue").show();
                $("#div_Validity").hide();
                $("#veripop").show();
                break
        }
        details.IsPwdForVerify = data.IsPwdForVerify;
        if (data.IsPwdForVerify) {
            $("#txt_Pwd").show();
        } else {
            $("#txt_Pwd").hide();
        }
        if (data.ConsumerHotline == null || data.ConsumerHotline == "" || data.ConsumerHotline == undefined) {
            $("#p_ConsumerHotline").hide();
        }
        if (data.Desc == null || data.Desc == "" || data.Desc == undefined) {
            $("#p_Desc").hide();
        }
        details.initData = data;
        if (data.Verification == 3) {
            details.GetShop();
        }
        details.GetMallHasPasswordForVerify();
        $('#veripop').click(function () {
            //启动Loading
            lib.showLoading();
            details.isVeripopClick = true;
            if (details.isOver && details.isLoadCheckMobileAuth) {
                details.VeripopClick();
            }
        });
        details.CheckMobileAuth();
    },
    //点击核销
    VeripopClick: function () {
        //关闭Loading
        lib.hideLoading();
        details.ShowPwdForVerifyDiv();
    },
    //打开口令核销DIV
    ShowPwdForVerifyDiv: function () {
        //判断手机是否通过验证
        if (!details.IsAuth) {
            //跳转到绑定手机号码页面
            app.gotoPage($Bindmobile);
            return;
        }
        details.isVeripopClick = false;
        if (details.IsPwdForVerify) {
            ui_ctrl.mcConfirm($("#div_PwdForVerify").removeAttr("style"), details.initData.Name, details.PwdForVerify, '确定', function () { }, '取消', details.IsPwdForVerify);
        } else {
            ui_ctrl.mcAlert($("#div_PwdForVerify").removeAttr("style"), details.initData.Name, details.IsPwdForVerify, '取消');
        }
    },
    //口令核销
    PwdForVerify: function () {
        if (details.isClick) {
            return;
        }
        details.isClick = true;
        if ($("#txt_Pwd").val().trim() == "" || $("#txt_Pwd").val().trim() == null) {
            lib.showError("核销口令不能为空");
            details.isClick = false;
            return;
        }
        $("#mcDialog").hide();
        $(".ZebraDialog").hide();
        var postData = {};
        postData.vcode = details.initData.VCode;
        postData.pwd = $("#txt_Pwd").val().trim();
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/PasswordVerification", postData, {
            successCallback: function (res) {
                if (res != null) {
                    //核销成功
                    lib.mcDialog('核销成功', '确定', function () {
                        location.replace(location.href);
                    });
                }
            },
            errorCallback: function (res) {
                details.isClick = false;
                if (res == undefined && res.m == undefined) {
                    lib.showError("核销失败");
                    return;
                }

                switch (res.m) {
                    //判断是否启用啦口令核销功能，而手机没有通过验证
                    case 29:
                        //跳转到登录页面
                        app.gotoPage($LoginUrl);
                        return;
                    case 634:
                        lib.showError("口令核销功能已关闭");
                        return;
                    default:
                        lib.showError(res.e);
                        return;
                }
            }
        });
    },
    //获取商户信息
    GetShop: function () {
        var postData = {};
        invokeAPI($SiteDomain_API + "coupon/GetShopAndCommercialType?id=" + details.initData.cvrID, postData, {
            successCallback: function (res) {
                if (res != null) {
                    //判断数据是否获取失败
                    if (res.m == 0) {
                        lib.showError(res.e);
                        return;
                    }
                    //循环加载商户信息
                    $(res.d).each(function (index, item) {
                        var p = $("#div_shopList").find('p:eq(0)').clone().removeAttr("style");
                        p.find('label:eq(0)').text(item.Name);
                        p.find('span:eq(0)').text(item.ShopName);
                        $("#div_shopList").find('div:eq(0)').append(p);
                    });
                    //显示商户信息
                    $("#div_shopList").removeAttr("style");
                }
            }
        });
    },
    //获取商场口令核销开关
    GetMallHasPasswordForVerify: function () {
        var postData = {};
        invokeAPI($SiteDomain_API + "mall/GetHasPasswordForVerify?mallID=" + $mid, postData, {
            successCallback: function (res) {
                if (res != null) {
                    //判断数据是否获取失败
                    if (res.m == 0) {
                        lib.showError(res.e);
                        return;
                    }
                    //如果商场关闭啦口令核销功能，则不管券是否启用都将被强制关闭
                    if (!res.d) {
                        $("#txt_Pwd").hide();
                        details.IsPwdForVerify = false;
                    }
                    details.isOver = true;
                    if (details.isVeripopClick) {
                        details.VeripopClick();
                    }
                }
            }
        });
    },
    //检查手机号码是否通过验证
    CheckMobileAuth: function () {
        var param = {};
        param.mid = $mid;
        var url = $SiteDomain + $mid + "/coupon/CheckMobileAuth";
        $.ajax({
            type: "Post",
            data: param,
            url: url,
            success: function (res) {
                details.isLoadCheckMobileAuth = true;
                if (res.Code == 1) {
                    details.IsAuth = res.Data;

                    if (details.isVeripopClick) {
                        details.VeripopClick();
                    }
                }
            },
            error: function (a, b, c) {

            }
        });
    },
};