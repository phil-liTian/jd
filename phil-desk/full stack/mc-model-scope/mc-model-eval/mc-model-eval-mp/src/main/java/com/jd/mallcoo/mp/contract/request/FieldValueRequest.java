package com.jd.mallcoo.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;

/** 字段值请求。 */
@Schema(description = "字段值请求")
public class FieldValueRequest {
    /** 字段数值编码。 */
    @NotNull(message = "字段 code 不能为空")
    @Positive(message = "字段 code 必须大于 0")
    private Integer code;
    /** 原始字符串值，允许空字符串但不允许 null。 */
    @NotNull(message = "字段 value 不能为空")
    private String value;

    public Integer getCode() { return code; }
    public void setCode(Integer code) { this.code = code; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
}
