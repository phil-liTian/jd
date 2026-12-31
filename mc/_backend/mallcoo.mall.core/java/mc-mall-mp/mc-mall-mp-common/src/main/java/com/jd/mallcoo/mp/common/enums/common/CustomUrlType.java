package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 自定义URL类型
 *
 * @author mallcoo
 */
public enum CustomUrlType implements CommonEnum {
    /**
     * 内部链接
     */
    INTERNAL(0, "内部链接"),
    /**
     * 外部链接
     */
    EXTERNAL(1, "外部链接"),
    /**
     * 小程序链接
     */
    MINI_PROGRAM(2, "小程序链接");

    private final int code;
    private final String desc;

    CustomUrlType(int code, String desc) {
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
