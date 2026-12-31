package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ParkPointDeductionResponse {
    /**
     * 抵扣记录编号
     */
    @JsonProperty("RecordNo")
    private String recordNo;

    /**
     * 车场交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
