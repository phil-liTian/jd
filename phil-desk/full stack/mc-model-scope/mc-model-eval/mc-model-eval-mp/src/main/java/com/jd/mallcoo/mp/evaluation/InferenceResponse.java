package com.jd.mallcoo.mp.evaluation;

import com.jd.mallcoo.pojo.mongo.eval.FieldValue;

import java.util.List;

/** 模型网关的领域响应。 */
public class InferenceResponse {
    private boolean successful;
    private String errorMessage;
    private String requestId;
    private Long modelId;
    private List<FieldValue> values;

    public boolean isSuccessful() { return successful; }
    public void setSuccessful(boolean successful) { this.successful = successful; }
    public String getErrorMessage() { return errorMessage; }
    public void setErrorMessage(String errorMessage) { this.errorMessage = errorMessage; }
    public String getRequestId() { return requestId; }
    public void setRequestId(String requestId) { this.requestId = requestId; }
    public Long getModelId() { return modelId; }
    public void setModelId(Long modelId) { this.modelId = modelId; }
    public List<FieldValue> getValues() { return values; }
    public void setValues(List<FieldValue> values) { this.values = values; }
}
