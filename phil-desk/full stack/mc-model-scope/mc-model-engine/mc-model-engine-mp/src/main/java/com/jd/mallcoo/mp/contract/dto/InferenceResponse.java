package com.jd.mallcoo.mp.contract.dto;

import java.util.Map;

/**
 * 识别响应（mp 侧 DTO，与服务模块 InferenceResponse 字段对齐）
 *
 * @author mallcoo
 */
public class InferenceResponse {
    private Integer status;
    private Map<String, FieldResult> fields;

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Map<String, FieldResult> getFields() { return fields; }
    public void setFields(Map<String, FieldResult> fields) { this.fields = fields; }
}