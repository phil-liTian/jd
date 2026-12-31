var picmPub = {
    //支持跳转的投放渠道集合
    supportHrefChannel: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 14, 15, 25],

    //跳转投放渠道
    HrefChanel: function (channelID, refID) {
        var urlChannel;
        switch (channelID) {
            case 1: urlChannel = "#"; break; //微信
            case 2: urlChannel = Menu.siteMP + "a/hui/Promotion/ActivityList/?mallID=" + Tools.GetParam("mallID") + "&groupID=1"; break; //活动
            case 3: urlChannel = Menu.siteMP + "a/hui/Promotion/MallPromList?mallID=" + Tools.GetParam("mallID") + "&groupID=1"; break; //优惠
            case 4: urlChannel = Menu.siteMPTuan + "Tuan/TuanList/?mallID=" + Tools.GetParam("mallID") + "&groupID=3"; break; //团购
            case 5: urlChannel = Menu.siteMP_Lottery + "Lottery/LotteryList?mallID=" + Tools.GetParam("mallID") + ""; break; //抽奖
            case 6: urlChannel = Menu.siteMPUser + "Checkin/CheckInRecordList/?mallID=" + Tools.GetParam("mallID") + "&groupID=1"; break; //签到
            case 7: urlChannel = Menu.siteMPCatCoupon + "CatCoupon/List?mallID=" + Tools.GetParam("mallID") + "&groupID=1&ruleNo=" + refID; break; //猫管家发券
            case 8: urlChannel = Menu.siteUrl + "PQR/PQRTCode/List?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1"; break; //小票二维码
            case 9: urlChannel = Menu.siteUrl + "MPPutInCoupon/index?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1"; break; //后台发券
            case 10: urlChannel = Menu.siteMPGift + "GiftOrder/List?mallID=" + Tools.GetParam("mallID") + "&groupID=6"; break;//积分换礼
            case 11: urlChannel = Menu.siteMPContent + "survey/survey/list?mallID=" + Tools.GetParam("mallID") + "&groupID=1"; break;//问卷调查
            case 12: urlChannel = "#"; break;//开放平台
            case 13: urlChannel = Menu.siteMP + "a/console/gift/RedeemCode/List?mallID=" + Tools.GetParam("mallID") + "&groupID=1"; break;//兑换码 
            case 14: urlChannel = Menu.siteMPIncentive + "Incentive/List?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1"; break;//满赠
            case 15: urlChannel = Menu.siteMPGiftCard + "Activity/List?mallID=" + Tools.GetParam("mallID") + "&groupID=3"; break;//礼品卡促销
            case 25: urlChannel = Menu.siteMPShopping + "MallProduct/Index?mallID=" + Tools.GetParam("mallID"); break;//电商
            default: break;
        }
        //return urlChannel;
        if (urlChannel != "#") {
            window.open(urlChannel);
        }
    },
}