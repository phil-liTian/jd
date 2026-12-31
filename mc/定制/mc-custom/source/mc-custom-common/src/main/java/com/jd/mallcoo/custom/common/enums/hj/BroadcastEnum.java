package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public enum BroadcastEnum implements CommonEnum {
    CANCEL(-1,"取消广播"),
    NONE(0,"--"),
    To_be_broadcast(1,"待广播"),
    BROADCAST(2,"已广播");
    private final int code;
    private final String desc;
    BroadcastEnum(int code, String desc) {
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
