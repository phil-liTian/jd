package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class FindMMSTemplateStatusResult extends  MMSV2BaseResult{
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态", name = "Status")
    @JsonProperty("Status")
    private Integer status;
    /**
     * 审核状态
     */
    @ApiModelProperty(value = "第三方审核状态", name = "ThirdStatus")
    @JsonProperty("ThirdStatus")
    private String thirdStatus;
    /// <summary>
    /// 状态说明
    /// </summary>
    @ApiModelProperty(value = "状态说明", name = "ThirdStatusName")
    @JsonProperty("ThirdStatusName")
    private String thirdStatusName ;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getThirdStatus() {
        return thirdStatus;
    }

    public void setThirdStatus(String thirdStatus) {
        this.thirdStatus = thirdStatus;
    }

    public String getThirdStatusName() {
        return thirdStatusName;
    }

    public void setThirdStatusName(String thirdStatusName) {
        this.thirdStatusName = thirdStatusName;
    }
}
