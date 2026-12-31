/// <reference path="../ui_global.js" />
;
/*********************** 我的 *************************/
var isHasUserGiftPackage = util.getLocalData('_IsHasUserGiftPackage') || 0;
var usercenter_t;
var isNotFillFieldForReCreateMallCard = false;//重新开卡时，是否不需要填写会员开卡字段
var syncState = 0;//开卡状态、
var syncErrCode = 0;//开卡失败状态
var center_mobile = '';
var refQrCodeTime = 0;

//禁止背景滚动事件
$('.mask,.card-QRCode').on("touchmove", function (n) {
    n.preventDefault()
}, false);

//使用会员卡
$(document).tapDelegate('#use_card,#cardPhoto', function () {
    userCenter.getMallCardQrCode();
    $('body').scrollTop(0);
    $('.mask').addClass('fix-top');
    if ($('#card_style_box').data('cardstyle') != '2') {
        $('.mask').show();
        $('.card-QRCode').show();
    }
    $('.user-close').click(function () {
        clearTimeout(usercenter_t);
        $('.mask').removeClass('fix-top');
        $('.mask').hide();
        $('.card-QRCode').hide();
    });
});
//$(".icon-wrong-o").tapDelegate(function () {
$(document).tapDelegate('.icon-wrong-o', function () {
    if ($(".exccode i").hasClass("icon-wrong-o")) {
        $("#scancode").hide();
        $("#curcode").show();
    }
});

//积分查询
$(document).tapDelegate('#u150,#pointMine', function () {
    if (!util.isNullOrEmpty(util.getCookie($TokenName))) {
        if (cardNo) {
            var pointUrl = $('#u150').data('url') || pointListUrl;
            //app.gotoPage(pointListUrl);
            app.gotoPage(pointUrl);
        } else {
            ui_ctrl.mcDialog('未开通会员卡，是否去开通？', '确定', function () { app.gotoPage(obcUrl) }, '取消')
        }
    } else {
        ui_ctrl.mcDialog('未登录，是否去登录？', '确定', function () { app.gotoPage(loginUrl) }, '取消')
    }
})

//会员权益
$(document).tapDelegate('#u151', function () {
    if (!util.isNullOrEmpty(util.getCookie($TokenName))) {
        if (cardNo) {
            //app.gotoPage(userRightUrl);
            app.gotoPage($(this).data('url'));
        } else {
            ui_ctrl.mcDialog('未开通会员卡，是否去开通？', '确定', function () { app.gotoPage(obcUrl) }, '取消')
        }
    }
    else {
        ui_ctrl.mcDialog('未登录，是否去登录？', '确定', function () { app.gotoPage(loginUrl) }, '取消')
    }
})

//签到
//$('#checkIn').tapDelegate(function () {
$(document).tapDelegate('#checkIn', function () {
    if (!util.isNullOrEmpty(util.getCookie($TokenName))) {
        if (cardNo) {
            app.gotoPage(checkInUrl);
        } else {
            if (isOpenCheckIn) {
                ui_ctrl.mcDialog('未开通会员卡，是否去开通？', '确定', function () { app.gotoPage(obcUrl) }, '取消')
            } else {
                app.gotoPage(notOpenCheckTipUrl);
            }

        }
    }
    else {
        ui_ctrl.mcDialog('未登录，是否去登录？', '确定', function () { app.gotoPage(loginUrl) }, '取消')
    }
})


var ref = true;
//刷新会员卡信息
$(document).tapDelegate('#refreshMember', function () {
    if (ref) {
        ref = false;
        userCenter.refreshMember();
    } else {
        ui_ctrl.mcDialog('请稍后再试')
    }
    setTimeout(function () {
        ref = true;
    }, 10000)
})

var refQrCode = true;
//手动刷新二维码和验证码
$(document).tapDelegate('#refreshMallCard,#refreshMallCardSmall', function () {
    clearTimeout(usercenter_t);
    userCenter.getMallCardQrCode()
})

$(document).tapDelegate('#delBtn', function () {
    $('#newerAward').slideUp(500);
})

$(document).tapDelegate('#delBtnMI', function () {
    $('#memberInfoAward').slideUp(500);
})

$(document).tapDelegate('#link_aliCard_delbtn', function () {
    $(this).closest('div .publicarea').slideUp(500);
})

$(document).tapDelegate('#gotoLogin', function () {
    app.gotoPage($LoginUrl + "&_ops_id=16&_ops_data=");
})

//立即使用“我的会员卡”
$(document).tapDelegate('#cardUseSmall', function () {
    if (util.isNullOrEmpty(util.getCookie($TokenName))) {
        app.gotoPage($LoginUrl + "&_ops_id=16&_ops_data=");
        return false;
    }
    userCenter.getMallCardQrCode();
    $('#myCard').hide();
    $('#myCardSmall').show();
    $('#use_card').hide();
})

//关闭 “我的会员卡”页面
$(document).tapDelegate('#myCardSmallColse', function () {
    clearTimeout(usercenter_t);
    $('#myCardSmall').hide();
    $('#myCard').show();
})

//将猫酷会员卡开到阿里卡包里
$(document).tapDelegate('#link_aliCard', function () {
    app.gotoPage($SiteDomain + $mid + '/LinkAliMemberCard');
})

var userCenter = {
    //页面加载
    init: function (data) {
        data = JSON.parse(data);
        var thirdUrl = data.IndexPage.ThirdIndexUrl;//'https://m-t.mallcoo.cn/a/custom/10008/LH/personalcenter';
        if (isThirdIndexUrl) {
            userCenter.setThirdHtml(thirdUrl);
            return;
        }

        var htmlAll = '';
        if (data && data.HtmlList) {
            var myList = data.HtmlList;
            for (i = 0; i < myList.length; i++) {
                if (myList[i]) {
                    htmlAll += myList[i];
                }
            }
        }
        var tempIndex = doT.template($('#centerHtml').html());
        var html = tempIndex(htmlAll)
        $("#div_center").html(html);

        userCenter.getMallCard();
        userCenter.initSwiper();

        //向上翻滚
        $('.temp15').each(function () {
            $(this).show().sliderText({ speed: 3000, count: $(".thumb", this).length });
        });
        //倒计时
        $('.temp_title2').each(function () {
            userCenter.countdown($(this).find('div').data('countdowntime'), $(this), $(this).find('em#d').length);
        });
    },
    //设置第三方首页html
    setThirdHtml: function (url) {
        $.ajax({
            type: "GET",
            url: url,
            context: document.body,
            crossDomain: true,
            success: function (res) {
                if (res) {
                    var body = userCenter.getBody(res);
                    $('#div_center').html(body)
                }
                else {
                    ui_ctrl.showTip('获取第三方首页html失败，请稍后重试！');
                }
            },
            error: function (res) {
                ui_ctrl.showTip('获取第三方首页html异常，请稍后重试！');
            }
        });
    },
    getBody: function (content) {
        var REG_BODY = /<body[^>]*>([\s\S]*)<\/body>/;
        var result = REG_BODY.exec(content);
        if (result && result.length === 2)
            return result[1];
        return content;
    },
    //左右、上下 滚屏
    initSwiper: function () {
        home.initOneSwiper(1);//单图
        home.initOneSwiper(1, 'vertical');//单图上下滚屏
        home.initOneSwiper(3);//三图
        home.initOneSwiper(4);//四图
        home.initOneSwiper(6);//六图
    },
    initOneSwiper: function (slideCount, direction) {
        direction = direction || 'horizontal';
        var drtClass = direction == 'vertical' ? 'tmpl-slide-vert' : 'tmpl-slide-horz';
        //temp5多图滚动
        new Swiper(".temp5 .swiper-container.tmpl-slide" + slideCount + ":not(.swiper-container-horizontal)." + drtClass, {
            pagination: ".temp5 .swiper-pagination",
            slidesPerView: slideCount,
            paginationClickable: true,
            autoplay: 3000,
            loop: true,  //手动循环
            autoplayDisableOnInteraction: false,
            direction: direction
        });
    },
    ///倒计时
    ///end：结束时间
    ///$obj：当前倒计时dom
    ///isDay：是否显示天数
    countdown: function (end, $obj, isDay) {
        if (typeof end === 'String' || typeof end === 'string') {
            end = end.replace(/-/g, '/');
        }
        var endD = new Date(end)
        var now = +new Date();
        var leftTime = parseInt((endD - now) / 1000);
        leftTime = leftTime <= 0 ? 0 : leftTime;
        var d = parseInt(leftTime / 86400);
        var s = leftTime % 60;
        var m = parseInt(leftTime / 60 % 60);
        var h = parseInt(leftTime / 3600 % 24);
        if (!isDay) {
            if (leftTime >= 86400) {
                h = h + 24 * d;
            }
        }

        $obj.find('#d').html(d);
        $obj.find('#h').html(util.coverNum(h + '', 2));
        $obj.find('#m').html(util.coverNum(m + '', 2));
        $obj.find('#s').html(util.coverNum(s + '', 2));

        if (leftTime <= 0) {
            return;
        }

        setTimeout(function () {
            userCenter.countdown(endD, $obj, isDay);
        }, 1000);
    },
    //用户和会员卡信息
    getMallCard: function (isRefres) {
        if (util.isNullOrEmpty(util.getCookie($TokenName))) {
            $('#divCardNoSmall').hide();
            $('#notLogin').show();
            $('#imgAvatar').addClass('pic-default');
            if (!util.isNullOrEmpty(util.getCookie($TokenName))) {
                userCenter.getNoticeFavoriteAndCheckinCount();
            } else {
                $('#checkinSpan').html('签到');
            }
            $('#card_style_box').hide();
            return;
        }
        else {
            $('#divCardNoSmall').show();
            $('#notLogin').hide();
            userCenter.getUserGiftPackage();
            userCenter.getUserGiftPackageForMemerInfo();
            userCenter.getCouponCount();
            userCenter.getMemberPlus();
            //spa._fnPopStateHandler('#p=center_card');
        }
        $('#userInfo').show();
        invokeAPI($SiteDomain_API + 'user/GetUserAndMallCard', { MallID: _mid }, {
            successCallback: function (res) {
                if (isRefres) {
                    global.countCardProgressingdown("refres");
                }
                center_mobile = res.d.Mobile;
                isNotFillFieldForReCreateMallCard = res.d.IsNotFillFieldForReCreateMallCard;
                var cardTitle = res.d.CardTitle;
                var bonus = res.d.Bonus;//会员总积分
                var imgUserCard = '';
                user_global.getAvatar('imgAvatar', res.d.Avatar);
                var nName = res.d.NickName;
                $('#nickName').text(nName);
                $('#cardTitle').text(cardTitle);
                $('#bonus').text(bonus);
                cardNo = res.d.CardNo;
                if (res.d.CardUseDesc) {//如果后台没有文案，则不显示这个dom（会员卡使用说明）
                    $('#cardusedesc').text(res.d.CardUseDesc);
                } else {
                    $('#cardusedesc').hide();
                }

                if (res.d.Gender == 1) {
                    $('#nicksex').text("先生");
                }
                else if (res.d.Gender == 2) {
                    $('#nicksex').text("女士");
                }
                //判断是否已开卡
                //if (!util.isNullOrEmpty(cardNo)) {
                syncState = res.d.SyncState;
                syncErrCode = res.d.SyncErrCode;
                if (syncState == 2) {//开卡成功
                    $('#cardMsg').show();
                    $('#cardMsg1').show();
                    //$('#cardBonus').show();
                    $('#div_notexis').hide();
                    $('#div_progressing').hide();
                    $('#div_success').show();

                    $('#cardPhotoD').hide();
                    if (!util.isNullOrEmpty(res.d.CardPhoto)) {
                        imgUserCard = util.formatImgUrl(res.d.CardPhoto, 710, 420);
                        $('#cardPhoto').show();
                        $('#cardPhoto').attr('src', imgUserCard);
                    }
                    else {
                        imgUserCard = siteRes + 'mobile/css/1.0.0/images/card.png';
                        $('#cardPhoto').attr('src', imgUserCard);
                    }

                    //是否支持解绑会员卡
                    if (res.d.IsChangeMallCard) {//
                        $('#unbind_card').show();
                    }
                    else {
                        $('#unbind_card').hide();
                        if ($('#card_style_box').data('cardstyle') == 2) {
                            $('#div_success_use').hide();
                        }
                    }

                    var mallCard_Color = document.getElementById("cardNo") ? document.getElementById("cardNo").style['color'] : '';
                    var mallCard_bgColor = document.getElementById("div_success") ? document.getElementById("div_success").style['background-color'] : '';
                    if (mallCard_Color == '') {
                        mallCard_Color = document.getElementById("divCardNoSmall") ? document.getElementById("divCardNoSmall").firstElementChild.style['color'] : '';
                    }
                    if (mallCard_bgColor == '') {
                        mallCard_bgColor = document.getElementById("divCardNoSmall") ? document.getElementById("divCardNoSmall").firstElementChild.style['background-color'] : '';
                    }
                    ////是否开启升降级攻略
                    //if (res.d.IsCardAutoUpgrade) {
                    //    $('#gradeRaidersBox').html('<a id="gradeRaiders" data-href="' + raidersUrl + '" class="font16 viptips bg_box cor_f_2 border-222" style="background-color:' + mallCard_bgColor + '; color:' + mallCard_Color + '">升级攻略<em class="fr cor-66 font14"></em><i class="icon-arrow-r"></i></a>');
                    //}
                    //if (document.getElementById("gradeRaiders")) {
                    //    document.getElementById("gradeRaiders").style['background-color'] = mallCard_bgColor;
                    //    document.getElementById("gradeRaiders").style['color'] = mallCard_Color;
                    //    document.getElementById("gradeRaiders").firstElementChild.style['color'] = mallCard_Color;
                    //}

                    if (document.getElementById("newerAward")) {

                        if (document.getElementById("gotoAward")) {
                            document.getElementById("gotoAward").style['color'] = mallCard_Color;
                        } document.getElementById("newerAward").firstElementChild.style['background-color'] = mallCard_bgColor;
                    }
                    if (document.getElementById("delBtn")) {
                        document.getElementById("delBtn").style['color'] = mallCard_Color;
                    }
                    if (document.getElementById("memberInfoAward")) {
                        document.getElementById("memberInfoAward").firstElementChild.style['background-color'] = mallCard_bgColor;
                    }
                    if (document.getElementById("gotoMemberInfoAward")) {
                        document.getElementById("gotoMemberInfoAward").style['color'] = mallCard_Color;
                    }
                    if (document.getElementById("delBtnMI")) {
                        document.getElementById("delBtnMI").style['color'] = mallCard_Color;
                    }

                    //会员卡卡号
                    var cardnoArr = cardNo.split("");
                    var cardnoformat = "";
                    for (var i = 0; i < cardnoArr.length; i++) {
                        if ((i + 1) % 4 != 0) {
                            if (cardnoArr.length > i) {
                                cardnoformat += cardnoArr[i];
                            }
                        } else {
                            if (cardnoArr.length > i) {
                                cardnoformat += (cardnoArr[i] + " ");
                            }
                        }
                    }

                    $('#cardNo').text("No. " + cardnoformat);
                    $('#cardNoD').text("No. " + cardnoformat);
                    $('#cardtitle').text(res.d.CardTitle);

                    if (!util.isNullOrEmpty(cardnoformat)) {
                        $('#cardNoSmallBox').html('<i class="vipicon"></i>No.<span id="cardNoSmall">' + cardnoformat + '</span>');
                        $('#cardUseSmall').html('立即使用');
                        $('#myCardSmall_QRCode').show();
                    }

                    userCenter.getMallCardStatus();
                }
                else if (syncState == 0) {//不存在
                    $('#div_notexis').show();
                    $('#div_progressing').hide();
                    $('#div_success').hide();
                    if (res.d.IsBindCard) {
                        if ($('#bind-card').length <= 0) {
                            $('#op-card').after('<button class="font16" id="bind-card" data-theme-hide="10119">关联现有卡</button>');
                        }
                    }
                    if (res.d.IsThirdCRM && !res.d.IsOpenCard) {
                        $('#op-card').hide();
                    }
                } else if (syncState == 1) {//处理中
                    $('#div_notexis').hide();
                    $('#div_progressing').show();
                    $('#div_success').hide();
                } else if (syncState == 3) {//3、失败；7、超时
                    $('#div_progressing').hide();
                    $('#div_fail').show();
                    var syncMsg = res.d.SyncMsg;
                    if (!util.isNullOrEmpty(syncMsg)) {
                        $('#div_fail_msg').html('会员卡开通失败，失败原因：' + syncMsg + '。请联系商场服务人员进行处理');
                    }
                }

                //会员卡等级，升级状态
                if (!util.isNullOrEmpty(res.d.CardTitleUP) && res.d.IsCardAutoUpgrade) {
                    var updateBonus = res.d.UpdateBonus;
                    var bonusPre = res.d.CardDegreedeBonus;
                    var bonusNext = bonusPre + updateBonus;
                    //如果当前积分 大于 卡最高等级所需的积分，则不显示进度条
                    if (bonus > bonusNext || updateBonus == 0) {
                        $('#cardBonus').hide();
                    }
                    $('#cardTitlePre').html(cardTitle);//会员卡当前等级
                    $('#cardTitleNext').html(res.d.CardTitleUP);//会员卡下一等级
                    $('#bonusPre').html(bonus);//会员卡当前等级所需的积分
                    $('#bonusNext').html(bonusNext);//会员卡下一等级所需的积分
                    $('#prog').attr('value', bonus).attr('max', bonusNext);//等级进度条
                }
                else {
                    $('#cardBonus').hide();
                }

                if (!util.isNullOrEmpty(util.getCookie($TokenName))) {
                    userCenter.getNoticeFavoriteAndCheckinCount();
                } else {
                    $('#checkinSpan').html('签到');
                }

                //顶部的背景图片处理
                var userInfoBg = '';
                if ($('#userInfoTop').attr('data-hascardbg') && $('#userInfoTop').attr('data-hascardbg').toLocaleLowerCase() == 'true') {
                    //if ($('#userInfoTop').data('bgtype') == 'UserCard') {
                    userInfoBg = imgUserCard;
                } else if ($('#userInfoTop').data('userbg')) {
                    userInfoBg = $('#userInfoTop').data('userbg');
                }
                //else if ($('#userInfoTop').data('bgtype') == '1') {
                //    if ($('#userInfoTop').data('userbg')) {
                //        userInfoBg = $('#userInfoTop').data('userbg');
                //    }
                //}
                if (userInfoBg) {
                    $('#userInfoTop').addClass('mine-hd-bg1 mine-hd-mask')
                    if ($('#userInfoTop').data('userstyle') == '2') {
                        $('#userInfoTop').removeClass('mine-hd-mask');
                    }
                    $('#userInfoTop').attr('style', 'background-image: url(' + userInfoBg + ')');
                }
            }, errorCallback: function () {

            }
        });

        invokeAPI($SiteDomain_API + 'user/GetMemberGradeSetting', { MallID: _mid }, {
            successCallback: function (res) {
                var mallCard_Color = document.getElementById("cardNo") ? document.getElementById("cardNo").style['color'] : '';
                var mallCard_bgColor = document.getElementById("div_success") ? document.getElementById("div_success").style['background-color'] : '';
                if (mallCard_Color == '') {
                    mallCard_Color = document.getElementById("divCardNoSmall") ? document.getElementById("divCardNoSmall").firstElementChild.style['color'] : '';
                }
                if (mallCard_bgColor == '') {
                    mallCard_bgColor = document.getElementById("divCardNoSmall") ? document.getElementById("divCardNoSmall").firstElementChild.style['background-color'] : '';
                }
                //是否开启升降级攻略
                if (res.d.IsCardAutoUpgrade) {
                    $('#gradeRaidersBox').html('<a id="gradeRaiders" data-href="' + raidersUrl + '" class="font16 viptips bg_box cor_f_2 border-222" style="background-color:' + mallCard_bgColor + '; color:' + mallCard_Color + '">升级攻略<em class="fr cor-66 font14"></em><i class="icon-arrow-r"></i></a>');
                }
                if (document.getElementById("gradeRaiders")) {
                    document.getElementById("gradeRaiders").style['background-color'] = mallCard_bgColor;
                    document.getElementById("gradeRaiders").style['color'] = mallCard_Color;
                    document.getElementById("gradeRaiders").firstElementChild.style['color'] = mallCard_Color;
                }

            }, errorCallback: function () {

            }
        });
    },
    //获取未读消息数、关注品牌数、签到次数
    getNoticeFavoriteAndCheckinCount: function () {
        invokeAPI($SiteDomain_API + 'user/GetNoticeFavoriteAndCheckinCount', { MallID: _mid }, {
            successCallback: function (res) {
                $('#favoriteCount').text(res.d.BrandFavoriteCount);
                var unRNC = res.d.UnReadNoticeCount;
                $('#noticeCount').text(unRNC);
                $('#center_notice_count').removeClass('mes-new');
                if (unRNC > 0) {
                    $('#Notice').find('.pic').addClass('Pmes-new');
                    $('#center_notice_count').addClass('mes-new');
                }

                isOpenCheckIn = res.d.IsOpenCheckin;
                //是否开启签到开关
                if (res.d.IsOpenCheckin) {
                    if (!res.d.IsCheckInToday) {
                        $('#checkinCount').text("+1天");
                        $('#checkinSpan').html('签到');
                        $('#isCheckin').hide();
                        return false;
                    }
                    $('#checkinCount').text(res.d.checkinCount + "天");
                    if (res.d.CheckinRewardRuleType == 2){
                        $('#checkinSpan').html('已累计签到');
                    }else{
                        $('#checkinSpan').html('已连续签到');
                    }
                } else {
                    $('#checkinSpan').html('签到');
                }
            }
        })
    },
    getMallCardQrCode: function () {
        invokeAPI($SiteDomain_API + 'MallCard/Get', { MallID: _mid }, {
            successCallback: function (res) {
                $('#maskQrCodeSmall,#maskTwoQRCodeSmall,#maskQrCodeBig,#maskTwoQRCodeBig').show();
                setTimeout(function () {
                    $('#maskQrCodeSmall,#maskTwoQRCodeSmall,#maskQrCodeBig,#maskTwoQRCodeBig').hide();
                }, 300)
                //二维码、条形码
                var barCode = res.d.BarCode;
                var qrCode = res.d.QrCode;
                if (!util.isNullOrEmpty(barCode)) {
                    $('#barCode,#barCodeSmall').attr('src', barCodeUrl + "?code=" + encodeURIComponent(barCode) + "&w=710&h=140");
                } else {
                    $('#barCodeBox,#barCode,#barCodeSmall').hide();
                }
                if (!util.isNullOrEmpty(qrCode)) {
                    $('#qrCode,#qrCodeSmall').attr('src', qrCodeUrl + "?code=" + encodeURIComponent(qrCode) + "&w=440&h=440");
                    if (qrCode.length >= 40) {
                        $('#qrCode').css('width', '240px').css('height', '240px');
                    } else {
                        $('#qrCode').css('width', '124px').css('height', '124px');
                    }
                } else {
                    $('#qrCode,#qrCodeSmall').hide();
                }
                var vCode = res.d.VerificationCode;
                if (!util.isNullOrEmpty(vCode)) {
                    $('#card_YZM').html('验证码：' + vCode);
                    $('#myCardSmall_YZM').html('验证码：' + vCode);
                } else {
                    $('#card_YZM').hide();
                    $('#myCardSmall_YZM').hide();
                }
                refQrCodeTime = res.d.RefreshTime;
                if (refQrCodeTime > 0) {
                    var codeHtml = '<div style="color:#999;font-size:12px; margin:25px auto 10px;">' +
                        '<div id="refreshMallCardSmall">' +
                        '<i class="Sicon-refresh2"></i> ' +
                        '<span>每' + refQrCodeTime + 's自动刷新</span>' +
                        '</div>' +
                        '</div>';
                    if (!document.getElementById("refreshMallCardSmall")) {
                        $('#barCodeSmall').after(codeHtml);
                    }
                    $('#refreshMallCard').show();
                    $('#refQrCodeTimeSpan').html(refQrCodeTime);
                    usercenter_t = setTimeout('userCenter.getMallCardQrCode()', refQrCodeTime * 1000);
                }
            }, errorCallback: function (res) {
                $('#maskQrCodeSmall,#maskTwoQRCodeSmall').show();
                if (res.m == 1003) {
                    $('#barCodeSmall,#barCodeBox').hide();

                    //'<div class="nocardbox dis_block">' +
                    //                '<img src="../../assets/images/cardbreak.png">' +
                    //                '<div class="card-QRCode-tips font14">' + res.e + '</div>' +
                    //                '</div>';
                    //var codeImgHtml = '<div class="nocardbox dis_block"><img src="../../assets/images/cardbreak.png"></div>';
                    //$('#qrCodeSmall,#codeBox').html(codeImgHtml)
                    $('#qrCodeSmall,#qrCode').attr('src', '../../assets/images/cardbreak.png');
                    $('#qrCodeSmall,#qrCode').removeClass('thr-QRCode').addClass('marb20');
                    $('#qrCode').addClass('mart30 padtb10');
                    $('#myCardSmall_QRCode p:last').html(res.e)
                    $('#codeTip').html(res.e).addClass('padtb10');

                    //$('#codeTip').html(res.e);
                    ////二维码、条形码
                    //var barCode = res.d.BarCode;
                    //var qrCode = res.d.QrCode;
                    //if (!util.isNullOrEmpty(barCode) || !util.isNullOrEmpty(qrCode)) {

                    //}
                }
            }
        })
    },
    //解绑会员卡
    unBindMallCard: function () {
        invokeAPI($SiteDomain_API + 'user/UnBindMallCardAsync', { MallID: _mid }, {
            successCallback: function (res) {
                userCenter.getMallCard();
            }
        })
    },
    //个人中心功能模块
    getFunction: function (data) {
        var tempFun = doT.template($('#Card_Function').html());
        var html = tempFun(data)
        $("#div_card_function").html(html);
    },

    //左右、上下 滚屏
    initSwiper: function () {
        userCenter.initOneSwiper(1);//单图
        userCenter.initOneSwiper(1, 'vertical');//单图上下滚屏
        userCenter.initOneSwiper(3);//三图
        userCenter.initOneSwiper(4);//四图
        userCenter.initOneSwiper(6);//六图
    },
    initOneSwiper: function (slideCount, direction) {
        direction = direction || 'horizontal';
        var drtClass = direction == 'vertical' ? 'tmpl-slide-vert' : 'tmpl-slide-horz';
        //temp5多图滚动
        new Swiper(".temp5 .swiper-container.tmpl-slide" + slideCount + ":not(.swiper-container-horizontal)." + drtClass, {
            pagination: ".temp5 .swiper-pagination",
            slidesPerView: slideCount,
            paginationClickable: true,
            autoplay: 3000,
            loop: true,  //手动循环
            autoplayDisableOnInteraction: false,
            direction: direction
        });
    },

    //新人礼包
    getUserGiftPackage: function () {
        var postData = { MallID: _mid, GiftPackageType: 1 };
        invokeAPI($SiteDomain_API + "user/GetUserGiftPackage", postData, {
            successCallback: function (res) {
                if (res.d.length > 0) {
                    for (var i = 0; i < res.d.length; i++) {
                        if (!res.d[i].IsGet) {
                            if ($('#card_style_box').find('div #newerAward').length > 0 || $('#div_center').find('div #newerAward').length > 0) {
                                $('#newerAward').remove();
                                //$('#newerAward').slideDown(500);
                                //$('#gotoAward').html(res.d[i].GiftPackageName);
                                //$('#gotoAward').attr('data-href', $HomeUrl + "/promotion/detail?id=" + res.d[i].GiftPackageRefID + "&giftPackageID=" + res.d[i].GiftPackageID);
                            }
                            userCenter._getAwardHtml(res.d[i].GiftPackageRefID, res.d[i].GiftPackageID, res.d[i].GiftPackageName);
                        }
                    }
                }
            },
        })
    },
    _getAwardHtml: function (promotionID, giftID, giftName) {
        var awardHtml = '';
        var strAwardHtml = '<div style="overflow: hidden;" id="newerAward">' +
            '<div class="giftentry taL font14">' +
            '<i class="Sicon-gift marr10"></i>' +
            '<span id="gotoAward" data-href="' + $HomeUrl + '/promotion/detail?id=' + promotionID + '&giftPackageID=' + giftID + '">' + giftName + '</span>' +
            '<span class="delbtn" id="delBtn">×</span>' +
            '</div>' +
            '</div>';
        if (document.getElementById("userInfoTop") && $("#userInfoTop").siblings('#newerAward').length <= 0) {
            awardHtml = strAwardHtml;
            $("#userInfoTop").after(awardHtml);
        } else if ($('#div_center').siblings('#newerAward').length <= 0) {
            awardHtml = strAwardHtml;
            $(strAwardHtml).prependTo('#div_center');
        }
    },
    //完善个人资料 礼包
    getUserGiftPackageForMemerInfo: function () {
        var postData = { MallID: _mid, GiftPackageType: 2 };
        invokeAPI($SiteDomain_API + "user/GetUserGiftPackage", postData, {
            successCallback: function (res) {
                if (res.d.length > 0) {
                    for (var i = 0; i < res.d.length; i++) {
                        if (!res.d[i].IsGet) {
                            var awardHtml = '';
                            if ($("#newerAward").siblings('#memberInfoAward').length <= 0 || $('#memberInfoAward').css('height') == '0px') {
                                awardHtml = '<div style="overflow: hidden;" id="memberInfoAward">' +
                                    '<div class="giftentry taL font14">' +
                                    '<i class="Sicon-gift marr10"></i>' +
                                    '<span id="gotoMemberInfoAward" data-href="' + $HomeUrl + '/promotion/detail?id=' + res.d[i].GiftPackageRefID + '&giftPackageID=' + res.d[i].GiftPackageID + '">' + res.d[i].GiftPackageName + '</span>' +
                                    '<span class="delbtn" id="delBtnMI">×</span>' +
                                    '</div>' +
                                    '</div>';
                            }
                            if ($('#div_center').find('div #newerAward').length > 0 && $('#div_center').find('div #newerAward').attr('style').indexOf('0px') < 0) {
                                $("#newerAward").after(awardHtml);
                            }
                            if (document.getElementById("userInfoTop") && $("#userInfoTop").siblings('#newerAward').length <= 0) {
                                $("#userInfoTop").after(awardHtml);
                            }
                        }
                    }
                }
            },
        })
    },
    //获取实时会员信息 
    refreshMember: function () {
        invokeAPI($SiteDomain_API + 'user/GetMallCard', { MallID: _mid, ISRealBonus: true }, {
            successCallback: function (res) {
                $('#cardTitle').text(res.d.CardTitle);
                $('#bonus').text(res.d.Bonus);
                userCenter.getMallCard();
            }, errorCallback: function () {

            }, showLoadingFun: function () {
                ui_ctrl.showLoading('加载中...')
            }
        });
    },

    //将猫酷会员卡开到阿里卡包里
    getMallCardStatus: function () {
        var snsType = user_global.getSNSType();
        invokeAPI($SiteDomain_API + 'MallCard/GetMallConfigAndMallCardStatus', { MallID: _mid, OauthID: util.getCookie($OpenIDCookieName), SNSType: snsType }, {
            successCallback: function (res) {
                var flag = false;//是否展示开口碑卡入口
                var snsTypeList = res.d.CRMSNSTypeList;
                if (snsTypeList != null) {
                    for (i = 0; i < snsTypeList.length; i++) {
                        if (snsTypeList[i] == 6 && !res.d.IsISVMemberNormal) {
                            flag = true;
                        }
                    }
                }

                if (flag) {
                    $('#link_aliCard').closest('div .publicarea').slideDown(500);
                } else {
                    $('#link_aliCard').closest('div .publicarea').slideUp(500);
                }
            }, errorCallback: function () {

            }
        })
    },
    //重新开卡
    reCreateMallcard: function () {
        var strSetting = util.getLocalData('OpenCardField_' + $mid + '_' + center_mobile);

        invokeAPI($SiteDomain_API + "MallCard/ReCreateMallcard", { MallID: _mid, UserInfo: strSetting, InvitedUID: util.getCookie($Cookie_InviterID) }, {
            successCallback: function (res) {
                ui_ctrl.showTip('已收到您的请求,请稍等');
                $('#div_fail').hide();
                userCenter.getMallCard();
            }
        })
    },
    //我的券包，展示可用券数
    getCouponCount: function () {
        invokeAPI($SiteDomain_API + "Coupon/GetMyCouponCount", { MallID: _mid, SearchType: 1, PlatformTypeList: [1] }, {
            successCallback: function (res) {
                var couponCount = res.d;
                if (couponCount > 0) {
                    if ($(document.getElementById('#u142')).children('a').find('em').length <= 0) {
                        $(document.getElementById('#u142')).children('a').children('i').before('<span class="f_color666 font14 fr"><em class="fc_default">' + couponCount + '张</em>券可用</span>');
                    }
                }
            }
        })

    },
    //付费会员
    getMemberPlus: function () {
        invokeAPI($SiteDomain_Vip + "API/MemberPlus/Get", { MallID: _mid }, {
            successCallback: function (res) {
                var data = res.d;
                if (data != null) {
                    //付费会员首页
                    var tempPage = doT.template($('#cardplus_temp').html());
                    $('#cardplus_style_box').html(tempPage(data));
                }
            }, errorCallback: function () { }
        });
    }
}

// 向上翻滚效果
$.fn.sliderText = function (opts) {
    var defaults = {
        len: 1,
        speed: 1000
    }
    opts = $.extend({}, defaults, opts);
    var $ul = $('.clearfix', this),
        $li = $('.thumb', this),

        li_len = $li.length,
        li_h = $li.height(),
        item_len = Math.ceil(li_len / opts.len),
        slider_h = li_h * opts.len; //单次滚动高度

    $ul.wrap('<div class="slider_wrap"></div>');
    if (opts.count <= 1) {
        return;
    }
    var $ul_duplicate = $ul.clone();
    $('.slider_wrap', this).append($ul_duplicate);

    function animate(n, obj) {
        $('.slider_wrap .clearfix', obj).eq(0).animate({ 'margin-top': -slider_h * n }, opts.speed, function () {
            if (n >= item_len) {
                $('.slider_wrap .clearfix', obj).eq(0).css({ 'margin-top': 0 });
                $('.slider_wrap .clearfix', obj).eq(1).after($('.slider_wrap .clearfix', obj).eq(0));
                n = 0;
            }
            setTimeout(function () { animate(++n, obj); }, opts.speed);
        })
    }
    animate(0, this);
}

//退出登录
$(document).tapDelegate('#loginout', function () {
    //$('#loginout').live('click', function () {
    location.href = loginOutUrl;
})

//免费开卡
$(document).tapDelegate('#btnOpenCard', function () {
    //$('#btnOpenCard').live('click', function () {
    location.href = openCardUrl;
})

//刷新
$(document).tapDelegate('#refres', function () {
    //$('#refres').live('click', function () {
    // 30s内禁用按钮
    if ($(this).hasClass('disabled')) { return false }
    userCenter.getMallCard(true);
})

//开通会员卡
$(document).tapDelegate('#op-card', function () {
    //$('#op-card').click(function () {
    app.gotoPage(obcUrl);
})
//关联现有卡
$(document).tapDelegate('#bind-card', function () {
    //$('#bind-card').click(function () {
    app.gotoPage(obcUrl);
    //$(this).attr('data-href', $RegisterUrl);
})

//解绑会员卡
$(document).tapDelegate('#unbind_card', function () {
    app.gotoPage(ccUrl);
    ////$('#unbind_card').live('click', function () {
    //global.mcConfirm("确定换会员卡？", "换会员卡", function () {
    //    app.gotoPage(ccUrl);
    //    //userCenter.unBindMallCard();
    //});
})

//重新绑卡
$(document).tapDelegate('#reopen_card', function () {
    if (syncErrCode == 7) {//开卡超时
        userCenter.reCreateMallcard();
    } else {
        if (isNotFillFieldForReCreateMallCard)//如果是绑卡，则 直接重置开卡任务，无需进开卡字段页面
        {
            userCenter.reCreateMallcard();
        } else {
            app.gotoPage($SiteDomain + $mid + '/reopencard?redirectUrl=' + encodeURIComponent(location.href));
        }
    }
})

/*********************** 完善资料 *************************/
var cardInfo = {
    //获取会员卡配置
    getMallCardSetting: function () {
        var snsType = user_global.getSNSType();
        alert(snsType)
        invokeAPI($SiteDomain_API + "mallcardsetting/GetForMemberCard", { MallID: _mid, SNSType: snsType }, {
            successCallback: function (data) {
                console.log(data)
                //完善会员信息
                fieldList = data.d.RequiredFieldsList;
                var tempMC = doT.template($('#memberCard').html(), undefined);
                var html = tempMC(fieldList)
                $("#mcsList").prepend(html);
                mallCardID = data.d.MallCardID;
                //if ($('#Birthday').val() == '') {
                //    $('#Birthday').val('1985-01-01');
                //}
                //初始化日期
                lib.calendarInit();
            }
        });
    },
    //完善会员资料，获得的积分
    getBonus: function () {
        invokeAPI($SiteDomain_API + "Bonus/GetGainByBonusActionAsync", { MallID: _mid, BonusAction: 12 }, {
            successCallback: function (data) {
                var bonus = data.d;
                if (!util.isNullOrEmpty(bonus) && bonus > 0) {
                    //$('#mscMsg').show();
                    //$('#mcsBonus').text(bonus);
                }
            }
        })
    }
}

//提交
//$('#postCard').live('click', function () {tapDelegate
$('#postCard').tapDelegate(function () {
    var snsType = user_global.getSNSType();
    var settings = global.getReturnString(fieldList);
    if (!util.isNullOrEmpty(settings) && !settings) {
        //util.mcDialog('')
        return false;
    }
    var postData = { MallID: _mid, MallCardID: mallCardID, mcSetting: settings, OauthID: util.getCookie($OpenIDCookieName), DataSource: $ds, SNSType: snsType };
    invokeAPI($SiteDomain_API + "user/PostUser", postData, {
        successCallback: function (data) {
            app.backPage();
            //var userInfoUrl = $SiteDomain + $mid + '/info';//账户设置
            //app.gotoPage(userInfoUrl);
        }
    });
})

