package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 识别结果中的 code:value 值对象。
 */
public class FieldValue {

    /** 字段数值编码。 */
    @Field("code")
    private Integer code;

    /** 字段原始字符串值，空字符串代表明确的空值。 */
    @Field("value")
    private String value;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
