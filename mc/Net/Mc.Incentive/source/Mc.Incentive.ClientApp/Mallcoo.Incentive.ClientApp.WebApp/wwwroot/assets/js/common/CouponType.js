//卡券相关基本信息转换

var couponType = {
    //不同的卡券类别，获取其对应的Class样式
    getClass: function (type) { 
        var className = "";
        switch (type) {
            case 1: //代金券
                className = "archkind1";
                break;
            case 2: //折扣券
                className = "archkind2";
                break;
            case 3: //兑换券
                className = "archkind3";
                break;
            case 4: //优惠券
                className = "archkind4";
                break;
            case 5: //停车券
                className = "archkind5";
                break;
            case 6: //团购券
                className = "archkind6";
                break;
        }
        return className;
    },
    //不同的卡券类别，获取其对应的不同简称
    getDesc: function (type) {  
        var desc = "";
        switch (type) {
            case 1: //代金券
                desc = "代";
                break;
            case 2: //折扣券
                desc = "折";
                break;
            case 3: //兑换券
                desc = "兑";
                break;
            case 4: //优惠券
                desc = "惠";
                break;
            case 5: //停车券
                desc = "停";
                break;
            case 6: //团购券
                desc = "团";
                break;
        }
        return desc;
    },
    //券名称长度截取
    getName: function (name) {
        if (name.length > 9) {
            name = name.substr(0, 9) + "...";
        }
        return name;
    }
}