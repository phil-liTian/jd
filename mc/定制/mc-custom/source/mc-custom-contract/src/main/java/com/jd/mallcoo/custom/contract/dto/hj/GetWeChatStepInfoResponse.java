package com.jd.mallcoo.custom.contract.dto.hj;

import io.swagger.annotations.ApiModelProperty;

public class GetWeChatStepInfoResponse {
    @ApiModelProperty("步数")
    private Long stepNumber;

    @ApiModelProperty("步行任务状态")
    private Integer stepStatus;

    @ApiModelProperty("状态描述")
    private String statusDes;

    public Long getStepNumber() {
        return stepNumber;
    }

    public void setStepNumber(Long stepNumber) {
        this.stepNumber = stepNumber;
    }

    public Integer getStepStatus() {
        return stepStatus;
    }

    public void setStepStatus(Integer stepStatus) {
        this.stepStatus = stepStatus;
    }

    public String getStatusDes() {
        return statusDes;
    }

    public void setStatusDes(String statusDes) {
        this.statusDes = statusDes;
    }
}
