package com.jd.mallcoo.custom.common.enums.dfxtd;

import com.jd.mallcoo.custom.common.enums.CommonEnum;


public enum RewardStatusEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0, "无奖励"),

    Success(1, "奖励发放成功"),

    Waiting(2, "待发放"),

    Sending(3, "发放中"),

    PartialSuccess(4, "部分发放成功"),

    Fail(5, "发放失败"),
    ;

    private final int code;
    private final String desc;

    RewardStatusEnum(int code, String desc) {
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
