package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 方案类型枚举
 *
 * @author mallcoo
 */
public enum PlanTypeEnum implements CommonEnum {
    FORMAL(1, "正式"),
    TEST(2, "测试");

    private final Integer code;
    private final String desc;

    PlanTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
