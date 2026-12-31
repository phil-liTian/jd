package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券展示类型
 */
public enum CouponShowType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 二维码|1
     */
    QRCode(1, "二维码"),

    /**
     * 条形码|2
     */
    BarCode(2, "条形码"),

    /**
     * 第三方条形码|3
     */
    ThirdPartyBarCode(3, "第三方条形码"),

    /**
     * 第三方二维码|4
     */
    ThirdPartyQRCode(4, "第三方二维码"),

    /**
     * 按钮|5
     */
    Button(5, "按钮"),

    /**
     * 不展示券码|6
     */
    DoNotShowCode(6, "不展示券码");

    private final int code;
    private final String desc;

    CouponShowType(int code, String desc) {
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
