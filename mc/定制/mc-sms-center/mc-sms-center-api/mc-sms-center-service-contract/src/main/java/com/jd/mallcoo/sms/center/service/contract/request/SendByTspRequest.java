package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-07-30
 */
public class SendByTspRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @ApiModelProperty(value = "商场ID",name = "MallID")
    private long mallId;

    /**
     * 调用时传过去的data
     */
    @JsonProperty("Data")
    @ApiModelProperty(value = "调用时传过去的data",name = "data")
    private String data;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }
}
