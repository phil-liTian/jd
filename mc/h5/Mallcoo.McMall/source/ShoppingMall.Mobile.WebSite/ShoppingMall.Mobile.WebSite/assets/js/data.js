var dataConfig = {
    payTypeSort: [99, 10,2, 9, 8,13],
    //支付方式
    payType: {
        99: { //MemberPoint 会员积分
            "className": "jifen",
            "isDefault": true,
            "name": jfName +"兑换",
        },
        10: {//AliPayWap 支付宝wap
            "className": "zhifubao",
            "name": "支付宝支付",
        },
        2: {//AliPay 支付宝客户端
            "className": "zhifubao",
            "name": "支付宝支付",
            "url": "mallcooapp://pay/alipay?payurl={payurl}&redirecturl={redirecturl}"
        },
        9: {//WeixinPay 微信开放平台支付
            "className": "weixin",
            "name": "微信支付",
            "url": "mallcooapp://pay/weixinpay?payurl={payurl}&redirecturl={redirecturl}"
        },
        13: {//UnionPayAllWay 银联全渠道支付
            "className": "unionpay",
            "name": "银联支付"
        }
        //,8: {//MpPay 微信公众平台支付
        //    "className": "weixin",
        //    "name": "微信支付"
        //}
    },
    //评论统计类型
    commentStaticsValueType: {
        5: "5星",
        4: "4星",
        3: "3星",
        2: "2星",
        1: "1星"
    }
};