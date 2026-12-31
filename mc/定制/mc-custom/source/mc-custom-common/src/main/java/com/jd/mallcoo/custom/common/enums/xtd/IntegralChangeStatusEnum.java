package com.jd.mallcoo.custom.common.enums.xtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2023-08-18
 */
public enum IntegralChangeStatusEnum implements CommonEnum {
    /**
     * 绿心已回滚
     */
    RollBACK(-2,"绿心已回滚"),
    /**
     * 失败
     */
    FAIL(-1,"失败"),
    /**
     * 正在处理
     */
    Processing(0,"正在处理"),
    /**
     * 正常积绿心
     */
    success(1,"正常积绿心");
    private final int code;
    private final String desc;

    IntegralChangeStatusEnum(int code, String desc) {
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
