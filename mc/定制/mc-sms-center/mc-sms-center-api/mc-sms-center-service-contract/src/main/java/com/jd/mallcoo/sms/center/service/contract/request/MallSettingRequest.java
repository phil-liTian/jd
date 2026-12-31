package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-04-19
 */
public class MallSettingRequest {

    @ApiModelProperty(value = "商场ID",name = "MallID")
    @JsonProperty("MallID")
    private  long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
