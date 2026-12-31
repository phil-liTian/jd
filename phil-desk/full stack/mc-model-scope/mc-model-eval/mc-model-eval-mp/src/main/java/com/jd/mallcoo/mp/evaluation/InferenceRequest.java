package com.jd.mallcoo.mp.evaluation;

/** 单样本同步推理请求。 */
public class InferenceRequest {
    private Long taskId;
    private Long setItemId;
    private String imageUrl;
    private Long modelId;

    public Long getTaskId() { return taskId; }
    public void setTaskId(Long taskId) { this.taskId = taskId; }
    public Long getSetItemId() { return setItemId; }
    public void setSetItemId(Long setItemId) { this.setItemId = setItemId; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public Long getModelId() { return modelId; }
    public void setModelId(Long modelId) { this.modelId = modelId; }
}
