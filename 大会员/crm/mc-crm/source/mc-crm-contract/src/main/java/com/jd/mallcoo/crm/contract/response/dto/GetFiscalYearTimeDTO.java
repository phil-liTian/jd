package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value="返回本财年计算时间接口Response")
public class GetFiscalYearTimeDTO {

    /**
     * 本财年的开始时间
     */
    @ApiModelProperty(value = "本财年的开始时间")
    private LocalDateTime fiscalYearStartTime;

    /**
     * 本财年的结束时间
     */
    @ApiModelProperty(value = "本财年的结束时间")
    private LocalDateTime fiscalYearEndTime;

    public LocalDateTime getFiscalYearStartTime() {
        return fiscalYearStartTime;
    }

    public void setFiscalYearStartTime(LocalDateTime fiscalYearStartTime) {
        this.fiscalYearStartTime = fiscalYearStartTime;
    }

    public LocalDateTime getFiscalYearEndTime() {
        return fiscalYearEndTime;
    }

    public void setFiscalYearEndTime(LocalDateTime fiscalYearEndTime) {
        this.fiscalYearEndTime = fiscalYearEndTime;
    }

}
