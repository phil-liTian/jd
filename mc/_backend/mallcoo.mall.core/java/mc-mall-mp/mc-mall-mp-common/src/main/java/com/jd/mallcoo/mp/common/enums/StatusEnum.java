package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 状态枚举
 *
 * @author mallcoo
 */
public enum StatusEnum implements CommonEnum {
    /**
     * 删除
     */
    DELETED(-1, "删除"),
    /**
     * 禁用
     */
    FREEZED(0, "禁用"),
    /**
     * 启用
     */
    NORMAL(1, "启用");

    private final int code;
    private final String desc;

    StatusEnum(int code, String desc) {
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
