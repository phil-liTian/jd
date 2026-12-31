package com.jd.mallcoo.mp.contract.vo;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 版本测试字段级结果
 *
 * @author mallcoo
 */
@Schema(description = "字段级识别结果")
public class VersionTestField {

    @Schema(description = "字段名称")
    private String fieldName;

    @Schema(description = "识别值")
    private Object value;

    @Schema(description = "字段状态 1-成功 3-失败")
    private Integer fieldStatus;

    @Schema(description = "失败错误码")
    private String errorCode;

    public String getFieldName() {
        return fieldName;
    }

    public void setFieldName(String fieldName) {
        this.fieldName = fieldName;
    }

    public Object getValue() {
        return value;
    }

    public void setValue(Object value) {
        this.value = value;
    }

    public Integer getFieldStatus() {
        return fieldStatus;
    }

    public void setFieldStatus(Integer fieldStatus) {
        this.fieldStatus = fieldStatus;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }
}