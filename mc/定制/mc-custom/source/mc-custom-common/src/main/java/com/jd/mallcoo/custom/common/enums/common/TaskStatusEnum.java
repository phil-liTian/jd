package com.jd.mallcoo.custom.common.enums.common;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author gelian
 * @date 2023/9/28
 */
public enum TaskStatusEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0, ""),

    Waiting(1, "待执行"),

    Executing(2, "执行中"),

    Success(3, "执行成功"),

    Fail(4, "执行失败");

    private final int code;
    private final String desc;

    TaskStatusEnum(int code, String desc) {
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
