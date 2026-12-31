package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import io.swagger.annotations.ApiModelProperty;

public class BatchTagHJEmployeeResponse {

    @ApiModelProperty(value = "成功打标签的用户数")
    private Integer successCount;

    @ApiModelProperty(value = "失败的用户数")
    private Integer failCount;

    @ApiModelProperty(value = "详细信息")
    private String message;

    public Integer getSuccessCount() {
        return successCount;
    }

    public void setSuccessCount(Integer successCount) {
        this.successCount = successCount;
    }

    public Integer getFailCount() {
        return failCount;
    }

    public void setFailCount(Integer failCount) {
        this.failCount = failCount;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
