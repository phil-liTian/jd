package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 数据来源
 */
public enum DataSource implements CommonEnum {
    
    Android(1, "安卓"),
    IOS(2, "苹果"),
    Web(3, "网站"),
    ShopDevice(4, "商家设备"),
    Weixin(5, "微信接口"),
    Portal(6, "Portal"),
    AliPay(7, "支付宝App"),
    Park_ChenWan(8, "车场成万定制"),
    PinganFU(9, "平安付"),
    MeiTuan(10, "新美大"),
    MiniWeixin(11, "微信小程序"),
    WeixinCard(12, "微信会员卡"),
    Meiwei(13, "美味"),
    JiKeKuaiYingYong(14, "及刻快应用"),
    Taobao(15, "淘宝"),
    CMB(16, "招商银行"),
    ManagementBackstage(17, "管理后台"),
    Pos(18, "Pos"),
    Screen(19, "智慧大屏"),
    ScreenToMobile(20, "智慧大屏至移动端"),
    MiniAliPay(21, "支付宝小程序"),
    Yunshanfu(22, "云闪付"),
    DouDian(23, "抖店"),
    TiktokApplet(24, "抖音小程序");
    
    private final int code;
    private final String desc;
    
    DataSource(int code, String desc) {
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
