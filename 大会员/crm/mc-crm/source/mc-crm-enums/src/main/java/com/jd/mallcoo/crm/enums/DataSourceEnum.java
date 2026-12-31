package com.jd.mallcoo.crm.enums;

/**
 * 数据来源枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public enum DataSourceEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 安卓
     */
    ANDROID(1, "安卓"),
    /**
     * 苹果
     */
    IOS(2, "苹果"),
    /**
     * 网站
     */
    WEB(3, "网站"),
    /**
     * 商家设备
     */
    SHOP_DEVICE(4, "商家设备"),
    /**
     * 微信接口
     */
    WEIXIN(5, "微信接口"),
    /**
     * Portal
     */
    PORTAL(6, "Portal"),
    /**
     * 支付宝App
     */
    ALIPAY(7, "支付宝App"),
    /**
     * 车场成万定制
     */
    PARK_CHENWAN(8, "车场成万定制"),
    /**
     * 平安付
     */
    PINGANFU(9, "平安付"),
    /**
     * 新美大
     */
    MEITUAN(10, "新美大"),
    /**
     * 微信小程序
     */
    MINI_WEIXIN(11, "微信小程序"),
    /**
     * 微信会员卡
     */
    WEIXIN_CARD(12, "微信会员卡"),
    /**
     * 美味
     */
    MEIWEI(13, "美味"),
    /**
     * 及刻快应用
     */
    JIKEKUAIYINGYONG(14, "及刻快应用"),
    /**
     * 淘宝
     */
    TAOBAO(15, "淘宝"),
    /**
     * 招商银行
     */
    CMB(16, "招商银行"),
    /**
     * 管理后台
     */
    MANAGEMENT_BACKSTAGE(17, "管理后台"),
    /**
     * POS
     */
    POS(18, "POS"),
    /**
     * 智慧大屏
     */
    SCREEN(19, "智慧大屏"),
    /**
     * 智慧大屏至移动端
     */
    SCREEN_TO_MOBILE(20, "智慧大屏至移动端"),
    /**
     * 支付宝小程序
     */
    MINI_ALI_PAY(21, "支付宝小程序"),
    /**
     * 云闪付
     */
    YUNSHANFU(22, "云闪付"),

    /**
     * 抖店
     */
    DOUDIAN(23, "抖店"),

    /**
     * 抖音小程序
     */
    TIKTOKAPPLET(24, "抖音小程序"),

    /**
     * 美团平台2024：美团
     */
    MEITUANBYMT(25, "美团平台2024：美团"),

    /**
     * 美团平台2024：点评
     */
    MEITUANBYDP(26, "美团平台2024：点评"),

    /**
     * 支付宝NFC
     */
    ALIPAYNFC(27, "支付宝NFC"),

    /**
     * 抖音来客
     */
    DOUYINLAIKE(28, "抖音来客"),

    /**
     * 京东
     */
    JD(29, "京东"),
    ;

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final DataSourceEnum[] VALUES = DataSourceEnum.values();

    DataSourceEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static DataSourceEnum getEnum(int code) {
        for (DataSourceEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
