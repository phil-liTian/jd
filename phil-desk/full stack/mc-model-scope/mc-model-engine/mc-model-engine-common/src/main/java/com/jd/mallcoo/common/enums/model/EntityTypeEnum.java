package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 变更日志实体类型枚举
 *
 * @author mallcoo
 */
public enum EntityTypeEnum implements CommonEnum {
    FIELD(1, "字段"),
    CAPABILITY(2, "能力域"),
    VERSION(3, "版本"),
    ROUTE(4, "路由模板"),
    PLAN(5, "方案"),
    SUBSCRIPTION(6, "订阅");

    private final Integer code;
    private final String desc;

    EntityTypeEnum(Integer code, String desc) {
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
