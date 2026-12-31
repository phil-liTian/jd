package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.jd.mallcoo.custom.mp.contract.base.StatusRequest;

public class HJEmployeeStatusRequest extends StatusRequest {
    private String reviewComments;

    public String getReviewComments() {
        return reviewComments;
    }

    public void setReviewComments(String reviewComments) {
        this.reviewComments = reviewComments;
    }
}
