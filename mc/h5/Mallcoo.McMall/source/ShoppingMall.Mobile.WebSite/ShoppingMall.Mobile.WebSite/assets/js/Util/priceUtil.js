//价格相关帮助类
var priceUtil = {
    //获取对应价格
    //price：价格
    //et：商品计费类别
    getPrice: function (data) {
        var _price = 0;
        if (!data.et || (data.et & 1) == 1 || data.et == 4) {
            _price = util.numFormat(data.value, 2);
        }
        return _price;
    },
    //获取对应积分
    //bonus：积分
    //et：商品计费类别
    getBonus: function (data) {
        var _bonus = 0;
        if (!data.et || (data.et & 2) == 2 || data.et == 4) {
            _bonus = util.numFormat(data.value, 0);
        }
        return _bonus;
    },
    //获取 “总计描述”
    getPriceDesc: function (payType, memberPay, price, bonus) {
        price = priceUtil.getPrice({ value: price});
        bonus = priceUtil.getBonus({ value: bonus});
        var priceDesc = "";
        //金额支付
        if (payType && payType != 0) {
            priceDesc += price + "元";
        }
        //xx元+xx积分 混合支付
        if (payType && payType != 0 && memberPay) {
            priceDesc += "+";
        }
        //积分支付
        if (memberPay) {
            priceDesc += bonus + "积分";
        }
        return priceDesc;
    },

    getPriceDesc2: function (price, bonus) {
        price = priceUtil.getPrice({ value: price });
        bonus = priceUtil.getBonus({ value: bonus });
        var priceDesc = "";
        //金额支付
        if (price && price != 0) {
            priceDesc += price + "元";
        }
        //xx元+xx积分 混合支付
        if (bonus && bonus != 0 && price && price != 0) {
            priceDesc += "+";
        }
        //积分支付
        if (bonus && bonus != 0 ) {
            priceDesc += bonus + "积分";
        }
        return priceDesc;
    }
}