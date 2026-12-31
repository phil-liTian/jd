package com.jd.paas.custom.service.contract.request.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class GetPointDeductionRequest extends BaseMallIDRequest {

    /**
     * 消费单号
     */
    @ApiModelProperty(value = "消费单号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }
}
