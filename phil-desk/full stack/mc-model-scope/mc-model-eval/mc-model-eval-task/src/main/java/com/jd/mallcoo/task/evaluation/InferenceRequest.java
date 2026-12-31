package com.jd.mallcoo.task.evaluation;

/** mc-model-engine 的单样本同步推理请求。 */
public class InferenceRequest {
    private Long mallId;
    private byte[] imageByteData;
    private String imageUrl;
    private byte[] compareImageByteData;
    private String compareImageUrl;
    private String orderNo;
    private Integer sourceType;
    private Long modelVersionId;

    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }
    public byte[] getImageByteData() { return imageByteData; }
    public void setImageByteData(byte[] imageByteData) { this.imageByteData = imageByteData; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public byte[] getCompareImageByteData() { return compareImageByteData; }
    public void setCompareImageByteData(byte[] compareImageByteData) { this.compareImageByteData = compareImageByteData; }
    public String getCompareImageUrl() { return compareImageUrl; }
    public void setCompareImageUrl(String compareImageUrl) { this.compareImageUrl = compareImageUrl; }
    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public Integer getSourceType() {return sourceType;}
    public void setSourceType(Integer sourceType) {this.sourceType = sourceType;}
    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }
}
