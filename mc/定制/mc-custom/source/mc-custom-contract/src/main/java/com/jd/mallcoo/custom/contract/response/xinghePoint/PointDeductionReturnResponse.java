package com.jd.mallcoo.custom.contract.response.xinghePoint;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PointDeductionReturnResponse extends PointDeductionResponse {

    /**
     * 退单号
     */
    @ApiModelProperty(value = "退单号")
    private String returnOrderNo;

    /**
     * 消费单号
     */
    @ApiModelProperty(value = "原消费单号")
    private String tradeSerialNo;

    /**
     * 积分抵现记录编号
     */
    @ApiModelProperty(value = "原积分抵现记录编号")
    private String deductionNo;

    public String getReturnOrderNo() {
        return returnOrderNo;
    }

    public void setReturnOrderNo(String returnOrderNo) {
        this.returnOrderNo = returnOrderNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeductionNo() {
        return deductionNo;
    }

    public void setDeductionNo(String deductionNo) {
        this.deductionNo = deductionNo;
    }
}
