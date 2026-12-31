package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 操作表枚举
 *
 * @author mallcoo
 */
public enum TableTypeEnum implements CommonEnum {
    /**
     * 商场表
     */
    MALL(1, "商场表");

    private final int code;
    private final String desc;

    TableTypeEnum(int code, String desc) {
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
