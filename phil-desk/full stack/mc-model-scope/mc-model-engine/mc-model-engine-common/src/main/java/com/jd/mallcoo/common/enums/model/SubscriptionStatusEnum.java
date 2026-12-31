package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 订阅状态枚举
 *
 * @author mallcoo
 */
public enum SubscriptionStatusEnum implements CommonEnum {
    INEFFECTIVE(0, "失效"),
    EFFECTIVE(1, "生效");

    private final Integer code;
    private final String desc;

    SubscriptionStatusEnum(Integer code, String desc) {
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
