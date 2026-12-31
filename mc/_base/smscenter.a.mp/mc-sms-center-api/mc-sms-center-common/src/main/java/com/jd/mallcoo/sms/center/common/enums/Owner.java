package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-04-25
 */
public enum Owner  implements CommonEnum {
    /**
     * 猫酷平台
     */
    MALL_COO(0,"猫酷平台"),
    /**
     * 项目自有
     */
    Mall(1,"项目自有");
    private final int code;
    private final String desc;

    Owner(int code, String desc) {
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
