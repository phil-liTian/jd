package com.jd.mallcoo.mp.client.dto;

public class LabelWorkflowConfigRequest {
    private Integer reviewMode;
    private Boolean reviewerMustDiffer;
    public Integer getReviewMode() { return reviewMode; }
    public void setReviewMode(Integer reviewMode) { this.reviewMode = reviewMode; }
    public Boolean getReviewerMustDiffer() { return reviewerMustDiffer; }
    public void setReviewerMustDiffer(Boolean reviewerMustDiffer) { this.reviewerMustDiffer = reviewerMustDiffer; }
}
