/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../app.js" />
/// <reference path="../global.js" />
;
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
        //埋点
        $st_rid = data.ID;
        $st_title = data.Name;
        statistics.doTrackPv();

        //设置券的状态
        switch (data.UseState) {
            case 1:
                $("#div_Validity").show();
                $("#p_VCode").show();
                break;
            case 2:
                $("#div_Overdue").show();
                $("#p_VCode").show();
                break;
            case 3:
                $("#div_NotOverdue").show();
                $("#p_VCode").hide();
                if (data.State == 3) { //未使用 且 未冻结
                    $("#veripop").show();
                    $("#a_ToPark").show();
                }
                break;
            case 5:
                $("#div_Invalid").show();
                $("#p_VCode").hide();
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
        if (util.isNullOrEmpty(data.EntranceVoucherInfo)) {
            $("#p_EntranceVoucherInfo").hide();
        }
        if (data.Desc == null || data.Desc == "" || data.Desc == undefined) {
            $("#p_Desc").hide();
        }
        details.initData = data;

        shopInfo.GetShopByCouponID(details.initData.ID, data.Verification);

        details.GetMallHasPasswordForVerify();
        $('#veripop').click(function () {
            //弹窗时默认隐藏“复制券码”
            $(".copycode").hide();
            //启动Loading
            lib.showLoading();
            details.isVeripopClick = true;
            if (details.isOver && details.isLoadCheckMobileAuth) {
                details.VeripopClick();
            }
        });
        details.CheckMobileAuth();

        //转赠
        if (data.IsDonation) { $("#div_donation").show(); }
        //转赠弹窗
        details.donationBoxClick();
        //复制赠送链接按钮
        details.clipboardForDonationUrl();
        //送给我的好友 按钮
        details.hangdleDonationShare();

        //去开通定位按钮 点击事件
        $(document).delegate("#btn_open_position", "click", details.checkUseDist);
    },
    //转赠弹窗
    donationBoxClick: function () {
        $(".donbox").click(function () {
            $(".mask").show();
            $(".archdonatepop").show();
        })
        $(".Sicon-close").click(function () {
            $(".mask").hide();
            $(".archdonatepop").hide();
        })
    },
    //生成转赠链接
    createDonationUrl: function (needTip) {
        var postData = {
            CouponID: details.initData.ID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "donation/Create", postData, {
            async: false,
            successCallback: function (res) {
                //拼接转赠url
                var donationUrl = $SiteDomain + $mid + "/donation/receive?donationno=" + res.d.DonationNo;
                $("#donationUrl").val(donationUrl);

                if (needTip) {
                    lib.showTip("复制成功，快去粘贴送给好友吧");
                }
            }
        });
    },
    //复制转赠链接到剪切板
    clipboardForDonationUrl: function () {
        //复制到剪切板
        var clipboard = new ClipboardJS('#btn_copy_donationurl', {
            text: function (e) {
                details.createDonationUrl(true);
                return $("#donationUrl").val();
            }
        });
    },
    //处理转赠在微信中的分享信息
    hangdleDonationShare: function () {
        if (!$IsFromMp) { return; }

        //显示“送给我的好友”按钮
        $("#btn_sendwx_donationurl").show();

        $("#btn_sendwx_donationurl").click(function () {
            //创建转赠链接
            details.createDonationUrl(false);

            $mcShare = {
                Title: "送给你一张" + details.initData.TypeDesc + "，快收下吧",
                Content: "您的好友送您一张" + details.initData.TypeDesc + "快领到券包使用吧",
                Image: $SiteDomain + "assets/images/coupon_share.png",
                URL: $("#donationUrl").val()
            };
            mcWeiXinShare.wxShareMsg();

            //关闭当前转赠弹窗
            $(".archdonatepop").hide();

            //弹出提示在右上角操作分享功能
            $(".weixinsharetip").show();
        });

        //点击空白阴影处，也可关闭分享提示弹窗
        $("div[class='mask']").click(function () {
            $(".mask").hide();
            $(".archdonatepop").hide();
            $(".weixinsharetip").hide();
        });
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

        //用户距离校验
        details.checkUseDist();

        if (details.IsPwdForVerify) {
            ui_ctrl.mcConfirm($("#div_PwdForVerify").removeAttr("style"), details.initData.Name, details.PwdForVerify, '确定', function () { }, '取消', details.IsPwdForVerify);
        } else {
            ui_ctrl.mcAlert($("#div_PwdForVerify").removeAttr("style"), details.initData.Name, details.IsPwdForVerify, '取消');
        }
    },
    //验证核销距离
    checkUseDist: function () {
        //未开启核销范围配置时，直接成功
        if (!details.initData.IsUseDist) {
            details.checkUseDistOK();
            return;
        }

        //如果不是在微信中打开时，直接提示，并拒绝展示券码
        if (!$IsFromMp) {
            details.checkUseDistFail("该券需要使用用户位置信息<br />请在微信中打开页面使用此功能");
            return;
        }

        //获取微信公众账号中提供的位置信息
        mcWeiXinShare.getLocation(
            {
                type: 'wgs84',
                succFunc: function (res) {
                    if (res.errMsg == "getLocation:ok") {
                        details.checkUseDistPost(res.longitude, res.latitude);
                    } else {
                        details.checkUseDistFail("尚未开启手机定位<br />请开启后使用券");
                        $("#div_open_position").show();
                        return;
                    }
                }
            }
        )

        return false;
    },
    //验证用户与商场位置
    checkUseDistPost: function (longitude, latitude) {
        var postData = {
            MallID: $mid,
            VCodeList: [details.initData.VCode],
            Loc: {
                Longitude: longitude,
                Latitude: latitude
            }
        };
        invokeAPI($SiteDomain_API + "CouponCheck/CheckUseDist", postData, {
            async: false,
            successCallback: function (res) {
                if (!res.d.CheckUseDistList) {
                    lib.showTip("数据异常，请稍后重试");
                    return;
                }

                var checkOK = res.d.CheckUseDistList[0].CheckOK;
                if (checkOK) {
                    details.checkUseDistOK();
                }
                else {
                    details.checkUseDistFail("您当前未在商场内，无法使用<br />请到场后使用");
                }
            }
        });
    },
    //用户距离范围验证通过
    checkUseDistOK: function () {
        $("#div_PwdForVerify_UseDist").hide();
        $("#div_PwdForVerify_VCode").show();
    },
    //用户距离范围验证失败
    checkUseDistFail: function (tip) {
        $("#div_PwdForVerify_UseDist").show();
        $("#div_PwdForVerify_VCode").hide();
        $("#em_tip_position").html(tip);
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
        postData.ChangeChannel = _type;
        invokeAPI($SiteDomain_API + "mycoupon/PasswordVerification", postData, {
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
    //获取商场口令核销开关
    GetMallHasPasswordForVerify: function () {
        var postData = {};
        invokeAPI($SiteDomain_API + "Mall/GetHasPasswordForVerify?mallID=" + $mid, postData, {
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
        var postData = {
            mallID: $mid
        };
        invokeAPI($SiteDomain_API + "mycoupon/CheckMobileAuth", postData, {
            successCallback: function (res) {
                details.isLoadCheckMobileAuth = true;
                details.IsAuth = res.d;

                if (details.isVeripopClick) {
                    details.VeripopClick();
                }
            }
        });
    },

};