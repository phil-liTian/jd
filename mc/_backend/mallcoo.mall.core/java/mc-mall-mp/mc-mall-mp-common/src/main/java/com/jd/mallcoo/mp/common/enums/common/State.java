package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 状态
 *
 * @author mallcoo
 */
public enum State implements CommonEnum {
    /**
     * 删除
     */
    Deleted(-1, "删除"),
    /**
     * 禁用
     */
    Freezed(0, "禁用"),
    /**
     * 启用
     */
    Normal(1, "启用");

    private final int code;
    private final String desc;

    State(int code, String desc) {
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
