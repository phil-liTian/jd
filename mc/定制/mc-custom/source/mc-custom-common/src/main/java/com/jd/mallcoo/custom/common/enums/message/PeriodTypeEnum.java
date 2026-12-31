package com.jd.mallcoo.custom.common.enums.message;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 13:37
 * @desc : 任务周期类型
 */
public enum PeriodTypeEnum implements CommonEnum {
    /**
     * 长期有效
     */
    LongValid(1, "长期有效"),
    /**
     * 自定义时间有效
     */
    SpecifiedValid(2, "自定义时间有效");

    private final int code;
    private final String desc;

    PeriodTypeEnum(int code, String desc) {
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
