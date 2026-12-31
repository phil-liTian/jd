package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class MMSV2SendResult extends MMSV2BaseResult {
    /**
     * 批次号
     */
    @ApiModelProperty(value = "批次号", name = "BatchId")
    @JsonProperty("BatchId")
    private String batchId ;

    public String getBatchId() {
        return this.batchId;
    }

    public void setBatchId(String batchId) {
        this.batchId = batchId;
    }
}
