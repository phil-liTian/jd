;
var bindCardField = {};
var cardNo = '';//猫酷存的第三方会员卡NO
var cardID = '';//猫酷存的第三方会员卡ID
var snsType = user_global.getSNSType();
var bindCardFieldsList;
var settings;
var haveBindCardFieldsList = false;//是否有绑卡字段
var fieldList = "";//必填和选填信息

//绑卡字段
$(document).tapDelegate('#btn_step2', function () {
    user.checkMallCard();
})

//选择卡
$(document).tapDelegate(".carditems .item", function () {
    if (!$(this).hasClass("cur")) {
        cardSelectedIndex = $(".carditems .item").index(this);
        $(".item").removeClass("cur").siblings();
        $(this).removeClass("cur").addClass("cur").siblings();
    }
})

$(document).tapDelegate('#btn_Submit', function () {
    mcSetting = bindCardField[cardSelectedIndex];
    var cNo = mcSetting.CardNo;
    var cID = mcSetting.RefID;
    if (cardNo == cNo && cardID == cID) {
        app.gotoPage($SiteDomain + $mid + '/center');
        //app.backPage();
        return false;
    }
    var isChecked = false;
    $("#cardList .item").each(function () {
        if ($(this).hasClass('cur')) {
            isChecked = true;
        }
    });
    if (!isChecked) {
        ui_ctrl.mcDialog('请选择一张会员卡');
        return false;
    }
    user.changeCard(mcSetting.RefID);
})

var user = {
    //获取会员卡配置
    getMallCardSetting: function () {
        url = $SiteDomain_API + "mallcardsetting/GetForOpenCard";
        data = { MallID: _mid, BindSearchType: 2 }
        invokeAPI(url, data, {
            successCallback: function (data) {
                mallCardSetting = data.d;
                haveBindCardFieldsList = mallCardSetting.HaveBindCardFieldsList;//是否有绑卡字段
                if (mallCardSetting.HaveBindCardFieldsList) {
                    bindCardFieldsList = mallCardSetting.BindCardFieldsList;
                    if (bindCardFieldsList != null && bindCardFieldsList.length > 0) {
                        spa._fnPopStateHandler('#p=openorbindcard');
                    } else {
                        spa._fnPopStateHandler('#p=ChangeCardInside');
                    }
                } else {
                    spa._fnPopStateHandler('#p=ChangeCardInside');
                }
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
    //展示绑卡页面，并且填充此页
    fillOpenCard: function () {
        var openCardList;
        openCardList = mallCardSetting.BindCardFieldsList;
        var tempOC = doT.template($('#openCard').html(), undefined);
        var html = tempOC(openCardList)
        $("#CardSettingFiled").prepend(html);
        //初始化日期
        lib.calendarInit();
        $('#registerpg').addClass('dis_none');

        user_global.include($SiteDomain + 'assets/js/user/keyboard.js', user_global.include_plate);
    },
    //注册即开卡，验证卡信息
    checkMallCard: function () {
        settings = global.getReturnString(bindCardFieldsList);
        if (!util.isNullOrEmpty(settings) && !settings) {
            return false;
        }
        url = $SiteDomain_API + "user/CheckMallCard";

        var postData = { MallID: _mid, Mobile: user_global.getUserInfoCookie('mobile'), mcSetting: settings, HaveBindCardFieldsList: true };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                //window.history.replaceState(null, '', '#p=openorbindcard');
                spa._showContent('#p=ChangeCardInside');
                //user.fillChooseCard(settings);
            }
        })
    },
    //展示选卡页面，并且填充此页
    fillChooseCard: function (settings) {
        $('#btn_Submit').hide();
        url = $SiteDomain_API + "MallCard/GetThirdListForUID";

        invokeAPI(url, { MallID: _mid, Mobile: user_global.getUserInfoCookie('mobile'), UserInfo: settings, BindSearchType: 2, OauthID: openid }, {
            successCallback: function (res) {
                $('#btn_Submit').show();
                var cardHtml = '';
                //存在,显示卡相关信息
                var cardList = res.d.ThirdCardList;
                if (res.d.OVList && cardList) {
                    bindCardField = JSON.parse(res.d.OVList);
                    cardNo = res.d.CardNo;
                    cardID = res.d.RefID;
                    for (i = 0; i < cardList.length; i++) {
                        var div1 = '<div class="item">';
                        if (cardList[i].CardNO == cardNo) {
                            div1 = '<div class="item cur">';
                        }
                        cardHtml += div1 +
                            '<div class="inner">' +
                                '<img src="' + util.formatImgUrl(cardList[i].CardPhoto, 750, 0, 3) + '" />' +
                                '<i class="Sicon-nocheck"></i>' +
                            '</div>' +
                            '<p class="cardtype">' + cardList[i].CardTitle + '<em>' + cardList[i].CardNO + '</em></p></div>'
                    }
                    $("#cardList").html(cardHtml);
                }
                else {
                    ui_ctrl.showTip('没有找到会员卡，请联系商场客服人员处理~');
                    $('#btn_Submit').hide();
                }
            },
        });
    },
    //更换会员卡
    changeCard: function (refID) {
        url = $SiteDomain_API + "user/ChangeCard";
        var jsonUserInfo = mcSetting;
        var jsonSetting = (new Function('return ' + settings))()
        for (var item2 in jsonSetting) {
            for (var item1 in mcSetting) {
                if (item1 == item2) {
                    jsonUserInfo[item2] = jsonSetting[item2];
                    delete jsonSetting[item2];
                }
            }
        }
        for (var item in jsonSetting) {
            jsonUserInfo[item] = jsonSetting[item];
        }
        var strUserInfo = JSON.stringify(jsonUserInfo);
        var postData = { MallID: _mid, SNSType: snsType, mcSetting: strUserInfo, OauthID: openid,UnionID:util.getCookie($Cookie_UnionID), RefID: refID, DataSource: $ds, InvitedUID: util.getCookie($Cookie_InviterID), BusinessSourceID: businessSourceID, BusinessSourceData: businessSourceData };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                app.gotoPage($SiteDomain + $mid + '/center');
                //ui_ctrl.mcDialog('换卡成功', '确定', function () {
                //    app.gotoPage($SiteDomain + $mid + '/center');
                //});
            }, errorCallback: function (res) {
                if (res.m == 407) {
                    $('#error').show().html(res.e);
                    //3秒钟后 隐藏错误提示
                    setTimeout(function () {
                        $('#error').hide();
                        app.gotoPage($SiteDomain + $mid + '/center');
                    }, 3000)
                }
            },
        });
    }
}