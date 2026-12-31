var dataConfig = {
    payTypeSort: [99, 10, 2, 9, 8, 13],
    //支付方式
    payType: {
        //99: { //MemberPoint 会员积分
        //    "className": "js_payicons",
        //    "isDefault": true,
        //    "name": "积分兑换",
        //},
        10: {//AliPayWap 支付宝wap
            "className": "flm-pay pay-trea",
            "name": "支付宝",
        },
        2: {//AliPay 支付宝客户端
            "className": "flm-pay pay-trea",
            "name": "支付宝",
            "url": "mallcooapp://pay/alipay?payurl={payurl}&redirecturl={redirecturl}"
        },
        9: {//WeixinPay 微信开放平台支付
            "className": "flm-pay WeChat",
            "name": "微信支付",
            "url": "mallcooapp://pay/weixinpay?payurl={payurl}&redirecturl={redirecturl}"
        },
        //13: {//UnionPayAllWay 银联全渠道支付
        //    "className": "unionpay",
        //    "name": "银联支付"
        //}
        8: {//MpPay 微信公众平台支付
            "className": "flm-pay WeChat",
            "name": "微信支付"
        },
        88: {//支付宝App支付
            "className": "flm-pay pay-trea",
            "name": "支付宝",
        },
        89: {//支付宝Wap支付
            "className": "flm-pay pay-trea",
            "name": "支付宝",
        },
    }
};