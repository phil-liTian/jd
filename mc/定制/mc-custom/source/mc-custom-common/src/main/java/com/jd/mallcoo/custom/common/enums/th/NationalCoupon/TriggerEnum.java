package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-08-21
 */
public enum TriggerEnum implements CommonEnum {
    /**
     * 每次进入
     */
    EACH_TIME(0,"每次进入"),
    /**
     * 首次进入
     */
    FIRST_TIME(1,"首次进入");

    private final int code;
    private final String desc;

    TriggerEnum(int code, String desc) {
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
