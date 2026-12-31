package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class MembershipChangeInfoDto extends MembershipChangeHistoryDto {

    @ApiModelProperty(value = "返回代码")
    @JsonProperty("ReturnCode")
    private Integer returnCode;

    @ApiModelProperty(value = "返回信息")
    @JsonProperty("ReturnMessage")
    private String returnMessage;

    @ApiModelProperty(value = "返回时间，格式：yyyy-MM-dd HH:mm:ss")
    @JsonProperty("ReturnTime")
    private String returnTime;

    public Integer getReturnCode() {
        return returnCode;
    }

    public void setReturnCode(Integer returnCode) {
        this.returnCode = returnCode;
    }

    public String getReturnMessage() {
        return returnMessage;
    }

    public void setReturnMessage(String returnMessage) {
        this.returnMessage = returnMessage;
    }

    public String getReturnTime() {
        return returnTime;
    }

    public void setReturnTime(String returnTime) {
        this.returnTime = returnTime;
    }
}