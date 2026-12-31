package com.jd.mallcoo.mall.enums;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 状态枚举（外部模块存根）
 */
public enum Status implements CommonEnum {
    /**
     * 正常
     */
    Normal(1, "正常"),

    /**
     * 删除
     */
    Deleted(-1, "删除"),

    /**
     * 冻结
     */
    Freezed(0, "冻结");

    private final int code;
    private final String desc;

    Status(int code, String desc) {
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
