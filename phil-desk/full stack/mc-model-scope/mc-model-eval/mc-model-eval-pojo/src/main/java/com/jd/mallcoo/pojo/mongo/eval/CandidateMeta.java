package com.jd.mallcoo.pojo.mongo.eval;

import org.springframework.data.mongodb.core.mapping.Field;

/** 候选推理元数据。 */
public class CandidateMeta {
    /** 实际模型 ID。 */
    @Field("model_id")
    private Long modelId;
    /** 网关请求 ID。 */
    @Field("request_id")
    private String requestId;

    public Long getModelId() { return modelId; }
    public void setModelId(Long modelId) { this.modelId = modelId; }
    public String getRequestId() { return requestId; }
    public void setRequestId(String requestId) { this.requestId = requestId; }
}
