package com.jd.mallcoo.custom.mp.contract.request.bahq;

import io.swagger.annotations.ApiModelProperty;

/**
 * @Description 业主认证审批入参
 * @Author qianbingshun.1
 * @Date 2025/10/20 14:19
 **/
public class ApprovalRequest extends IDRequest{

    @ApiModelProperty("审批备注")
    private String reviewDesc;

    public String getReviewDesc() {
        return reviewDesc;
    }

    public void setReviewDesc(String reviewDesc) {
        this.reviewDesc = reviewDesc;
    }

}
