package com.jd.mallcoo.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别值。
 */
@Schema(description = "识别值")
public class FieldValueDto {

    /** 字段数值编码。 */
    private Integer code;

    /** 字段原始字符串值。 */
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
