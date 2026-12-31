package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * SNS网站类别
 */
public enum SNSType implements CommonEnum {
    
    Sina(1, "新浪微博"),
    Tencent(2, "腾讯微博"),
    WeiXin(3, "微信号"),
    NuoMi(4, "糯米"),
    XHUser(5, "星河左邻右家用户"),
    AliPay(6, "支付宝"),
    MeiTuan(7, "新美大"),
    WeChatMiniProgram(8, "微信小程序"),
    TMall(9, "天猫APP"),
    CMB(10, "招商银行"),
    Yunshanfu(11, "云闪付"),
    DistributionApp(12, "分销App"),
    EnterpriseWeChat(13, "企业微信"),
    APP(14, "APP"),
    DouYin(15, "DouYin");
    
    private final int code;
    private final String desc;
    
    SNSType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
