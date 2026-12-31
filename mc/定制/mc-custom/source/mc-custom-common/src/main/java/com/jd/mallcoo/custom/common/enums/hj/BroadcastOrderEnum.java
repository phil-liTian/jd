package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public enum BroadcastOrderEnum implements CommonEnum {
    CANCEL(-1,"已取消"),
    NONE(0,"--"),
    NORMAL(1,"已下单");
    private final int code;
    private final String desc;
    BroadcastOrderEnum(int code, String desc) {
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
