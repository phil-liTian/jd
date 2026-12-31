package com.jd.mallcoo.custom.contract.response.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionUseResponse extends PointDeductionResponse{

    /**
     * 积分抵现记录编号
     */
    @ApiModelProperty(value = "积分抵现记录编号")
    @JsonProperty("DeductionNo")
    private String deductionNo;

    @ApiModelProperty(value = "原消费单号")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;


    public String getDeductionNo() {
        return deductionNo;
    }

    public void setDeductionNo(String deductionNo) {
        this.deductionNo = deductionNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }
}
