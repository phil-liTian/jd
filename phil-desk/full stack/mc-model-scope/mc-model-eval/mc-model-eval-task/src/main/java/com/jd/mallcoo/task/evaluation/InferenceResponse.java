package com.jd.mallcoo.task.evaluation;

import java.util.Map;

/** mc-model-engine 的识别响应。 */
public class InferenceResponse {
    private Map<String, InferenceFieldResult> fields;
    private Integer status;

    public Map<String, InferenceFieldResult> getFields() { return fields; }
    public void setFields(Map<String, InferenceFieldResult> fields) { this.fields = fields; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

}
