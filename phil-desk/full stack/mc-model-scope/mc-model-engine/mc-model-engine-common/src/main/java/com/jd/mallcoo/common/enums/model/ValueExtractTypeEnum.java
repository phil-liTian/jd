package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 字段提取类型枚举
 *
 * @author mallcoo
 */
public enum ValueExtractTypeEnum implements CommonEnum {
    JSON(1, "json"),
    STRING(2, "string"),
    ;

    private final Integer code;
    private final String desc;

    ValueExtractTypeEnum(Integer code, String desc) {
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