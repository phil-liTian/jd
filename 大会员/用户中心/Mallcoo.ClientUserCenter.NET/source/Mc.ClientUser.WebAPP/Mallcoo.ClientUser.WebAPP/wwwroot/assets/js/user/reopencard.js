;
//是否跳过注册成功页，1：展示（不跳过）、0：不展示（跳过）
var isGoSuccessPage = util.getQueryString('isGoSuccessPage')
var strSetting = util.getLocalData('OpenCardField_' + $mid + '_' + reOC_mobile);
var openCardList = "";
var hasBonus = 0;//开卡成功后能获得多少积分
var rocSuccessTip = '您的线上会员卡开通请求已受理，预计10分钟内开卡完成';//开卡成功后的展示文案
var isHasUserGiftPackage = util.getLocalData('_IsHasUserGiftPackage') || 0;

var haveBindCardFieldsList = false;//是否有绑卡字段
var fieldList = "";//必填和选填信息

//返回来源页ＵＲＬ
var backUrl = '';
var redirectUrl = util.getQueryString('redirectUrl');
var callbackUrl = decodeURIComponent(decodeURIComponent(util.getQueryString('callbackUrl')));//传过来的回调url必须经过编码的。
if (redirectUrl != null && redirectUrl != 'null' && typeof (redirectUrl) != 'undefined') {
    backUrl = redirectUrl;
} else if (callbackUrl != null && callbackUrl != 'null' && typeof (callbackUrl) != 'undefined') {
    backUrl = callbackUrl;
} else if (document.referrer == '') {
    backUrl = $HomeUrl;
}
if (util.isNullOrEmpty(backUrl)) {
    backUrl = $HomeUrl;
}
backUrl = decodeURIComponent(backUrl)


//提交 开卡信息
$(document).tapDelegate('#btn_step2', function () {
    if (!util.isNullOrEmpty(strSetting) && !strSetting) {
        return false;
    }
    user.reCreateMallcard();
});

user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/GetForOpenCard";
        data = { MallID: _mid }
        invokeAPI(url, data, {
            successCallback: function (data) {
                mallCardSetting = data.d;
                fieldList = data.d.RequiredFieldsList;//必填和选填信息
                spa._fnPopStateHandler('#p=openorbindcard');
            },
            errorCallback: function (err) {
                if (err) {
                    lib.showError(err.e);
                }
                else {
                    lib.showError("加载失败，请稍后重试");
                }
            }
        });
    },
    //显示的步骤
    getSteps: function () {

    },
    //展示开卡页面，并且填充此页
    fillOpenCard: function () {
        openCardList = mallCardSetting.RequiredFieldsList;
        var tempOC = doT.template($('#openCard').html(), undefined);
        var html = tempOC(openCardList)
        $("#CardSettingFiled").prepend(html);
        $('#btn_step2').html('提交');
        $('#registerpg').addClass('dis_none');
        $('#obc_tip').hide();
        //初始化日期
        ui_ctrl.calendarInit();

        var jsonSetting = (new Function('return ' + util.getLocalData('OpenCardField_' + $mid + '_' + reOC_mobile)))()
        if (!util.isNullOrEmpty(jsonSetting)) {
            $('#CardSettingFiled input').each(function () {
                //展示val值 -- 文本、下拉框、地址
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key || $(this).attr('id') == 'txt' + key) {
                        //下拉框
                        if ($(this).parent('.seleinput').data('type') == 'DropDownList') {
                            if (key.indexOf('Gender') >= 0) {//（性别）
                                $(this).attr('data-val', jsonSetting[key]);
                                if (jsonSetting[key] == 1) {
                                    $(this).val('男');
                                } else if (jsonSetting[key] == 2) {
                                    $(this).val('女');
                                }
                            } else {//非性别的下拉框
                                $(this).attr('data-val', jsonSetting[key]);
                            }
                        } else if ($(this).hasClass('region_N')) {//地址
                            //if (!util.isNullOrEmpty(strSetting1)) { }
                            var jsonAddress = JSON.parse(jsonSetting[key]);
                            $(this).attr('data-codes', jsonAddress.ProvinceID + ',' + jsonAddress.CityID + ',' + jsonAddress.DistrictsID);
                            $(this).val(jsonAddress.Province + ' ' + jsonAddress.City + ' ' + jsonAddress.Districts);
                        } else if ($(this).parent().hasClass('photobox')) {//图片
                            //if ($(this).attr('id') == key) { }
                            $(this).attr('data-url', jsonSetting[key]);
                            $(this).closest('div .filephoto').find('.fileupload').show();
                            var img = util.formatImgUrl(jsonSetting[key], 200, 200);
                            $(this).closest('div .filephoto').find('.fileupload').find('.img').html('<img src="' + img + '"/>');
                        } else {//文本框
                            $(this).val(jsonSetting[key]);
                        }
                    }
                }


                //将值存入openCardList中
                for (i = 0; i < openCardList.length; i++) {
                    if ($(this).attr('id') == openCardList[i].Name || $(this).attr('id') == 'txt' + openCardList[i].Name) {
                        switch (openCardList[i].Type) {
                            case 1://文本
                            case 2:
                            case 3:
                            case 6://日期
                            case 9://数字
                            case 11://密码
                                openCardList[i].Value = $(this).val();
                                return;
                            case 12://省市区
                                openCardList[i].Value = jsonSetting[key];
                                return;
                            case 10://图片
                                return;
                            case 7://单选
                                return;

                        }
                    }
                }
            })

            //车牌号
            $('#CardSettingFiled div.plate-input').each(function () {
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key) {
                        $(this).children('div').each(function (i) {
                            var val = jsonSetting[key];
                            if (i == 7 && val.length == 8) {
                                $(this).addClass('unlock')
                            } else {
                                $(this).removeClass('unlock')
                            }
                            $(this).html(val[i])
                        })
                    }
                }
            })

            //单选 radio
            $('.radiobar').each(function () {
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key) {
                        var val = jsonSetting[key];
                        $(this).data('id', val);
                        var arrVal = val.split(',');
                        $(this).children().each(function (i) {
                            if (arrVal.find(x=>x == $(this).data('id'))) {
                                $(this).addClass('cur').siblings().removeClass("cur");
                            }
                        })
                    }
                }
            })

            //单选 radio 、 多选 check 、多选
            $('.multitabs .inner,.multi_column .inner').each(function () {
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key || $(this).attr('id') + 'List' == key) {
                        var val = jsonSetting[key];
                        $(this).data('id', val);
                        var arrVal = val.split(',');
                        $(this).children().each(function (i) {
                            if (arrVal.find(x=>x == $(this).data('id'))) {
                                $(this).addClass('cur');
                            }
                        })
                    }
                }
            })

            //富文本框
            $('.inner textarea').each(function () {
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key) {
                        $(this).val(jsonSetting[key]);
                    }
                }
            })

            ////多选 || $(this).attr('id') == '' + openCardList[i].Name+''
            //for (i = 0; i < openCardList.length; i++) {
            //    if (openCardList[i].Type == 5) {
            //        for (var key in jsonSetting) {
            //            if (key.indexOf(openCardList[i].Name) >= 0) {
            //                openCardList[i].Value = jsonSetting[key] + ',';
            //            }
            //        }
            //    }
            //}
        }

        //optSelect(openCardList);

        user_global.include($SiteDomain + 'assets/js/user/keyboard.js', user_global.include_plate);
    },
    replaceAll: function (str) {
        if (str != null)
            str = str.replace(/"/g, "\\\"")
        return str;
    },
    //重新开卡
    reCreateMallcard: function () {
        var url = $SiteDomain_API + "MallCard/ReCreateMallcard";

        settings = global.getReturnString(openCardList);
        if (!util.isNullOrEmpty(settings) && !settings) {
            return false;
        }
        var postData = { MallID: _mid, UserInfo: settings, InvitedUID: util.getCookie($Cookie_InviterID) };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                util.setLocalData('OpenCardField_' + $mid + '_' + reOC_mobile, settings);
                if (isGoSuccessPage == '0') {
                    app.gotoPage(backUrl);
                    return false;
                }
                spa._showContent('#p=registerSuccess');
            },
            errorCallback: function (res) {
                if (res.m == 307) {
                    ui_ctrl.mcDialog(res.e, '确定', function () { app.gotoPage(backUrl); }, '取消')
                    return false;
                }
                else {
                    ui_ctrl.showTip(res.e);
                }
            }
        });
    },

    //注册成功后
    registerSuccess: function () {
        setTimeout(function () {
            if (isHasUserGiftPackage == 0 && !$IsFromApp) {
                user.getUserGiftPackage();
                if (isHasUserGiftPackage == 0 && !isShowUserGiftPackage) {
                    setTimeout(function () {
                        user.registerSuccess();
                    }, 1000)
                }
            }
        }, 1001)
    },
    //新人礼包
    getUserGiftPackage: function () {
        isShowUserGiftPackage = false;
        var postData = { MallID: _mid, GiftPackageType: 1 };
        invokeAPI($SiteDomain_API + "user/GetUserGiftPackage", postData, {
            successCallback: function (res) {
                if (res.d.length > 0) {
                    //clearInterval(cd_t1);
                    isCountDown = true;
                    isHasUserGiftPackage = 1;
                    util.setLocalData('_IsHasUserGiftPackage_' + $mid, isHasUserGiftPackage);
                    for (var i = 0; i < res.d.length; i++) {
                        if (!res.d[i].IsGet) {
                            var name = res.d[i].GiftPackageName;
                            var url = $HomeUrl + "/promotion/detail?id=" + res.d[i].GiftPackageRefID;
                            $('#newerAward').text(name);
                            $.Zebra_Dialog('', {
                                'source': { 'inline': $('.customer_pop3').html() },
                                'buttons': [{
                                    caption: '立即领取', callback: function () {
                                        app.gotoPage(url)
                                    }
                                }],
                                'custom_class': 'customer_pop giftpop',
                                'show_close_button': true,
                            });
                        }
                    }
                }
            },
            showLoadingFun: function () { }
        })
    },
}
