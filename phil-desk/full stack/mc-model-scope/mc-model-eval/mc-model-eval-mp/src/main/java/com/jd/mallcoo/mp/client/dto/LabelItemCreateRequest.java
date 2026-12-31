package com.jd.mallcoo.mp.client.dto;

import java.util.List;

public class LabelItemCreateRequest {
    private Long sourceItemId;
    private String imageUrl;
    private List<LabelFieldValueRequest> sourceValues;
    public Long getSourceItemId() { return sourceItemId; }
    public void setSourceItemId(Long sourceItemId) { this.sourceItemId = sourceItemId; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public List<LabelFieldValueRequest> getSourceValues() { return sourceValues; }
    public void setSourceValues(List<LabelFieldValueRequest> sourceValues) { this.sourceValues = sourceValues; }
}
