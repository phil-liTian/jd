package com.jd.mallcoo.mp.contract.dto;

/**
 * 字段识别结果（mp 侧 DTO，与服务模块 FieldResult 字段对齐）
 *
 * @author mallcoo
 */
public class FieldResult {
    private Object value;
    private Integer status;
    private String errorCode;

    public Object getValue() { return value; }
    public void setValue(Object value) { this.value = value; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }
}