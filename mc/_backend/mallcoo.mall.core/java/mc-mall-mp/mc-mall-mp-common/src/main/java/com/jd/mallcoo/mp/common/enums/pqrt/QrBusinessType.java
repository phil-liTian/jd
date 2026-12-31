package com.jd.mallcoo.mp.common.enums.pqrt;

/**
 * 二维码业务类型枚举
 */
public enum QrBusinessType {
    /**
     * 停车场
     */
    Park(1, "停车场"),

    /**
     * 场内WiFi
     */
    Wifi(2, "场内WiFi"),

    /**
     * 场内海报
     */
    Poster(3, "场内海报"),

    /**
     * 商户店铺
     */
    Shop(4, "商户店铺"),

    /**
     * 其他
     */
    Other(5, "其他"),

    /**
     * 地推人员
     */
    GroundStaff(6, "地推人员"),

    /**
     * 卡券小票
     */
    CardVoucher_SmallTicket(7, "卡券小票");

    private final int code;
    private final String desc;

    QrBusinessType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
